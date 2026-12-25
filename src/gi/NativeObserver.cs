using System;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.Experimental.Rendering;
using F = UnityEngine.Rendering.HighDefinition.FrameSettingsField;

namespace PhoenixUltraGI
{
    public sealed partial class NativeObserver : MonoBehaviour
    {
        partial void SyncPass();
        partial void DropPass();
        private static NativeObserver owner;
        private bool registered, running, failed, duplicateReported;
        private const int Capacity = 32;
#if !PUBLIC_EDITION
        private readonly Camera[] cameras = new Camera[Capacity];
        private readonly Camera[] seen = new Camera[Capacity];
        private readonly byte[] events = new byte[Capacity];
        private int used;
#endif
        private int entries, lines;
#if !PUBLIC_EDITION
        private long begins, ends;
#endif
        private GameStateEnum? state;
#if !PUBLIC_EDITION
        private string snapshot;
        private string pipelineFailure, frameFailure;
        private float next;
#endif
        private const string Prefix = "[PhoenixGI.Engine] ";

        private void Log(string message)
        {
            if (lines >= 120) return;
            Debug.Log(Prefix + message);
            if (++lines == 120)
            {
#if !PUBLIC_EDITION
                ClearWindow();
#endif
                Debug.Log(Prefix + "detail limit reached");
            }
        }

        private void OnDisable() => StopObserver("disable");
        private void OnDestroy() => StopObserver("destroy");
        private void OnApplicationQuit() => StopObserver("quit");

        private void StartObserver()
        {
            if (!registered || running || failed || !isActiveAndEnabled || Application.isBatchMode) return;
            if (!Allowed(WorldScript.instance)) return;
            if (owner != null && owner != this)
            {
                if (!duplicateReported) Log("duplicate suppressed");
                duplicateReported = true;
                return;
            }
            owner = this;
            running = true;
            try
            {
#if PUBLIC_EDITION
                Log("initialized Unity=" + Application.unityVersion);
#else
                RenderPipelineManager.beginCameraRendering += Begin;
                RenderPipelineManager.endCameraRendering += End;
                Log("initialized hooks=2 Unity=" + Application.unityVersion);
#endif
                Log("HDRP assembly=" + typeof(HDRenderPipelineAsset).Assembly.GetName().Version);
                Log(Read(() => $"GPU={SystemInfo.graphicsDeviceName} MB={SystemInfo.graphicsMemorySize} API={SystemInfo.graphicsDeviceType} compute={SystemInfo.supportsComputeShaders} tex3D={SystemInfo.supports3DTextures} max3D={SystemInfo.maxTexture3DSize}"));
                Log("rayShaders=" + Read(() => SystemInfo.supportsRayTracingShaders.ToString()) +
                    " inlineRT=" + Read(() => SystemInfo.supportsInlineRayTracing.ToString()));
                Format(GraphicsFormat.R32_SInt);
                Format(GraphicsFormat.R16G16B16A16_SFloat);
            }
            catch (Exception e) { Fail(e); }
        }

        private static string Read(Func<string> query)
        {
            try { return query() ?? "unknown"; }
            catch (Exception e) { return "unknown/" + e.GetType().Name; }
        }

#if !PUBLIC_EDITION
        // A broken optional API must not throw once per camera per poll.
        private static string Probe(Func<string> query, ref string failure)
        {
            if (failure != null) return failure;
            try { return query(); }
            catch (Exception e) { return failure = "unknown/" + e.GetType().Name; }
        }
#endif

        private void Format(GraphicsFormat format)
        {
            string Has(GraphicsFormatUsage usage) => Read(() => SystemInfo.IsFormatSupported(format, usage).ToString());
            Log($"{format} sample={Has(GraphicsFormatUsage.Sample)} render={Has(GraphicsFormatUsage.Render)} loadStore={Has(GraphicsFormatUsage.LoadStore)}");
        }

        private void Fail(Exception error)
        {
            failed = true;
            StopObserver("fault " + error.GetType().Name + " " + error.Message);
        }

#if !PUBLIC_EDITION
        private void ClearWindow()
        {
            Array.Clear(seen, 0, used);
            Array.Clear(events, 0, used);
            used = 0;
        }
#endif

        private void StopObserver(string reason)
        {
            if (!running) return;
            running = false;
            try { DropPass(); }
            catch (Exception e) { failed = true; reason += " cleanup fault " + e; }
            finally { ReleaseDiagnostic("stop"); }
            gate.Reset();
#if !PUBLIC_EDITION
            RenderPipelineManager.beginCameraRendering -= Begin;
            RenderPipelineManager.endCameraRendering -= End;
            ClearWindow();
            snapshot = null;
#endif
            state = null;
#if !PUBLIC_EDITION
            next = 0;
#endif
            UpdateIndicator(true); // hidden: not running
            if (owner == this) owner = null;
#if PUBLIC_EDITION
            Debug.Log(Prefix + $"shutdown={reason} entries={entries}");
#else
            Debug.Log(Prefix + $"shutdown={reason} hooks=0 entries={entries} begin={begins} end={ends}");
#endif
        }

#if !PUBLIC_EDITION
        private void Begin(ScriptableRenderContext _, Camera camera) => Count(camera, 1);
        private void End(ScriptableRenderContext _, Camera camera) => Count(camera, 2);

        private void Count(Camera camera, byte bit)
        {
            if (!running || ReferenceEquals(camera, null)) return;
            if (bit == 1) begins++; else ends++;
            if (lines >= 120) return;
            int i = 0;
            while (i < used && !ReferenceEquals(seen[i], camera)) i++;
            if (i == Capacity) return;
            if (i == used) seen[used++] = camera;
            events[i] |= bit;
        }
#endif

        private void Update()
        {
#if !PUBLIC_EDITION
            CountFrame();
#endif
            FlushIfDue();
            if (running && MasterRelease) { StopObserver("mod off"); return; }
            if (!running && !giEnabled) return;
            if (!running && registered && GameState.State == GameStateEnum.Playing) StartObserver();
            if (!running) { UpdateIndicator(); return; } // BLOCKED stays visible after a fail-closed stop
            try
            {
                if (GameState.State != GameStateEnum.Playing || !Allowed(WorldScript.instance)) { StopObserver("isolation"); return; }
                SyncPass();
                // Visibility is observed on every tick, also outside Playing, so the gate
                // resets during loading and can only latch after a fresh stable period.
                ObserveVisibility(new View(GameState.State).IdentityFailure);
                ServiceDiagnostic();
                UpdateIndicator();
                var current = GameState.State;
                if (current != state)
                {
                    if (current == GameStateEnum.Playing) entries++;
#if PUBLIC_EDITION
                    Log($"state={state}->{current} entries={entries}");
                    state = current;
                }
#else
                    Log($"state={state}->{current} entries={entries} begin={begins} end={ends}");
                    state = current;
                    snapshot = null;
                    ClearWindow();
                }
                if (Time.unscaledTime < next || lines >= 120) return;
                next = Time.unscaledTime + 1;
                var value = Inspect();
                if (snapshot != value)
                {
                    snapshot = value;
                    Log($"state={state} begin={begins} end={ends} " + value);
                }
#endif
            }
            catch (Exception e) { Fail(e); }
        }

#if !PUBLIC_EDITION
        private static string Role(Camera c, Camera player, bool playing)
        {
            if (c.cameraType != CameraType.Game || c.targetTexture != null) return "auxiliary";
            if (playing && player == c) return "player-candidate";
            string name = c.name;
            if (name.StartsWith("UI", StringComparison.OrdinalIgnoreCase) ||
                name.IndexOf("HUD", StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("minimap", StringComparison.OrdinalIgnoreCase) >= 0)
                return "ui-or-map-hint";
            return "unclassified";
        }

        private static string Pipeline()
        {
            var asset = GraphicsSettings.currentRenderPipeline;
            if (asset == null) return "no-SRP-asset";
            string label = asset.GetType().Name + "/" + asset.name + "#" + asset.GetInstanceID();
            if (!(asset is HDRenderPipelineAsset hd)) return label;
            var s = hd.currentPlatformRenderPipelineSettings;
            return $"{label} customPass={s.supportCustomPass} SSGI={s.supportSSGI} RT={s.supportRayTracing}";
        }

        private static string Frames(Camera c)
        {
            var hd = c.GetComponent<HDAdditionalCameraData>();
            if (hd == null) return "HD=absent";
            var settings = hd.renderingPathCustomFrameSettings;
            var mask = hd.renderingPathCustomFrameSettingsOverrideMask.mask;
            string Flag(F f) => $"{f}={settings.IsEnabled(f)}/{mask[(uint)f]}";
            return $"HD={hd.defaultFrameSettings} custom={hd.customRenderingSettings} {Flag(F.CustomPass)} {Flag(F.SSGI)} {Flag(F.RayTracing)}";
        }
#endif

        private static int Id(UnityEngine.Object obj) => obj == null ? 0 : obj.GetInstanceID();

#if !PUBLIC_EDITION
        private string Inspect()
        {
            var world = WorldScript.instance;
            var local = world == null ? null : world.localPlayerInstance;
            var player = local == null ? null : local.PlayerCamera;
            var main = Camera.main;
            int count = Camera.allCamerasCount;
            var b = new StringBuilder($"world={Id(world)} local={Id(local)} playerCam={Id(player)} main={Id(main)} pipeline={Probe(Pipeline, ref pipelineFailure)} cameras={count}");
            try
            {
                if (count > Capacity) return b.Append(" inventory skipped: capacity").ToString();
                int n = Camera.GetAllCameras(cameras);
                uint matched = 0;
                for (int i = 0; i < n; i++)
                {
                    var c = cameras[i];
                    if (c == null || !c.isActiveAndEnabled) continue;
                    int bits = 0;
                    for (int j = 0; j < used; j++)
                        if (seen[j] == c)
                        {
                            bits = events[j];
                            matched |= 1u << j;
                        }
                    b.Append($" [{Id(c)} {c.name} {c.cameraType} scene={c.gameObject.scene.name} {c.pixelWidth}x{c.pixelHeight} target={Id(c.targetTexture)} role={Role(c, player, state == GameStateEnum.Playing)} events={bits} {Probe(() => Frames(c), ref frameFailure)}]");
                }
                for (int j = 0; j < used; j++)
                {
                    var extra = seen[j];
                    if ((matched & (1u << j)) == 0 && extra != null)
                        b.Append($" [callback-only {Id(extra)} {extra.name} {extra.cameraType} events={events[j]}]");
                }
                return b.ToString();
            }
            finally
            {
                Array.Clear(cameras, 0, Capacity);
                ClearWindow();
            }
        }
#endif
    }
}



