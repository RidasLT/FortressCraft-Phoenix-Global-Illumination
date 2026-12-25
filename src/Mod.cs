using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace PhoenixGlobalIllumination
{
    // Entry point for the native loader, camera hooks and menu lifecycle. The only FortressCraftMod in this assembly.
    public sealed partial class PhoenixGlobalIlluminationMod : FortressCraftMod
    {
        static PhoenixGlobalIlluminationMod owner;
        // NumPad *. The game binds nothing to it by default; Busy() checks the player's own bindings.
        // NumPad / stays free for the separate Control Center mod.
        const KeyCode Key = KeyCode.KeypadMultiply;
        bool registered, running, open, activated, closing, failed, visible;
        CursorLockMode previous;
        Camera target;
        Surface surface;
        ExposurePanel exposurePanel;
        ISection attached;
        PhoenixUltraGI.NativeObserver gi;
        SettingsShare share;
        MasterSwitch master;
        Parameter modEnabled;
        readonly MenuLife life = new MenuLife();
#if PUBLIC_EDITION
        readonly ExposureReader exposure = new ExposureReader(); // in the Development edition Live Tuning makes it (LiveHost)
#endif
        public override ModRegistrationData Register()
        {
            registered = !Application.isBatchMode;
            OnEnable();
            return new ModRegistrationData();
        }
        void OnEnable()
        {
            if (!registered || failed || running || owner || !isActiveAndEnabled) return;
            var folder = Path.Combine(Application.persistentDataPath, "PhoenixGlobalIllumination");
            exposurePanel=new ExposurePanel(folder);
            try {
                gi=gameObject.AddComponent<PhoenixUltraGI.NativeObserver>();
                gi.Connect(folder);
            } catch(Exception e) { Debug.LogException(e); if(gi) Destroy(gi); gi=null; }
#if PUBLIC_EDITION
            exposurePanel.ExposureText=()=>exposure.Text;
#else
            ConnectLive(folder);
#endif
            share=ConnectShare(folder);
            master=new MasterSwitch(folder,ModLog.Write);
            modEnabled=new Parameter("Mod Enabled",()=>new Reading(true,true,master.On?1:0,""),v=>SetMaster(v==1));
            exposurePanel.Parked=!master.On;
            if(gi)gi.Master(master.On);
            RenderPipelineManager.beginCameraRendering+=BeginExposure;
            owner = this; running = true;
            RenderPipelineManager.endCameraRendering += Rendered;
            RenderPipelineManager.endContextRendering += EndContext;
            ModLog.Write("Phoenix Global Illumination "+Release.Version+Release.Build+" registered / NumPad *");
        }
        // 0.1.1 "Mod Enabled". OFF ends Live Tuning first (it restores its own values), then hands the image back to the
        // game: no GI dispatch or composite, no exposure or colour binding. Every setting stays as it is. The menu,
        // the switch itself and other mods are not affected.
        void SetMaster(bool on)
        {
            if(master.On==on)return;
#if !PUBLIC_EDITION
            if(!on)live.Arm(false);
#endif
            exposurePanel.Parked=!on;
            if(gi)gi.Master(on);
            master.Set(on);
            ModLog.Write($"mod enabled={(on?"ON":"OFF")} frame={Time.frameCount} {exposurePanel.Timing}");
        }
        // The list and its order are part of the settings schema: see ShareCode.
        SettingsShare ConnectShare(string folder)
        {
            try
            {
                var items=new List<ShareItem>();
                if(gi)items.AddRange(gi.ShareItems());
                items.AddRange(exposurePanel.ShareItems());
                bool Save()
                {
                    bool stored=exposurePanel.SaveNow();
                    return (!gi || gi.SaveNow()) && stored;
                }
                return new SettingsShare(items,gi,folder,()=>GUIUtility.systemCopyBuffer,text=>GUIUtility.systemCopyBuffer=text,Save,
                    scope=>scope==ShareScope.Eye || PhoenixUltraGI.NativeObserver.LocalWorld?null:"Global Illumination can only change in local single-player.",ModLog.Write);
            }
            catch(Exception e){ModLog.Write("share settings unavailable "+e);return null;}
        }
        void BeginExposure(ScriptableRenderContext context,Camera cam)
        {
            if(!running || !activated || !target || cam!=target || cam!=Camera.main || cam.targetTexture || GameState.State!=GameStateEnum.Playing)return;
            exposurePanel.Begin(cam);
        }
        void EndContext(ScriptableRenderContext context, List<Camera> cameras)
        {
            if (!running || !target || !cameras.Contains(target)) return;
            exposurePanel.End();
        }
        void Rendered(ScriptableRenderContext context, Camera cam)
        {
            if(running && cam==target)exposurePanel.End();
        }
        void Fail(Exception e) { failed = true; Debug.LogException(e); OnDisable(); }
        void OnDisable()
        {
            if (!running) return;
            running = false;
#if !PUBLIC_EDITION
            live.Stop("shutdown");
#endif
            if(gi){ gi.Disconnect(); Destroy(gi); gi=null; }
            RenderPipelineManager.beginCameraRendering-=BeginExposure;
            RenderPipelineManager.endCameraRendering -= Rendered;
            RenderPipelineManager.endContextRendering -= EndContext;
            owner = null;
#if !PUBLIC_EDITION
            ReportStatus("unloaded"); Card(0);
#endif
            try { Close(); } finally { exposurePanel.Release(); target = null; activated = false; }
        }
        void OnDestroy() => OnDisable();
#if !PUBLIC_EDITION
        void OnApplicationFocus(bool focused)
        {
            if (!running) return;
            live.Focus(focused);
            // 0.1.1: the menu stays open (MenuLife). Leaving the window therefore no longer starts an armed session.
        }
#endif
        // 0.1.4: any key of the number pad, for the answers of Live Tuning.
        static bool Bound(string key)
        {
            var snapshot = PhoenixInput.CreateBindingSnapshot();
            foreach (var binding in PhoenixInput.Bindings)
                for (int i = 0; i < 2; i++)
                    if ((snapshot.Get(binding.Id, i) ?? "").IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }
        static bool Busy() => Bound("numpadMultiply") || Bound("KeypadMultiply");
        static bool Held() => PhoenixInput.PhysicalMouseButton(0, 0) ||
            PhoenixInput.PhysicalMouseButton(1, 0) || PhoenixInput.PhysicalMouseButton(2, 0);
        void Close(string reason = "shutdown")
        {
            if (!open) return;
            open = closing = false;
            Walk(false);
            if (ReferenceEquals(PhoenixInput.TextInputOwner, this))
            {
                PhoenixInput.EndTextInput(this);
                Cursor.lockState = previous; Cursor.visible = visible;
            }
            retries = 0;
            surface?.Dispose(); surface = null; attached = null;
            exposurePanel.Save();
#if !PUBLIC_EDITION
            live.MenuClosed(reason, Time.realtimeSinceStartupAsDouble, DateTime.Now.ToString("yyyyMMdd-HHmmss"));
#endif
            ModLog.Write($"menu closed reason={reason} frame={Time.frameCount}");
        }
        void LateUpdate()
        {
            if (!running) return;
            try { Tick(); } catch (Exception e) { Fail(e); }
        }
        bool Show()
        {
            surface?.Dispose();
            surface = new Surface(MenuPages(attached),share,()=>exposurePanel.Timing,RestoreDefaults,modEnabled);
            if (surface.Open()) return true;
            surface.Dispose(); surface = null; return false;
        }
        // The game's pause screen or another window needs the input: hide the menu and give everything back.
        void Aside()
        {
            surface?.Visible(false);
            Walk(false);
            if (!ReferenceEquals(PhoenixInput.TextInputOwner, this)) return;
            PhoenixInput.EndTextInput(this);
            if (!UIManager.GamePaused) { Cursor.lockState = previous; Cursor.visible = visible; }
        }
        // 0.1.3 walking with the menu open. The game's own rule list keeps building, digging, tools and machines off, so a
        // click or a key cannot change the world. Walking, jumping and looking are the game's own.
        const string WalkRules = "PhoenixGlobalIllumination.Walk";
        bool walking;
        void Walk(bool on)
        {
            if (walking == on) return;
            walking = on;
            if (on) UIManager.AddUIRules(WalkRules, UIRules.RestrictBuilding | UIRules.RestrictInteracting);
            else UIManager.RemoveUIRules(WalkRules);
            if (surface != null) surface.Walking = on;
            ModLog.Write($"menu {(on ? "walk" : "walk ended")} frame={Time.frameCount}");
        }
        // One step of the open menu. False: it has been closed or takes no input in this frame.
        bool Menu()
        {
            bool held = Held();
            var step = life.Next(Application.isFocused, UIManager.GamePaused || (life.Walking || life.Suspended) && UIManager.CursorShown, ReferenceEquals(PhoenixInput.TextInputOwner, this),
                PhoenixInput.TextInputOwner == null, PhoenixInput.GameplayInputAllowed, held, Time.realtimeSinceStartupAsDouble,
#if PUBLIC_EDITION
                PhoenixInput.PhysicalMouseButton(1, 1), PhoenixInput.PhysicalMouseButton(0, 0));
#else
                PhoenixInput.PhysicalMouseButton(1, 1) && (life.Walking || !live.Locked), PhoenixInput.PhysicalMouseButton(0, 0));
#endif
            if (!ReferenceEquals(attached, Integration.Additional)) { Close("module changed"); return false; }
            if (step == MenuLife.Do.Close) { Close("input ownership"); return false; }
            if (step == MenuLife.Do.Suspend) { closing = false; Aside(); ModLog.Write($"menu set aside frame={Time.frameCount}"); return false; }
            if (step == MenuLife.Do.Walk && !walking)
            {
                exposurePanel.Save();
                PhoenixInput.EndTextInput(this);
                Cursor.lockState = previous; Cursor.visible = visible;
                Walk(true);
            }
            if (step == MenuLife.Do.Back) { Walk(false); PhoenixInput.BeginTextInput(this); }
            if (step == MenuLife.Do.Resume)
            {
                PhoenixInput.BeginTextInput(this);
                surface?.Visible(true);
                ModLog.Write($"menu back frame={Time.frameCount}");
            }
            if (life.Suspended) return false;
            // The game may rebuild its display panel, for example after a resolution change.
            if ((surface == null || !surface.Alive) && !Show() && ++retries > 120) { Close("panel detached"); return false; }
            if (surface == null) return false;
            surface.Walking = walking; // also after the panel was made again
            retries = 0;
            if (closing && !held) { Close("user"); return false; }
            if (Application.isFocused && !walking) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            if (step == MenuLife.Do.Run) return true;
            surface.Update(new Vector2(-1, -1), false, false); // values stay current, nothing can be pressed
            return false;
        }
        int retries;
        void RestoreDefaults()
        {
            exposurePanel.Reset();
#if !PUBLIC_EDITION
            live.Arm(false);
#endif
            if(gi)gi.RestoreDefaults();
        }
        void Tick()
        {
            exposurePanel.Check(open && !master.On);
            var world = WorldScript.instance;
            var player = world == null ? null : world.localPlayerInstance;
            var cam = player == null ? null : player.PlayerCamera;
            if (GameState.State != GameStateEnum.Playing || !GameState.PlayerSpawnedAndHadUpdates ||
                !cam || !cam.isActiveAndEnabled || cam != Camera.main || cam.targetTexture ||
                !(GraphicsSettings.currentRenderPipeline is HDRenderPipelineAsset) ||
                !cam.TryGetComponent<HDAdditionalCameraData>(out _))
            {
#if !PUBLIC_EDITION
                live.Stop("game/camera gate"); Card(0);
#endif
                exposurePanel.Release(); target = null;
#if !PUBLIC_EDITION
                ReportStatus(GameState.State != GameStateEnum.Playing ? "none" : "loading");
#endif
                if (GameState.State != GameStateEnum.Playing) activated = false;
                // Leaving the world closes the menu. A camera that is missing for a moment only sets it aside.
                if (GameState.State != GameStateEnum.Playing || !GameState.PlayerSpawnedAndHadUpdates) Close("game/camera gate");
                else if (open && !life.Suspended) { closing = false; life.Aside(); Aside(); }
                return;
            }
            if (target != cam)
            {
#if !PUBLIC_EDITION
                live.Stop("camera changed");
#endif
                exposurePanel.Release(); target = cam;
            }
            double now = Time.realtimeSinceStartupAsDouble;
#if !PUBLIC_EDITION
            glareCost.Begin();
#endif
            exposurePanel.Glare(cam, cam.transform.position, exposure.Fresh ? exposure.Multiplier : (float?)null, Time.unscaledDeltaTime, now);
#if !PUBLIC_EDITION
            glareCost.End();
            LiveKeys(now);
            // 0.1.4: during a session the menu key opens the menu, which ends every measurement and restores the starting values.
            // Where the menu cannot open (another game window, blocked input) the same key stops the session, as before.
            bool stop = live.Active && !open && Application.isFocused && PhoenixInput.PhysicalKey(Key, 1);
#endif
            if (!open && Application.isFocused && Cursor.lockState == CursorLockMode.Locked &&
                PhoenixInput.GameplayInputAllowed && PhoenixInput.TextInputOwner == null &&
                PhoenixInput.GetKeyDown(Key) && !Held())
            {
                if (Busy())
                {
#if !PUBLIC_EDITION
                    if (stop) live.Stop("menu key");
#endif
                    ModLog.Write("key already bound; blocked"); return;
                }
                attached = Integration.Additional;
                try
                {
                    if (!Show())
                    {
#if !PUBLIC_EDITION
                        if (stop) live.Stop("menu key");
#endif
                        ModLog.Write("No active display panel with theme"); return;
                    }
                    previous = Cursor.lockState; visible = Cursor.visible;
                    open = true;
                    life.Opened();
                    PhoenixInput.BeginTextInput(this);
#if !PUBLIC_EDITION
                    live.MenuOpened(now);
#endif
                }
                finally { if (!open) { surface?.Dispose(); surface = null; attached = null; } }
                ModLog.Write($"menu open frame={Time.frameCount}");
            }
            else if (open && (PhoenixInput.TextKeyDown(Key, this) || PhoenixInput.TextKeyDown(KeyCode.Escape, this) ||
                walking && Application.isFocused && PhoenixInput.PhysicalKey(Key, 1)))
                closing = true;
#if !PUBLIC_EDITION
            if (stop && !open) live.Stop("menu key");
#endif
            bool input = open && Menu();
            // 0.1.1: stored settings start with the world. Before, they waited for the first opening of the menu.
            if (master.On && (open || exposurePanel.Wanted)) activated = true;
#if PUBLIC_EDITION
            if (open || exposurePanel.GlareNear) exposure.Poll(cam);
#else
            if (open || live.Active || exposurePanel.GlareNear) exposure.Poll(cam);
            liveCost.Begin();
            live.Tick(now);
            Card(now);
            liveCost.End();
            ReportStatus(PhoenixUltraGI.NativeObserver.LocalWorld ? "ready" : "not local");
#endif
            if (!input) return;
            var mouse = PhoenixInput.MousePosition;
            bool held = PhoenixInput.PhysicalMouseButton(0, 0), down = PhoenixInput.PhysicalMouseButton(0, 1);
            var point = new Vector2(mouse.x, Screen.height - mouse.y);
#if !PUBLIC_EDITION
            if (down && !closing && card != null && !surface.Over(point) && card.Hit(point) is int choice && choice > 0) live.Answer(live.Notes.Request, choice, now);
#endif
            if (!closing && !surface.Update(point, down, held)) closing = true;
            if(!held)exposurePanel.Save();
        }
    }
}
