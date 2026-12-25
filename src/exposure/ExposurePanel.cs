using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using Field=PhoenixGlobalIllumination.SettingsState.Field;
using F=UnityEngine.Rendering.HighDefinition.FrameSettingsField;

namespace PhoenixGlobalIllumination
{
    // Eye Adaptation and Natural Vision: menu rows, transient per-camera HDRP bindings, settings files and GPU frame time.
    // 0.1.5 Adaptive Light Glare has its rows and its settings file here too. Its work is in Glare.cs.
    internal sealed partial class ExposurePanel
    {
        sealed class Tab:ISection
        {
            internal readonly List<Parameter> Items=new List<Parameter>();
            internal ExposurePanel Owner;
            public string Title{get;set;}
            public string Status=>Array.Exists(Owner.files,s=>s.Failed)?"Settings file error":"Arrow resets one slider     /     "+Owner.gpu;
            public IReadOnlyList<Parameter> Parameters=>Items;
            public void RestoreDefaults()=>Owner.Reset();
        }
        readonly SettingsState eye, vision, glow;
        readonly SettingsState[] files;
        Tab section;
        internal ISection Section=>section;
        readonly List<Action> sample=new List<Action>(), restore=new List<Action>();
        readonly FrameTiming[] timing=new FrameTiming[1];
        string gpu="GPU timing unavailable";
        HDCamera hd;
        int cameraId,last=-100;
        bool inside,blocked,timingFailed;
        internal ExposurePanel(string folder)
        {
            eye=new SettingsState(Path.Combine(folder,"eye-v1.cfg"),ModLog.Write);
            vision=new SettingsState(Path.Combine(folder,"vision-v1.cfg"),ModLog.Write);
            glow=new SettingsState(Path.Combine(folder,"glare-v1.cfg"),ModLog.Write);
            files=new[]{eye,vision,glow};
            EyeSetup();
            GlareSetup(section);
        }
        Tab Page(string title)
        {
            return section=new Tab{Title=title,Owner=this};
        }
        bool Flag(F f)=>hd.frameSettings.IsEnabled(f);
        bool Post(F f)=>Flag(F.Postprocess) && Flag(f) && CoreUtils.ArePostProcessesEnabled(hd.camera);
        T Get<T>() where T:VolumeComponent=>hd.volumeStack.GetComponent<T>();

        void Bind<T>(Field[] fields,Func<bool> gate,Func<T> read,Action<T> write,Func<T,T> adjust,Func<T,string> describe=null)
        {
            string ShowValue(T v)=>describe==null?v.ToString():describe(v);
            var frame=new FrameValue<T>(read,write);
            bool wasAvailable=false,broken=false;
            int previousTarget=0;
            sample.Add(()=>{
                bool available=false;
                if(!broken)
                    try{available=gate();}
                    catch(Exception e){broken=true;ModLog.Write(fields[0].Key+" unavailable "+e);}
                if(!available)
                {
                    foreach(var f in fields)
                    {
                        f.Visible=false;
                        if(f.Pending || (wasAvailable && f.Desired.HasValue))
                            ModLog.Write($"{f.Key} camera={cameraId} original=unavailable requestedUI={f.Desired} applied=none reason=inactive frame gate, mode or target {gpu}");
                        f.Pending=false;
                    }
                    wasAvailable=false;return;
                }
                try
                {
                    int targetId=cameraId;
                    var original=read();
                    var requested=adjust(original);
                    frame.Apply(requested);
                    foreach(var f in fields)
                    {
                        if(f.Pending || ((!wasAvailable || previousTarget!=targetId) && f.Desired.HasValue))
                        {
                            string target="volumeStack#"+cameraId;
                            bool exact=EqualityComparer<T>.Default.Equals(frame.Applied,requested);
                            ModLog.Write($"{f.Key} target={target} original={ShowValue(original)} requestedUI={f.Desired?.ToString()??"game"} requested={ShowValue(requested)} applied={ShowValue(frame.Applied)} readback={(exact?"OK":"clamped/mismatch")} frame={Time.frameCount} {gpu}");
                        }
                        f.Pending=false;
                    }
                    previousTarget=targetId;wasAvailable=true;
                }
                catch(Exception e)
                {
                    broken=true;
                    foreach(var f in fields)f.Visible=false;
                    ModLog.Write($"{fields[0].Key} camera={cameraId} failed {e}");
                    frame.Restore();
                }
            });
            restore.Add(()=>{
                if(!frame.Restore())
                {
                    broken=true;
                    ModLog.Write(fields[0].Key+" restore mismatch or external change, suspended");
                }
            });
        }
        internal string VisionText=>vision.Fields[0].Desired!=1?"Off":FormattableString.Invariant($"{visionModel.Scene:0.0} EV / dark {100*visionModel.Dark:0}% / glare {100*visionModel.Glare:0}%");
        internal string Timing=>gpu;
        internal double GpuMs=>timing[0].gpuFrameTime;
        // Unity's own times of one recent frame: work of the main thread, its wait for the display, work of the render thread.
        internal double MainMs=>timing[0].cpuMainThreadFrameTime;
        internal double WaitMs=>timing[0].cpuMainThreadPresentWaitTime;
        internal double RenderMs=>timing[0].cpuRenderThreadFrameTime;
        // 0.1.1: a stored setting is reason enough to run. Before, everything waited for the first opening of the menu.
        // Adaptive Light Glare needs no camera binding, so it is no reason.
        internal bool Wanted=>Array.Exists(files,s=>s!=glow && s.Fields.Exists(f=>f.Desired.HasValue));
        // 0.1.1 mod OFF: nothing is bound or measured, the native values are back, the settings stay.
        internal bool Parked
        {
            get=>eye.Parked;
            set{if(eye.Parked==value)return;if(value)Release();foreach(var s in files)s.Parked=value;}
        }
        internal void Begin(Camera cam)
        {
            if(blocked || Parked)return;
            if(inside){End();blocked=true;ModLog.Write("exposure overlapping camera, suspended");return;}
            try
            {
                hd=HDCamera.GetOrCreate(cam);
                if(hd.volumeStack==null)return;
                cameraId=cam.GetInstanceID();last=Time.frameCount;inside=true;
                foreach(var run in sample)run();
            }
            catch(Exception e){ModLog.Write("exposure camera="+cameraId+" "+e);blocked=true;End();}
        }
        internal void End()
        {
            if(!inside)return;
            for(int i=restore.Count-1;i>=0;i--)
                try{restore[i]();}catch(Exception e){blocked=true;ModLog.Write("exposure restore failure "+e);}
            inside=false;hd=null;
        }
        // measure: keep the GPU frame time running while the mod is OFF, for the comparison.
        internal void Check(bool measure=false)
        {
            if(inside){End();blocked=true;ModLog.Write("exposure missing camera end, suspended");}
            if(blocked || Time.frameCount-last>2){foreach(var s in files)foreach(var f in s.Fields)f.Visible=false;}
            if(!timingFailed && !blocked && (measure || Time.frameCount-last<=2) && Time.frameCount%30==0)
            {
                try
                {
                    if(FrameTimingManager.IsFeatureEnabled())
                    {
                        FrameTimingManager.CaptureFrameTimings();
                        gpu=FrameTimingManager.GetLatestTimings(1,timing)>0 && timing[0].gpuFrameTime>0?
                            $"Recent GPU {timing[0].gpuFrameTime:0.00} ms":"GPU timing unavailable";
                    }
                }
                catch(Exception e){timingFailed=true;gpu="GPU timing unavailable";ModLog.Write("GPU timing "+e.Message);}
            }
        }
        internal void Reset(){foreach(var s in files)s.Reset();Save();}
        internal void Save(){foreach(var s in files)s.Save();}
        // 0.3.17 Share Settings: true when every changed value is on disk.
        internal bool SaveNow(){bool ok=true;foreach(var s in files)if(s.Dirty || s.Unsaved){s.Dirty=true;s.Save();ok&=!s.Dirty && !s.Failed;}return ok;}
        internal IEnumerable<ShareItem> ShareItems()
        {
            foreach(var s in files)foreach(var field in s.Fields)
            {
                var f=field;string Show(int v)=>f.UI.IsSwitch?v==1?"ON":"OFF":f.UI.Display(v);
                var item=new ShareItem{Key=f.Key,Label=f.UI.Name,Min=f.UI.Min,Max=f.UI.Max,Optional=true,Scope=ShareScope.Eye,Get=()=>f.Desired,Set=f.Change,Show=Show};
                // Adaptive Light Glare came with 0.1.5 (schema 3). The game has no such setting: no value means the default, OFF.
                if(s==glow){item.Since=3;item.Legacy=null;item.Unset=()=>Show(f.Original)+" (default)";}
                yield return item;
            }
        }
        partial void ReleaseVision();
        partial void ReleaseGlare();
        internal void Release(){End();ReleaseVision();ReleaseGlare();Save();foreach(var s in files)foreach(var f in s.Fields){f.Visible=false;f.Pending=f.Desired.HasValue;}last=-100;}
    }
}
