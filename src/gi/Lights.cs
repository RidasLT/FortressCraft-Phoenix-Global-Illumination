using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using C = InferSSD.PhoenixUltraGI.Shaders.PhoenixShaderContract;

namespace PhoenixUltraGI
{
    // The native sun as the GI sees it this frame (main thread, Update). Unsuppressed = SunControl's own
    // formula without the depth and room factors; Native = what HDRP draws (Light.intensity while enabled).
    internal struct GiSun
    {
        internal bool Valid;            // the game's sun light exists and contributes diffuse light
        internal bool Up;               // unsuppressed intensity above the native 1.0 cut-off
        internal float SunAngle, Target, Current, LightIntensity, Unsuppressed, Native, Missing, Dimmer, Scalar;
        internal bool LightEnabled;
        internal Vector3 TowardSun;     // unit vector from the scene towards the sun (Unity world)
        internal Vector3 Rgb;           // lux at the unsuppressed intensity, x lightDimmer (HDRP diffuse colour)
        internal string Why;            // why the sun is not used, or null
    }

    // Light sources of PhxGiDirect: the game's own UnityEngine.Light components (sun, ARTHER lamps,
    // machine and player lights), read on the main thread in Update only. Nothing is written to any
    // light. Point, spot, directional and (0.3.8) rectangle lights are used with HDRP's own conventions
    // (GiLightMath); disc, tube, box and pyramid lights are counted as skipped with their names.
    // 0.3.8: the game's sun (SunControl.mLight) enters the transport at its unsuppressed intensity, also
    // while SunControl has switched it off for the player's room or depth; the voxel rays and the game's
    // depth rule at the exit height (PhoenixGI.hlsl PhxGiSkyFactor) decide where it arrives.
    internal sealed class GiLights
    {
        internal readonly Vector4[] Data = new Vector4[C.GiMaxLights * C.GiLightStride];
        internal int Count, Found, Skipped, Culled, Directional, Rectangles, OverCap, Kept;
        internal GiSun Sun;
        internal readonly List<(int id, float[] packed)> Used = new List<(int, float[])>(); // 0.3.12: this frame's lights (GiChangeTracker)
        Light[] cache = Array.Empty<Light>();
        double nextScan;
        // 0.1.3: the light itself instead of its name, because Unity makes a new string for every read of a name.
        readonly List<(float key, float[] packed, Light light, string kind, int id, bool shadow)> candidates = new List<(float, float[], Light, string, int, bool)>();
        readonly Dictionary<string, (int n, int shadows, float lum, float range, float r, float g, float b)> groups = new Dictionary<string, (int, int, float, float, float, float, float)>();
        readonly List<KeyValuePair<string, (int n, int shadows, float lum, float range, float r, float g, float b)>> groupList = new List<KeyValuePair<string, (int, int, float, float, float, float, float)>>();
        HashSet<int> selected = new HashSet<int>(), selectedNext = new HashSet<int>();
        readonly List<(Light light, string why)> skipped = new List<(Light, string)>();
        Transform[] places = new Transform[0]; HDAdditionalLightData[] datas = new HDAdditionalLightData[0]; // by index of cache
        internal long ScanTicks; // main-thread time of the last light search

        // 0.1.1 pooled lights (Pool.cs). Templates: the parked lights the pool copies, by transform. A drawn pool
        // light is a child of its template.
        sealed class Source { public Light Template; public HDAdditionalLightData Data; public TorchLightEntity Torch; public int Id; public float[] Native; public Vector3 At; }
        Dictionary<Transform, Source> sources = new Dictionary<Transform, Source>(), sourcesBefore = new Dictionary<Transform, Source>();
        readonly GiHeldLights held = new GiHeldLights();
        internal int Torches, Held;

        static Color Linear(Light light, float intensity) => Linear(light, light.color, intensity);
        static Color Linear(Light light, Color color, float intensity)
        {
            Color c = GraphicsSettings.lightsUseLinearIntensity ? color.linear * intensity : (color * intensity).linear;
            if (GraphicsSettings.lightsUseColorTemperature && light.useColorTemperature)
                c *= Mathf.CorrelatedColorTemperatureToRGB(light.colorTemperature);
            return c;
        }

        void Skip(Light light, string why)
        {
            Skipped++;
            if (skipped.Count < 8) skipped.Add((light, why));
        }

        // The game's sun, independent of the player's room and depth (see GiSun).
        internal static GiSun ReadSun(out Light sunLight)
        {
            var s = new GiSun();
            sunLight = null;
            var control = SunControl.instance;
            if (control == null) { s.Why = "no SunControl"; return s; }
            var light = control.mLight;
            if (!light) { s.Why = "no sun light"; return s; }
            sunLight = light;
            s.SunAngle = control.SunAngle; s.Target = control.TargetIntensity; s.Current = control.CurrentIntensity;
            s.Scalar = control.IntensityScalar;
            s.LightIntensity = light.intensity;
            s.LightEnabled = light.isActiveAndEnabled;
            s.Native = s.LightEnabled ? Mathf.Max(0f, light.intensity) : 0f;
            s.Unsuppressed = GiLightMath.SunUnsuppressed(control.SunAngle, control.TwilightIntensity, control.MiddayIntensity,
                control.MidnightIntensity, control.IntensityScalar);
            s.Up = s.Unsuppressed > 1f;
            if (light.type != LightType.Directional) { s.Why = "sun light is not directional"; return s; }
            light.TryGetComponent<HDAdditionalLightData>(out var hd);
            if (hd != null && !hd.affectDiffuse) { s.Why = "sun affectDiffuse off"; return s; }
            s.Dimmer = hd != null ? hd.lightDimmer : Mathf.PI;
            var fwd = light.transform.forward;
            if (!(fwd.sqrMagnitude > 1e-8f)) { s.Why = "sun direction undefined"; return s; }
            s.TowardSun = -fwd.normalized;
            var c = Linear(light, s.Unsuppressed) * s.Dimmer;
            s.Rgb = new Vector3(c.r, c.g, c.b);
            s.Missing = GiLightMath.SunMissing(s.Native, s.Unsuppressed);
            s.Valid = s.Up && c.r >= 0f && c.g >= 0f && c.b >= 0f && c.r + c.g + c.b > 0f &&
                !float.IsNaN(c.r + c.g + c.b) && !float.IsInfinity(c.r + c.g + c.b);
            if (!s.Valid) s.Why = s.Up ? "sun colour unusable" : "night (unsuppressed <= 1)";
            return s;
        }

        void Scan()
        {
            cache = UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            (sources, sourcesBefore) = (sourcesBefore, sources);
            sources.Clear();
            // 0.1.3: transform and HDRP data are looked up here, twice a second, not for every light in every frame.
            if (places.Length < cache.Length) { places = new Transform[cache.Length + 64]; datas = new HDAdditionalLightData[places.Length]; }
            Array.Clear(places, 0, places.Length); Array.Clear(datas, 0, datas.Length);
            for (int i = 0; i < cache.Length; i++) { places[i] = cache[i].transform; cache[i].TryGetComponent(out datas[i]); }
            foreach (var light in cache)
            {
                if (light.enabled) continue;
                if (sourcesBefore.TryGetValue(light.transform, out var same) && ReferenceEquals(same.Template, light)) { sources[light.transform] = same; continue; }
                light.TryGetComponent<TorchLightEntity>(out var torch);
                light.TryGetComponent<HDAdditionalLightData>(out var hd);
                sources[light.transform] = new Source { Template = light, Data = hd, Torch = torch, Id = light.GetInstanceID() };
            }
        }

        // The state of a placed torch that the game keeps in public fields: the conditions of PointLightPool for a
        // torch, without the look direction and the light budget.
        static bool TorchLit(TorchLightEntity t, Light light, float distance) =>
            t && t.isActiveAndEnabled && !light.enabled && !t.LightHidden && t.mnX != long.MinValue && light.type == LightType.Point &&
            !(WorldScript.meGameMode == eGameMode.eSurvival && t.mbDimForDayTime) && !CentralPowerHub.Destroyed &&
            !(Achievements.CheatsOn && Achievements.CHEAT_Darkness > 0f) && distance <= Mathf.Min(96f, CamDetail.UserDrawDistance * 0.75f);

        static float[] Moved(float[] packed, Vector3 by)
        {
            if (packed == null) return null;
            var p = (float[])packed.Clone();
            p[0] += by.x; p[1] += by.y; p[2] += by.z;
            return p;
        }

        void Offer(float[] packed, float toCamera, Light light, string kind, int id, bool shadow)
        {
            float lum = 0.2126f * packed[4] + 0.7152f * packed[5] + 0.0722f * packed[6];
            // Directional lights first, then by luminance over squared distance to the camera.
            float key = packed[3] == GiLightMath.Directional ? float.MaxValue : lum / (1f + toCamera * toCamera);
            key = GiLightMath.SelectionKey(key, selected.Contains(id)); // 0.3.9 hysteresis
            if (packed[3] == GiLightMath.Directional) Directional++;
            if (packed[3] == GiLightMath.Rect) Rectangles++;
            candidates.Add((key, packed, light, kind, id, shadow));
        }

        // After the drawn lights: torches from their own state, then other pooled lights that left the view.
        void OfferPooled(double now, Vector3 windowOrigin, Transform view, float fov)
        {
            var player = WorldScript.instance == null ? null : WorldScript.instance.localPlayerInstance;
            int room = player == null ? -1 : player.CurrentRoomID, airlock = player == null ? -1 : player.CurrentAirlockID;
            held.Begin(room, airlock);
            Torches = 0;
            Vector3 camera = view.position, look = view.forward;
            foreach (var s in sources.Values)
            {
                var light = s.Template;
                bool torch = s.Torch, drawn = s.Native != null;
                if (!light || !light.gameObject.activeInHierarchy || !torch && !drawn && !held.Tracks(s.Id)) { s.Native = null; continue; }
                var at = light.transform.position;
                var offset = at - camera;
                float distance = offset.magnitude;
                float[] known = null;
                if (torch)
                {
                    // Torches are never drawn while the player is in a room or an airlock.
                    if (TorchLit(s.Torch, light, distance) && (drawn || room == -1 && airlock == -1))
                    {
                        Color colour = s.Torch.CachedValue == 0 || s.Torch.CachedValue == ushort.MaxValue ? light.color : PlayerPainter.FromValue(s.Torch.CachedValue);
                        known = Moved(Pack(light, s.Data, light.transform, GiLightMath.Point, colour, windowOrigin, distance), windowOrigin);
                    }
                    if (known == null) { s.Native = null; continue; }
                }
                // Carts, drones and insects carry their light: a place it has left is not kept.
                else if (!drawn && (at - s.At).sqrMagnitude > 0.0625f) continue;
                if (drawn) s.At = at;
                float range = known != null ? known[7] : drawn ? s.Native[7] : light.range;
                bool inView = GiPoolRules.InView(offset.x, offset.y, offset.z, look.x, look.y, look.z, range, fov, torch ? s.Torch.mnMaxLightY : float.PositiveInfinity);
                var use = Moved(held.Step(s.Id, Moved(s.Native, windowOrigin), known, inView, now), -windowOrigin);
                s.Native = null;
                if (use == null) continue;
                if (OutOfWindow(use)) { Culled++; continue; }
                if (torch) Torches++;
                Offer(use, distance, light, torch ? "(torch)" : "(pool)", s.Id, light.shadows != LightShadows.None);
            }
            held.End();
            Held = held.Holding;
        }

        // Lights whose range does not reach the window.
        static bool OutOfWindow(float[] p)
        {
            float n = C.GiVolumeSize, range = p[7];
            float dx = Mathf.Max(0f, Mathf.Max(-p[0], p[0] - n)), dy = Mathf.Max(0f, Mathf.Max(-p[1], p[1] - n)), dz = Mathf.Max(0f, Mathf.Max(-p[2], p[2] - n));
            return dx * dx + dy * dy + dz * dz >= range * range;
        }

        // One light in window coordinates with HDRP's conventions, or null (counted as skipped).
        float[] Pack(Light light, HDAdditionalLightData hd, Transform place, int type, Color colour, Vector3 windowOrigin, float toCamera)
        {
            if (hd != null && !hd.affectDiffuse) { Skip(light, "affectDiffuse off"); return null; }
            if (type == GiLightMath.Rect && hd == null) { Skip(light, "rectangle without HD data"); return null; }
            Color c = Linear(light, colour, light.intensity);
            float scale = hd != null ? hd.lightDimmer : (type == GiLightMath.Directional ? Mathf.PI : 1f);
            if (type == GiLightMath.Rect) scale *= Mathf.Max(0f, hd.shapeWidth) * Mathf.Max(0f, hd.shapeHeight); // I = L x area
            if (hd != null && type != GiLightMath.Directional) scale *= GiLightMath.DistanceFade(toCamera, hd.fadeDistance);
            var local = place.position - windowOrigin;
            var fwd = place.forward;
            float inner = hd != null ? hd.innerSpotPercent : (light.spotAngle > 0f ? 100f * light.innerSpotAngle / light.spotAngle : 0f);
            var packed = GiLightMath.Pack(type, local.x, local.y, local.z, c.r * scale, c.g * scale, c.b * scale, light.range,
                fwd.x, fwd.y, fwd.z, light.spotAngle, inner, hd == null || hd.applyRangeAttenuation);
            if (!GiLightMath.Usable(packed)) { Skip(light, "unusable colour or range"); return null; }
            return packed;
        }

        internal void Update(double now, Vector3 windowOrigin, Transform view, float fov)
        {
            if (now >= nextScan)
            {
                long start = System.Diagnostics.Stopwatch.GetTimestamp();
                Scan();
                ScanTicks = System.Diagnostics.Stopwatch.GetTimestamp() - start;
                nextScan = now + 0.5;
            }
            var camera = view.position;
            candidates.Clear();
            skipped.Clear();
            Found = cache.Length; Skipped = Culled = Directional = Rectangles = 0;
            Sun = ReadSun(out var sunLight);
            if (Sun.Valid)
            {
                var d = GiLightMath.Pack(GiLightMath.Directional, 0, 0, 0, Sun.Rgb.x, Sun.Rgb.y, Sun.Rgb.z, 0,
                    -Sun.TowardSun.x, -Sun.TowardSun.y, -Sun.TowardSun.z, 0, 0, true);
                if (GiLightMath.Usable(d)) { candidates.Add((float.MaxValue, d, sunLight, "(sun)", sunLight.GetInstanceID(), sunLight.shadows != LightShadows.None)); Directional++; }
                else Sun.Valid = false;
            }
            for (int n = 0; n < cache.Length; n++)
            {
                var light = cache[n];
                if (!light || (sunLight != null && ReferenceEquals(light, sunLight))) continue; // the sun is handled above
                if (!light.isActiveAndEnabled || !(light.intensity > 0f)) continue;
                int type = light.type == LightType.Point ? GiLightMath.Point : light.type == LightType.Spot ? GiLightMath.Spot :
                    light.type == LightType.Directional ? GiLightMath.Directional : light.type == LightType.Rectangle ? GiLightMath.Rect : -1;
                if (type < 0) { Skip(light, "unsupported type"); continue; }
                var place = places[n];
                float toCamera = Vector3.Distance(place.position, camera);
                var packed = Pack(light, datas[n], place, type, light.color, windowOrigin, toCamera);
                if (packed == null) continue;
                var parent = place.parent;
                // The pool hangs its light at the origin of the template. Any other child light is an ordinary one.
                if (parent != null && sources.TryGetValue(parent, out var source) && source.Native == null && place.localPosition == Vector3.zero)
                { source.Native = packed; continue; }
                if (type != GiLightMath.Directional && OutOfWindow(packed)) { Culled++; continue; }
                Offer(packed, toCamera, light, "", light.GetInstanceID(), light.shadows != LightShadows.None);
            }
            OfferPooled(now, windowOrigin, view, fov);
            candidates.Sort((a, b) => b.key.CompareTo(a.key));
            Count = Math.Min(candidates.Count, C.GiMaxLights);
            OverCap = candidates.Count - Count;        // 0.3.9: reported apart from the out-of-range culling
            selectedNext.Clear();
            Used.Clear();
            Kept = 0;
            for (int i = 0; i < Count; i++)
            {
                if (selected.Contains(candidates[i].id)) Kept++;
                selectedNext.Add(candidates[i].id);
                Used.Add((candidates[i].id, candidates[i].packed));
                var d = candidates[i].packed;
                for (int j = 0; j < C.GiLightStride; j++)
                    Data[i * C.GiLightStride + j] = new Vector4(d[j * 4], d[j * 4 + 1], d[j * 4 + 2], d[j * 4 + 3]);
            }
            (selected, selectedNext) = (selectedNext, selected);
        }

        // The log texts of this frame's lights. 0.1.3: made when they are read, not in every frame.
        static string Name(Light light, string kind) => (light ? light.name : "gone") + kind;
        static string Kind(float[] d) => d[3] == GiLightMath.Directional ? "dir" : d[3] == GiLightMath.Spot ? "spot" : d[3] == GiLightMath.Rect ? "rect" : "point";
        internal string SkippedNames
        {
            get
            {
                var sb = new System.Text.StringBuilder();
                foreach (var (light, why) in skipped)
                    sb.Append(sb.Length == 0 ? "" : "; ").Append(Name(light, "")).Append(' ').Append(light ? light.type.ToString() : "").Append(' ').Append(why);
                return sb.Length == 0 ? "none" : sb.ToString();
            }
        }
        internal string Summary
        {
            get
            {
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < Math.Min(Count, 6); i++)
                {
                    var d = candidates[i].packed;
                    sb.Append(i == 0 ? "" : "; ").Append(Name(candidates[i].light, candidates[i].kind)).Append(' ').Append(Kind(d))
                        .Append(FormattableString.Invariant($" rgb={d[4]:G3},{d[5]:G3},{d[6]:G3}"));
                    if (d[3] != GiLightMath.Directional) sb.Append(FormattableString.Invariant($" range={d[7]:G3}"));
                }
                return sb.Length == 0 ? "none" : sb.ToString();
            }
        }
        // 0.3.10: every used light, grouped by name and type, strongest group first: count, how many cast
        // native shadows (HDRP shadows them by every mesh; the GI voxel rays see blocks only), summed
        // luminance (cd, lux for the sun), colour of the first and the largest range.
        internal string Groups
        {
            get
            {
                groups.Clear();
                for (int i = 0; i < Count; i++)
                {
                    var d = candidates[i].packed;
                    string k = Name(candidates[i].light, candidates[i].kind) + " " + Kind(d);
                    float lum = 0.2126f * d[4] + 0.7152f * d[5] + 0.0722f * d[6];
                    groups.TryGetValue(k, out var g);
                    if (g.n == 0) { g.r = d[4]; g.g = d[5]; g.b = d[6]; }
                    g.n++; g.shadows += candidates[i].shadow ? 1 : 0; g.lum += lum; g.range = Math.Max(g.range, d[3] == GiLightMath.Directional ? 0f : d[7]);
                    groups[k] = g;
                }
                groupList.Clear();
                groupList.AddRange(groups);
                groupList.Sort((a, b) => b.Value.lum.CompareTo(a.Value.lum));
                var gb = new System.Text.StringBuilder();
                foreach (var e in groupList)
                {
                    var g = e.Value;
                    gb.Append(gb.Length == 0 ? "" : "; ").Append(e.Key)
                      .Append(FormattableString.Invariant($" x{g.n} shadowed={g.shadows} lum={g.lum:G4} rgb={g.r:G3},{g.g:G3},{g.b:G3} range={g.range:G3}"));
                }
                return gb.Length == 0 ? "none" : gb.ToString();
            }
        }

        internal static string SunText(GiSun s)
        {
            return FormattableString.Invariant(
                $"sun valid={s.Valid} angle={s.SunAngle:F3} target={s.Target:G4} current={s.Current:G4} light={s.LightIntensity:G4} enabled={s.LightEnabled} ") +
                FormattableString.Invariant(
                $"scalar={s.Scalar:G4} unsuppressed={s.Unsuppressed:G4} native={s.Native:G4} missing={s.Missing:F3} dimmer={s.Dimmer:G4} ") +
                FormattableString.Invariant(
                $"rgbLux={s.Rgb.x:G4},{s.Rgb.y:G4},{s.Rgb.z:G4} toward={s.TowardSun.x:F3},{s.TowardSun.y:F3},{s.TowardSun.z:F3}") +
                (s.Why == null ? "" : " why=" + s.Why);
        }
    }
}
