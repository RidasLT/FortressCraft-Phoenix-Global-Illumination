using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using PhoenixGlobalIllumination;
using UnityEngine;

namespace PhoenixGlobalIllumination
{
    // 0.3.14: connects Live Tuning to the menu parameters and to the game's own frame.
    public sealed partial class PhoenixGlobalIlluminationMod
    {
        LiveSession live;
        Parameter development;
        ExposureReader exposure;
        Parameter stay; // 0.1.4 "Stay Still"
        LiveStatus status;
        void ConnectLive(string folder)
        {
            exposure=new ExposureReader();
            exposurePanel.ExposureText=()=>exposure.Text;
            string files=Path.Combine(folder,"live");
            live=new LiveSession(files,LiveTargets,ScreenCapture.CaptureScreenshot,LiveReadings,
                "time,frame,ev,multiplier,gpu_ms,x,y,z,yaw,pitch,depth_lerp,room,sun,scene_ev,vision_dark,vision_glare,plant_m,plant_stops,card,slowest_ms,gc,glare_us,live_us,main_ms,wait_ms,render_ms",LiveSample,ModLog.Write,Hold,Veil);
            bool Allowed()=>(master==null || master.On) && PhoenixUltraGI.NativeObserver.LocalWorld;
            development=new Parameter("Live Tuning",()=>new Reading(true,Allowed(),live.Armed || live.Active?1:0,
                master!=null && !master.On?"Mod is OFF":live.Armed?"Starts when the menu closes":live.Active?"Goes on when the menu closes":live.Ended?"Session ended":""),v=>live.Arm(v==1))
                {ResetOne=()=>live.Arm(false),Native=()=>0,NativeLabel=()=>"OFF",Tooltip=()=>LiveTip};
            stay=new Parameter("Stay Still",()=>new Reading(true,Allowed() && (live.Armed || live.Active),live.Still?1:0,StayText(live)),v=>live.SetStill(v==1,Time.realtimeSinceStartupAsDouble))
                {ResetOne=()=>live.SetStill(false,Time.realtimeSinceStartupAsDouble),Native=()=>0,NativeLabel=()=>"OFF",Tooltip=()=>StayTip};
            status=new LiveStatus(Path.Combine(files,"mod.txt"),Release.Version+Release.Build,typeof(PhoenixGlobalIlluminationMod).Module.ModuleVersionId.ToString("N"),
                System.Diagnostics.Process.GetCurrentProcess().Id,ModLog.Write);
        }
        internal const string LiveTip="NUM * opens this menu and pauses the session. OFF ends it.", StayTip="No walking, no camera turning. NUM 0 releases it at any time.";
        internal static string StayText(LiveSession live)=>live.Locked?LiveSession.LockedText:live.Still?"Locks when the menu closes":live.Active || live.Armed?LiveSession.FreeText:"Only with Live Tuning";
        void ReportStatus(string world)=>status.Report(world,master.On,live.Active?live.Paused?"paused":"active":live.Armed?"armed":"off");
        // The movement lock, through the game's own rule list. It stops walking, looking and building in the game only: the
        // menu key, the pause screen and every Windows shortcut work as always. The game itself goes on.
        const string HoldRules="PhoenixGlobalIllumination.Hold";
        void Hold(bool on)
        {
            if(on)UIManager.AddUIRules(HoldRules,UIRules.RestrictMovement|UIRules.RestrictLooking|UIRules.RestrictBuilding|UIRules.RestrictInteracting);
            else UIManager.RemoveUIRules(HoldRules);
        }
        // 0.1.4 the message card. It is made when a session has something to show, and removed with the session.
        LiveCard card;
        int cardVersion=-1, veilFrame;
        LiveSession.Phase cardPhase;
        bool cardLocked, cardLithuanian, cardAway, veiled, answerKeys, closeKey;
        double cardRetry, notice;
        // The card leaves the picture: true when it has been out of three finished frames. While it is out it cannot appear.
        const int VeilFrames=3;
        bool Veil(bool on)
        {
            if(on && !veiled)
            {
                veilFrame=card!=null && card.Shown?Time.frameCount+VeilFrames:Time.frameCount;
                veiled=true;Away(true);
            }
            else if(!on && veiled){veiled=false;Away(!KeysFree());}
            return Time.frameCount>=veilFrame;
        }
        // 0.1.5 the number pad belongs to the game's own window, pause screen, console or text field while one is open. This
        // mod's own menu leaves it free.
        bool KeysFree()=>!UIManager.GamePaused && !global::Console.IsOpen && !UIManager.mbEditingTextField &&
            (ReferenceEquals(PhoenixInput.TextInputOwner,this) || PhoenixInput.TextInputOwner==null && !UIManager.CursorShown);
        void Away(bool on)
        {
            if(cardAway==on)return;
            cardAway=on;card?.Hide(on);
            if(!on)cardVersion=-1; // the owner may have changed the keys meanwhile
        }
        void Card(double now)
        {
            if(!live.Active){if(card!=null){card.Dispose();card=null;}cardVersion=-1;return;}
            var notes=live.Notes;
            if(card!=null && !card.Alive){card.Dispose();card=null;}
            if(card==null)
            {
                if(now>=cardRetry)
                {
                    cardRetry=now+1;var made=new LiveCard();
                    if(made.Open()){card=made;cardAway=false;cardVersion=-1;}
                    else ModLog.Write("live card: no display panel with theme");
                }
                // Without a card the game's own message line says why nothing moves.
                if(card==null && live.Locked && !veiled && now>=notice && UIManager.instance){notice=now+.5;UIManager.instance.SetInfoText(LiveSession.LockedText+". "+LiveCard.Key("0",LiveCard.English.Unlock)+".",1f);}
                if(card==null)return;
            }
            // 0.1.5 the card is on the screen only where its keys count. So it never covers the inventory or a machine window, and
            // never shows a key that does nothing.
            Away(veiled || !KeysFree());
            card.Place();
            var phase=live.Current(now);
            if(cardVersion==notes.Version && cardLocked==live.Locked && cardPhase==phase && cardLithuanian==live.Lithuanian)return;
            cardVersion=notes.Version;cardLocked=live.Locked;cardPhase=phase;cardLithuanian=live.Lithuanian;
            answerKeys=!(Bound("numpad1") || Bound("numpad2") || Bound("numpad3"));
            closeKey=!Bound("numpadPeriod");
            card.Draw(notes,phase,live.Locked,answerKeys,closeKey,live.Lithuanian?LiveCard.Lithuanian:LiveCard.English);
        }
        // The owner's keys during a session. They belong to nobody in the game, take nothing away from it and need no cursor.
        // NUM 0 always releases. The others count only while the card is on the screen, and never when the owner has given one of
        // them to an action of the game.
        void LiveKeys(double now)
        {
            slowest=Math.Max(slowest,Time.unscaledDeltaTime);
            if(!live.Active || !Application.isFocused)return;
            if(live.Locked && PhoenixInput.PhysicalKey(KeyCode.Keypad0,1))live.Free(now);
            var notes=live.Notes;
            if(!notes.Visible || card==null || !card.Shown && !veiled || !KeysFree())return;
            if(answerKeys)for(int i=1;i<=notes.Options.Length;i++)
                if(PhoenixInput.PhysicalKey(KeyCode.Keypad0+i,1)){live.Answer(notes.Request,i,now);return;}
            if(closeKey && PhoenixInput.PhysicalKey(KeyCode.KeypadPeriod,1))live.Dismiss(notes.Id,now);
        }
        // The complete allowlist. Values are the menu's own integer steps.
        IReadOnlyDictionary<string,Parameter> LiveTargets()
        {
            var map=new Dictionary<string,Parameter>(StringComparer.Ordinal);
            void Add(string key,IReadOnlyList<Parameter> rows,string name)
            {
                if(rows!=null)foreach(var p in rows)if(p.Name==name && !p.Heading){map.Add(key,p);return;}
                ModLog.Write("live parameter missing "+key);
            }
            if(gi)
            {
                Add("gi.enabled",gi.Parameters,"GI Enabled");
                Add("gi.intensity",gi.Parameters,"GI Intensity");
                Add("gi.distance",gi.Parameters,"Trace Distance");
                Add("gi.quality",gi.Parameters,"GI Quality");
                Add("gi.resolution",gi.Parameters,"GI Resolution");
                Add("gi.softness",gi.Parameters,"GI Softness");
                Add("gi.stability",gi.Parameters,"GI Stability");
                Add("gi.falloff",gi.Parameters,"GI Light Falloff");
                Add("gi.view",gi.DiagnosticRows,"GI View");
            }
            var eye=exposurePanel.Section.Parameters;
            Add("eye.enabled",eye,"Eye Adaptation");
            Add("eye.strength",eye,"Adaptation Strength");
            Add("eye.boost",eye,"Maximum Dark Boost");
            Add("eye.dark",eye,"Light to Dark Time");
            Add("eye.light",eye,"Dark to Light Time");
            Add("vision.enabled",eye,"Natural Vision");
            Add("vision.desaturation",eye,"Dark Desaturation");
            Add("vision.shift",eye,"Dark Color Shift");
            Add("vision.glare",eye,"Light Recovery Glare");
            Add("glare.enabled",eye,"Adaptive Light Glare");
            Add("glare.reduction",eye,"Glare Reduction");
            Add("glare.distance",eye,"Activation Distance");
            return map;
        }
        static string N(double v)=>v.ToString("0.####",CultureInfo.InvariantCulture);
        // One row of the recording also names the slowest frame since the row before, the count of garbage collections, and the
        // main-thread time per frame of Adaptive Light Glare and of Live Tuning itself with its card. The last three are Unity's times
        // of one recent frame: main thread, its wait for the display, render thread. They are read together with the GPU time.
        float slowest;
        readonly StepCost glareCost=new StepCost(),liveCost=new StepCost();
        string LiveSample(){string row=LiveTrace()+","+N(slowest*1000)+","+GC.CollectionCount(0).ToString(CultureInfo.InvariantCulture)+","+N(glareCost.Take())+","+N(liveCost.Take())+","+N(exposurePanel.MainMs)+","+N(exposurePanel.WaitMs)+","+N(exposurePanel.RenderMs);slowest=0;return row;}
        string LiveTrace()
        {
            var t=target?target.transform:null;
            var p=t?t.position:Vector3.zero;var a=t?t.eulerAngles:Vector3.zero;
            var player=WorldScript.instance?.localPlayerInstance;
            return string.Join(",",N(Time.realtimeSinceStartupAsDouble),Time.frameCount.ToString(CultureInfo.InvariantCulture),
                exposure.Fresh?N(exposure.Ev):"",exposure.Fresh?N(exposure.Multiplier):"",N(exposurePanel.GpuMs),N(p.x),N(p.y),N(p.z),N(a.y),N(a.x),
                N(SurvivalAtmospherics.mrLerpedDepth),player?player.CurrentRoomID.ToString(CultureInfo.InvariantCulture):"",
                SunControl.instance?N(SunControl.instance.CurrentIntensity):"",N(exposurePanel.VisionReading.scene),N(exposurePanel.VisionReading.dark),N(exposurePanel.VisionReading.glare),N(exposurePanel.GlareReading.nearest),N(exposurePanel.GlareReading.stops),card==null || !card.Shown?"0":live.Notes.Visible?"2":"1"); // card: 1 the strip, 2 with a message
        }
        string LiveReadings()
        {
            var b=new StringBuilder();
            b.Append("version=").Append(Release.Version+Release.Build).Append('\n');
            b.Append("card=").Append(veiled?"out of the picture":card!=null && card.Shown?"shown":"none").Append('\n');
            b.Append("trace=").Append(LiveTrace()).Append('\n');
            b.Append("screen=").Append(Screen.width).Append('x').Append(Screen.height).Append('\n');
            if(gi)b.Append("gi=").Append(gi.LiveReading()).Append('\n');
            b.Append("glare=").Append(exposurePanel.GlareText).Append('\n');
            b.Append("plant=").Append(exposurePanel.PlantText).Append('\n');
            return b.ToString();
        }
    }
}
