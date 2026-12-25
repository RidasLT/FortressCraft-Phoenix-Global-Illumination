using System;
using System.Collections.Generic;
using C = InferSSD.PhoenixUltraGI.Shaders.PhoenixShaderContract;

namespace PhoenixUltraGI
{
    // 0.3.12 GI Stability change spheres (_PhxGiChange, PhoenixGI.hlsl PhxGiNearChange), without any Unity
    // dependency (the offline acceptance tests use the same rules). Every used light is compared, by its
    // instance id and in world coordinates, with its state at its last recorded change. A light that
    // appears, disappears, moves GiChangeMove or more, or changes colour, intensity, range, cone or
    // direction by GiChangeColour / 1 degree or more opens a sphere of its range + the trace distance + 1
    // cell (old and new place) for GiStableBoostSeconds: the faces inside accumulate at the 0.3.11 rate.
    // A directional light (the sun, tolerances GiChangeSunColour / 5 degrees) and block edits open a sphere
    // over the whole window. Drifts are measured against the last recorded state, so a slow drift triggers
    // once per tolerance step, not every frame.
    // 0.1.2: a flickering light is not a change. A light whose power or colour turned around FlickerTurns times within
    // FlickerSeconds (a drill lamp short of power, a blinking lamp; switching off counts as down, on as up) opens no
    // sphere for that until it calms down: it used to renew its sphere for ever, which kept GI Stability off around it,
    // at every setting, and showed the ray noise there. The display then follows the lamp's mean power. A single
    // switch or a dip never turns around that often.
    // 0.1.2 also: only a jump opens a sphere, not a drift. A light is compared with its state up to JumpSeconds ago and must
    // differ by JumpPower, JumpMove or JumpAngleCos. In the module test plants, a pulsing drill lamp and ARTHER's swaying lamp
    // pass the small tolerances all the time (live: 44 to 60 spheres open while entering a world). The display average follows such drifts by itself, with a lag of
    // GiGatherTau x GiStableTauScale x percent. A lamp carried at 2 m/s or more is still a jump.
    internal sealed class GiChangeTracker
    {
        internal const int FlickerTurns = 3;
        internal const double FlickerSeconds = 3; // ARTHER's status lamps blink every 2.1 to 2.2 s
        internal const double JumpSeconds = 0.25;
        internal const float JumpPower = 0.25f, JumpMove = 0.5f, JumpAngleCos = 0.99027f; // 8 degrees
        struct Light
        {
            public float[] World, Before; public bool Seen, Up, Down, Off; // Before: the state at BeforeAt, up to JumpSeconds old
            public double BeforeAt;
            public double T0, T1, T2; // the last three turns, newest first
            public double OffAt;
            // Notes the direction of a power change; true while the light flickers.
            public bool Turn(bool up, double now)
            {
                if (up ? Down : Up) { T2 = T1; T1 = T0; T0 = now; }
                Up = up; Down = !up;
                return T2 > 0 && now - T2 <= FlickerSeconds;
            }
        }
        readonly Dictionary<int, Light> lights = new Dictionary<int, Light>();
        readonly List<(float x, float y, float z, float r, double until)> spheres = new List<(float, float, float, float, double)>();
        readonly List<int> gone = new List<int>();
        internal int Changes, Appeared, Removed, Global, Overflows, Flickers, Jumped;

        // 0.1.1: a light patch of radius r gives a surface at distance d at most albedo x r^2 / (r^2 + d^2) of its own
        // irradiance: under 1 % at 8 r (albedo 0.5). ARTHER's blinking 0.5 m status lamps used to open a 33 m sphere
        // several times a second and so switched GI Stability off around the player. From 4 m range nothing changes.
        internal const float BounceReach = 8f;
        internal static float Radius(float range, float reach)
        {
            range = Math.Max(0f, range);
            return range + Math.Min(Math.Max(0f, reach), BounceReach * range) + 1f;
        }

        internal static bool Directional(float[] l) => (int)(l[3] + 0.5f) == GiLightMath.Directional;

        // lights: this frame's used lights (GiLightMath.Pack layout, window-local positions) with their ids;
        // origin: world position of window cell (0, 0, 0); reach: trace distance in cells.
        internal void Update(double now, IReadOnlyList<(int id, float[] packed)> used, float ox, float oy, float oz, float reach)
        {
            spheres.RemoveAll(s => s.until <= now);
            gone.Clear();
            foreach (var id in lights.Keys) gone.Add(id);
            foreach (var id in gone) { var l = lights[id]; l.Seen = false; lights[id] = l; }
            foreach (var (id, packed) in used)
            {
                var w = (float[])packed.Clone();
                if (!Directional(w)) { w[0] += ox; w[1] += oy; w[2] += oz; }
                if (!lights.TryGetValue(id, out var l)) { Open(w, now, reach); Appeared++; lights[id] = new Light { World = w, Before = w, BeforeAt = now, Seen = true }; continue; }
                if (l.Off)
                {
                    // Switched on again within FlickerSeconds.
                    Appeared++; l.Off = false;
                    if (l.Turn(true, now) && !Jumps(l.World, w, false)) Flickers++; else Open(w, now, reach);
                    l.World = l.Before = w; l.BeforeAt = now;
                }
                else if (Directional(w))
                {
                    if (Differs(l.World, w)) { Open(w, now, reach); Changes++; l.World = w; }
                }
                else
                {
                    bool flickers = l.T2 > 0 && now - l.T2 <= FlickerSeconds;
                    if (Differs(l.World, w))
                    {
                        if (!Differs(l.World, w, false)) flickers = l.Turn(Brighter(l.World, w), now);
                        Changes++; l.World = w;
                    }
                    if (Jumps(l.Before, w))
                    {
                        if (flickers && !Jumps(l.Before, w, false)) Flickers++;
                        else { Open(l.Before, now, reach); Open(w, now, reach); Jumped++; }
                        l.Before = w; l.BeforeAt = now;
                    }
                    else if (now - l.BeforeAt >= JumpSeconds) { l.Before = w; l.BeforeAt = now; }
                }
                l.Seen = true;
                lights[id] = l;
            }
            gone.Clear();
            foreach (var kv in lights) if (!kv.Value.Seen) gone.Add(kv.Key);
            foreach (var id in gone)
            {
                var l = lights[id];
                if (l.Off) { if (now - l.OffAt > FlickerSeconds) lights.Remove(id); continue; }
                if (l.Turn(false, now)) Flickers++; else Open(l.World, now, reach);
                l.Off = true; l.OffAt = now; lights[id] = l; Removed++;
            }
        }

        // Blocks were placed or removed in the window: one sphere over the whole window.
        internal void Geometry(double now) { Add((0f, 0f, 0f, C.GiChangeGlobal), now + C.GiStableBoostSeconds); Global++; }

        // A sphere inside an active one only renews that one (a flickering light keeps one sphere); more than
        // 64 at once become one whole-window sphere, so Fill's merge stays small.
        void Open(float[] w, double now, float reach)
        {
            double until = now + C.GiStableBoostSeconds;
            if (Directional(w)) { Add((0f, 0f, 0f, C.GiChangeGlobal), until); Global++; return; }
            Add((w[0], w[1], w[2], Radius(w[7], reach)), until);
        }
        void Add((float x, float y, float z, float r) s, double until)
        {
            for (int i = 0; i < spheres.Count; i++)
            {
                var o = spheres[i];
                float dx = s.x - o.x, dy = s.y - o.y, dz = s.z - o.z;
                bool inside = o.r >= C.GiChangeGlobal || (float)Math.Sqrt(dx * dx + dy * dy + dz * dz) + s.r <= o.r * 1.0001f;
                // A whole-window sphere is renewed only by another whole-window change.
                if (inside && (o.r < C.GiChangeGlobal || s.r >= C.GiChangeGlobal)) { spheres[i] = (o.x, o.y, o.z, o.r, Math.Max(o.until, until)); return; }
            }
            spheres.Add((s.x, s.y, s.z, s.r, until));
            if (spheres.Count > 64) { spheres.Clear(); spheres.Add((0f, 0f, 0f, C.GiChangeGlobal, until)); Overflows++; }
        }

        // The channel that changed most decides, so a lamp that alternates between two colours turns around too.
        static bool Brighter(float[] a, float[] b)
        {
            int c = 4;
            for (int i = 5; i < 7; i++) if (Math.Abs(b[i] - a[i]) > Math.Abs(b[c] - a[c])) c = i;
            return b[c] > a[c];
        }

        static bool Apart(float a, float b, float part) => Math.Abs(a - b) > part * Math.Max(Math.Max(Math.Abs(a), Math.Abs(b)), 1e-3f);
        static bool Jumps(float[] a, float[] b, bool power = true) => Differs(a, b, power, JumpMove, JumpPower, JumpAngleCos);
        internal static bool Differs(float[] a, float[] b, bool power = true) => Differs(a, b, power, C.GiChangeMove, C.GiChangeColour, C.GiChangeAngleCos);
        static bool Differs(float[] a, float[] b, bool power, float move, float part, float angleCos)
        {
            if ((int)(a[3] + 0.5f) != (int)(b[3] + 0.5f)) return true;
            if (!Directional(a))
            {
                float dx = a[0] - b[0], dy = a[1] - b[1], dz = a[2] - b[2];
                if (dx * dx + dy * dy + dz * dz >= move * move) return true;
            }
            bool sun = Directional(a);
            float colour = sun ? C.GiChangeSunColour : part, angle = sun ? C.GiChangeSunAngleCos : angleCos;
            float peak = Math.Max(Math.Max(Math.Max(a[4], a[5]), a[6]), Math.Max(Math.Max(b[4], b[5]), b[6]));
            for (int c = 4; power && c < 7; c++) if (Math.Abs(a[c] - b[c]) > colour * Math.Max(peak, 1e-6f)) return true;
            float dot = a[8] * b[8] + a[9] * b[9] + a[10] * b[10];
            float la = a[8] * a[8] + a[9] * a[9] + a[10] * a[10], lb = b[8] * b[8] + b[9] * b[9] + b[10] * b[10];
            if (la > 1e-12f && lb > 1e-12f && dot < angle * (float)Math.Sqrt(la * lb)) return true;
            // Range, spot angles and range attenuation. 0.1.3: no array per call.
            if (Apart(a[7], b[7], part)) return true;
            for (int i = 11; i < 15; i++) if (Apart(a[i], b[i], part)) return true;
            return false;
        }

        // The active spheres in window coordinates of origin, x y z r per sphere, unused entries 0. More than
        // GiChangeSpheres at once are merged pairwise (smallest bounding sphere first): a light carried along a
        // path becomes one sphere around the path. Any whole-window sphere gives one sphere over the window.
        readonly List<(float x, float y, float z, float r)> work = new List<(float, float, float, float)>();
        internal int Fill(float[] dst, float ox, float oy, float oz)
        {
            Array.Clear(dst, 0, dst.Length);
            work.Clear();
            foreach (var s in spheres)
            {
                if (s.r >= C.GiChangeGlobal) { dst[3] = C.GiChangeGlobal; return 1; }
                work.Add((s.x - ox, s.y - oy, s.z - oz, s.r));
            }
            if (work.Count > C.GiChangeSpheres) Overflows++;
            while (work.Count > C.GiChangeSpheres)
            {
                int bi = 0, bj = 1; float best = float.MaxValue; (float x, float y, float z, float r) bs = default;
                for (int i = 0; i < work.Count; i++)
                    for (int j = i + 1; j < work.Count; j++)
                    {
                        var m = Merge(work[i], work[j]);
                        if (m.r < best) { best = m.r; bi = i; bj = j; bs = m; }
                    }
                work[bi] = bs; work.RemoveAt(bj);
            }
            for (int i = 0; i < work.Count; i++) { dst[i * 4] = work[i].x; dst[i * 4 + 1] = work[i].y; dst[i * 4 + 2] = work[i].z; dst[i * 4 + 3] = work[i].r; }
            return work.Count;
        }

        // Smallest sphere containing both.
        internal static (float x, float y, float z, float r) Merge((float x, float y, float z, float r) a, (float x, float y, float z, float r) b)
        {
            float dx = b.x - a.x, dy = b.y - a.y, dz = b.z - a.z, d = (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
            if (d + b.r <= a.r) return a;
            if (d + a.r <= b.r) return b;
            float r = 0.5f * (d + a.r + b.r), t = (r - a.r) / d;
            return (a.x + dx * t, a.y + dy * t, a.z + dz * t, r);
        }

        internal int Active => spheres.Count;
        internal string Describe() => FormattableString.Invariant($"changes={Changes} appeared={Appeared} removed={Removed} global={Global} overflows={Overflows} flickers={Flickers} jumps={Jumped} active={spheres.Count}");
    }
}
