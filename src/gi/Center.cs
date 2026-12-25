using System;
using System.IO;
using System.Collections.Generic;
using PhoenixGlobalIllumination;
using UnityEngine;
using C=InferSSD.PhoenixUltraGI.Shaders.PhoenixShaderContract;

namespace PhoenixUltraGI
{
    public sealed partial class NativeObserver : ISection
#if !PUBLIC_EDITION
        , IDiagnosticRows
#endif
    {
        IDisposable lease;
        string file;
        bool dirty, saveError;
        double due, settingsLogAt=double.PositiveInfinity;
#if !PUBLIC_EDITION
        double lastGpuFrameMs,lastCpuFrameMs;
#endif
        int settingsLogs, rays=C.GiRaysDefault, resolution=C.GiResolutionHalf; // 0.3.10: rays 8..128, resolution mode
        internal int softness=C.GiSoftnessDefault, stability=C.GiStabilityDefault; // 0.3.12: percent, persisted
        internal int falloff=GiFalloff.Default; // 0.1.4: percent, persisted
        public string Title => "Global Illumination";
        // 0.1.1 "Mod Enabled" OFF. giEnabled is what the engine does; Wanted is the owner's setting, which is kept.
        bool masterOff, wanted;
        double masterReleaseAt;
        internal const double MasterReleaseSeconds=30; // GPU memory stays this long, so that ON is immediate in a comparison
        bool Wanted => masterOff ? wanted : giEnabled;
        void Want(bool on){if(masterOff)wanted=on;else if(giEnabled!=on)ToggleGi();}
        internal void Master(bool on)
        {
            if(on!=masterOff)return;
            if(!on){wanted=giEnabled;if(giEnabled)ToggleGi();masterOff=true;masterReleaseAt=Time.realtimeSinceStartupAsDouble+MasterReleaseSeconds;}
            else{masterOff=false;Want(wanted);}
        }
        internal bool MasterRelease=>masterOff && Time.realtimeSinceStartupAsDouble>=masterReleaseAt;
        public string Status => masterOff ? "GI OFF (mod is OFF)" : saveError ? "GI preferences could not be saved" :
            !Allowed(WorldScript.instance) ? "GI requires local single-player" :
            !giEnabled ? "GI OFF" : failed ? "GI unavailable" :
#if !PUBLIC_EDITION
            settings.View != C.GiViewNormal ? "Diagnostic view " + C.GiViewShort[settings.View] + " active (Diagnostics)" :
#endif
            string.IsNullOrEmpty(IndicatorTitle) ? "GI starting" : IndicatorTitle;
        public IReadOnlyList<Parameter> Parameters {get; private set;}
#if !PUBLIC_EDITION
        // 0.3.12: the GI view selector and its explanation live in the Diagnostics category.
        public IReadOnlyList<Parameter> DiagnosticRows {get; private set;}
#endif
        internal void Connect(string folder)
        {
            file=Path.Combine(folder,"gi-v1.cfg");
            try {
                if(File.Exists(file) && new FileInfo(file).Length<=64) {
                    var a=File.ReadAllText(file).Trim().Split('|');
                    // 0.3.10: optional sixth field, GI resolution in percent (50 / 75 / 100). 0.3.9 files have five
                    // fields and rays 4 / 8 / 12; a stored ray count maps to the nearest supported level.
                    // 0.3.12: optional seventh and eighth fields, GI Softness and GI Stability in percent (0..100).
                    // 0.1.4: optional ninth field, GI Light Falloff in percent, written only above 0.
                    // The GI view is never stored: every session starts in Normal.
                    if((a.Length==5 || a.Length==6 || a.Length==8 || a.Length==9) && a[0]=="1" && (a[1]=="0" || a[1]=="1") &&
                        int.TryParse(a[2],out int power) && power>=0 && power<=80 &&
                        int.TryParse(a[3],out int distance) && distance>=2 && distance<=16 &&
                        int.TryParse(a[4],out int r) && r>=1 && r<=C.GiMaxRays &&
                        (a.Length==5 || (int.TryParse(a[5],out int pct) && C.GiResolutionMode(pct)>=0)) &&
                        (a.Length<8 || (int.TryParse(a[6],out int soft) && soft>=0 && soft<=100 && int.TryParse(a[7],out int stab) && stab>=0 && stab<=100)) &&
                        (a.Length<9 || (int.TryParse(a[8],out int fall) && fall>=0 && fall<=GiFalloff.Max))) {
                        rays=C.GiRayLevels[C.GiRayLevel(r)]; settings.SetIntensity(power*.1f);
                        if(a.Length>=6) resolution=C.GiResolutionMode(int.Parse(a[5]));
                        if(a.Length>=8) { softness=int.Parse(a[6]); stability=int.Parse(a[7]); }
                        if(a.Length==9) falloff=int.Parse(a[8]);
                        settings.SetTraceCells(distance*2);
                        giEnabled=a[1]=="1";
                    }
                }
            } catch(Exception e){Debug.LogWarning(Prefix+e.Message);}
            Parameter Row(string name,Func<int> get,Action<int> set,int min,int max,int def,string unit,Func<int,string> format)
            {
                void Change(int v) {
                    set(v);
                    statsSoon=true;
                    settingsLogAt=Time.realtimeSinceStartupAsDouble+1.2;
                    dirty=true; due=Time.realtimeSinceStartupAsDouble+.45;
                }
                return new Parameter(name,()=>new Reading(true,!masterOff && Allowed(WorldScript.instance),get(),unit==null?"Default OFF":""),Change,unit,min,max){
                    Native=()=>def,NativeLabel=()=>format(def),Format=format,ResetOne=()=>Change(def)};
            }
#if !PUBLIC_EDITION
            var view=Row("GI View",()=>settings.View,v=>settings.SetView(v),0,C.GiViewLast,0,"",v=>v>=0 && v<C.GiViewShort.Length?C.GiViewShort[v]:"Normal");
            view.Cycle=true;
            view.Tooltip=()=>ViewTips[Math.Max(0,Math.Min(ViewTips.Length-1,settings.View))];
#endif
            int RayIndex(int v)=>Math.Max(0,Math.Min(C.GiRayLevels.Length-1,v));
            int ResIndex(int v)=>Math.Max(0,Math.Min(C.GiResolutionFull,v));
            Parameter Tip(Parameter p,string text){p.Tooltip=()=>text;return p;}
            Parameters=new[]{
                Tip(Row("GI Enabled",()=>Wanted?1:0,v=>Want(v==1),0,1,0,null,v=>v==0?"OFF":"ON"),"Bounce light added to the native image"),
                Tip(Row("GI Intensity",()=>Power,v=>settings.SetIntensity(.1f*v),0,80,10,"",v=>(v*.1f).ToString("F1")+"x"),"1.0x physical; above 1.0x = diagnostic gain"),
                Tip(Row("Trace Distance",()=>Range,v=>settings.SetTraceCells(v*2),2,16,16,"",v=>(v*2)+" cells"),"Bounce ray length in blocks"),
                Tip(Row("GI Quality",()=>C.GiRayLevel(rays),v=>rays=C.GiRayLevels[RayIndex(v)],0,C.GiRayLevels.Length-1,C.GiRayLevel(C.GiRaysDefault),"",v=>C.GiRayLevels[RayIndex(v)]+" rays"),"Rays per face: less noise, more GPU time"),
                Tip(Row("GI Resolution",()=>resolution,v=>resolution=ResIndex(v),0,C.GiResolutionFull,C.GiResolutionHalf,"",v=>C.GiResolutionPercent[ResIndex(v)]+"%"),"GI trace size; native resolution unchanged"),
                Tip(Row("GI Softness",()=>softness,v=>softness=Math.Max(0,Math.Min(100,v)),0,100,C.GiSoftnessDefault,"",v=>v+"%"),"Less GI noise; keeps falloff and textures"),
                Tip(Row("GI Stability",()=>stability,v=>stability=Math.Max(0,Math.Min(100,v)),0,100,C.GiStabilityDefault,"",v=>v+"%"),"Steadier GI; real light changes stay fast"),
                Tip(Row("GI Light Falloff",()=>falloff,v=>falloff=Math.Max(0,Math.Min(GiFalloff.Max,v)),0,GiFalloff.Max,GiFalloff.Default,"",v=>v+"%"),"Bounce light fades with distance from its source"),
#if !PUBLIC_EDITION
                Info("GPU",()=>!giEnabled?"OFF":IndicatorStatus==GiStatus.Active ? $"Lit {gpuStats[C.GiStatLit]} / bounce {gpuStats[C.GiStatNewLit]}":
                    (IndicatorDetail??"").Length>30 ? IndicatorDetail.Substring(0,29)+"…":IndicatorDetail),
                Info("Composite",()=>giEnabled && cmpConfirmations>0 ? CompositeLabel():"—"),
                Info("Native room / depth",()=>WorldScript.instance?.localPlayerInstance is LocalPlayerScript p ?
                    p.CurrentRoomID+" / "+SurvivalAtmospherics.mrLerpedDepth.ToString("F3"):"—"),
                Info("Sun / exposure",()=> (SunControl.instance==null?"—":SunControl.instance.CurrentIntensity.ToString("G4"))+" / "+
                    (cmpConfirmations==0 || !giEnabled?"—":BitConverter.Int32BitsToSingle((int)cmpStats[C.GiCmpExposure]).ToString("G4")))
#endif
            };
#if !PUBLIC_EDITION
            DiagnosticRows=new[]{
                view,
                Info("Selected view",()=>ViewTips[Math.Max(0,Math.Min(ViewTips.Length-1,settings.View))])
            };
#endif
            lease=Integration.Attach(this);
            registered=true;
        }
#if !PUBLIC_EDITION
        string CompositeLabel()
        {
            if(settings.View!=0)return "Diagnostic view";
            var text=CompareVerdict(cmpStats);
            if(text.StartsWith("MISMATCH",StringComparison.Ordinal))return "RGB mismatch";
            if(text.Contains("adds nothing"))return "Centre: zero";
            return text.Contains("was added") ? "Centre: GI added" : "Waiting";
        }
        // 0.3.10 GI View explanations (status line while the row is hovered; 0.3.12: also the Selected view row).
        static readonly string[] ViewTips={"Gameplay: native image + GI","Bounce light reaching surfaces, no albedo","Exactly what GI adds in Normal","GI light model direct light, no albedo","Surface colour GI multiplies (GBuffer)","Native smoothness: bright = sharp highlights"};
        static Parameter Info(string title,Func<string> text)=>new Parameter(title,()=>new Reading(true,false,0,text()),_=>{}){Diagnostic=true};
#endif
        int Power=>(int)Math.Round(settings.Intensity*10);
        int Range=>(int)Math.Round(settings.TraceCells/2);
        public void RestoreDefaults()
        {
            Want(false);
            rays=C.GiRaysDefault;resolution=C.GiResolutionHalf;softness=C.GiSoftnessDefault;stability=C.GiStabilityDefault;falloff=GiFalloff.Default;settings.Reset();dirty=true;due=0;
        }
        void FlushIfDue(bool force=false)
        {
            if(
#if !PUBLIC_EDITION
                SaveHold.On ||
#endif
                !dirty || (!force && Time.realtimeSinceStartupAsDouble<due))return;
            dirty=false;
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                var tmp=file+".tmp";
                File.WriteAllText(tmp,$"1|{(Wanted?1:0)}|{Power}|{Range}|{rays}|{C.GiResolutionPercent[Math.Max(0,Math.Min(C.GiResolutionFull,resolution))]}|{softness}|{stability}{(falloff>0?"|"+falloff:"")}");
                if(File.Exists(file))File.Replace(tmp,file,null);else File.Move(tmp,file);
                saveError=false;
            } catch(Exception e){saveError=true;Debug.LogWarning(Prefix+e.Message);}
        }
        // 0.3.17 Share Settings: true when the current values are on disk.
        internal bool SaveNow(){if(!dirty && !saveError)return true;dirty=true;FlushIfDue(true);return !dirty && !saveError;}
        internal IEnumerable<ShareItem> ShareItems()
        {
            // The first eight rows are the GI settings; the rows after them are information. GI View is not among them.
            for(int i=0;i<8;i++)
            {
                var p=Parameters[i];
                // GI Light Falloff came with 0.1.4 (schema 2). 0 % is the light of the versions before it.
                yield return new ShareItem{Key="GI/"+p.Name,Label=p.Name,Min=p.Min,Max=p.Max,Scope=ShareScope.Gi,Since=i<7?1:2,Legacy=0,Get=()=>p.Read().Value,Set=v=>p.Force(v.Value),Show=v=>p.Display(v)};
            }
        }
        internal void Disconnect()
        {
            registered=false;
            lease?.Dispose();lease=null;
            FlushIfDue(true);
            try{StopObserver("menu disabled");}catch(Exception e){Debug.LogException(e);}
        }
        void LogChange()
        {
            double now=Time.realtimeSinceStartupAsDouble;
            if(now<settingsLogAt)return;
            settingsLogAt=double.PositiveInfinity;
#if PUBLIC_EDITION
            if(settingsLogs++<24)Log(FormattableString.Invariant($"settings rays={rays} res={C.GiResolutionPercent[Math.Max(0,Math.Min(C.GiResolutionFull,resolution))]}% softness={softness}% stability={stability}% falloff={falloff}% {settings.Describe()} gi={(giEnabled ? "ON" : "OFF")} frame={Time.frameCount}"));
        }
#else
            if(settingsLogs++<24)Log(SettingsRecord(now));
        }

        private string SettingsRecord(double now)
        {
            string Age(double at) => double.IsInfinity(at) ? "none" : (now - at).ToString("F1", System.Globalization.CultureInfo.InvariantCulture) + "s";
            var a = applied;
            return FormattableString.Invariant($"settings rays={rays} res={C.GiResolutionPercent[Math.Max(0,Math.Min(C.GiResolutionFull,resolution))]}% softness={softness}% stability={stability}% falloff={falloff}% {settings.Describe()} gi={(giEnabled ? "ON" : "OFF")} revision={settings.Revision} ") +
                FormattableString.Invariant($"applied={(a.Valid ? a.Revision : -1)}/pass{(a.Valid ? a.Pass : -1)} frame={Time.frameCount} gpuFrame={lastGpuFrameMs:F2}ms {CpuText} ") +
                $"| gpu age={Age(confirmedAt)} {StatsText(gpuStats)} | composite age={Age(cmpAt)} {(cmpConfirmations == 0 ? "none" : CompareText(cmpStats))}";
        }
#endif
    }}
