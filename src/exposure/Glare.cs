using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace PhoenixGlobalIllumination
{
    // 0.1.5 Adaptive Light Glare: menu rows, settings and the frame step. Independent of Eye Adaptation and Natural Vision: it
    // uses no camera hook, writes nothing into HDRP and works with both of them OFF. It reads the exposure and LiftGammaGain.
    internal sealed partial class ExposurePanel
    {
        const double SearchSeconds=.25;
        const float Beyond=2; // m: a plant is known this much before it begins to change, and is let go only behind it
        const string GlareName="Adaptive Light Glare";
        SettingsState.Field glareOn,glareBy,glareFrom;
        readonly PlantGlare plants=new PlantGlare(ModLog.Write);
        readonly List<GameObject> models=new List<GameObject>();
        double search;
        float seen=1; // HDRP's exposure multiplier when it was last read
        float gain=1,power=1; // the game's Brightness and Gamma settings, see GlareModel.Behind
        bool glareBroken;
        // The exposure is read only while a plant is near.
        internal bool GlareNear=>plants.Count>0;
        internal string GlareText=>glareBroken?"stopped":FormattableString.Invariant($"plants={plants.Count} lowered={plants.Lowered} stops={plants.Most:0.00} nearest={plants.Nearest:0.0} multiplier={seen:0.###} gain={gain:0.###} power={power:0.###}");
        internal (float nearest,float stops) GlareReading=>(plants.Nearest,plants.Most);
        internal string PlantText=>glareBroken?"stopped":plants.Describe();
        void GlareSetup(Tab tab)
        {
            tab.Items.Add(Heading(GlareName));
            SettingsState.Field Row(string name,int min,int max,int start,string unit,string tip)
            {
                var f=new SettingsState.Field(glow,tab.Title,name,name,min,max,unit){Original=start};
                f.UI.Tooltip=()=>tip;tab.Items.Add(f.UI);return f;
            }
            glareOn=Row(GlareName,0,1,0,null,"Glowing plants dazzle less when you are near");
            glareBy=Row("Glare Reduction",0,100,70,"%","How much of the dazzling part goes");
            glareFrom=Row("Activation Distance",GlareModel.MinDistance,GlareModel.MaxDistance,10," m","Where the glow begins to fade");
            glareBy.Active=glareFrom.Active=()=>glareOn.Desired==1;
            glow.Load();
        }
        // Once per frame in LateUpdate, with or without the menu. exposure: null while there is no reading.
        internal void Glare(Camera cam,Vector3 eye,float? exposure,float dt,double now)
        {
            if(glareBroken)return;
            bool on=glareOn.Sample(0)==1;
            int by=glareBy.Sample(70),from=glareFrom.Sample(10);
            foreach(var f in glow.Fields)f.Pending=false;
            if(Parked || !on || by==0){plants.Release();search=0;return;}
            if(exposure>0)seen=exposure.Value;
            try
            {
                if(now>=search){search=now+SearchSeconds;Grading(cam);PlantFinder.Find(eye,from+Beyond,models);plants.Found(models);models.Clear();}
                plants.Frame(eye,seen,gain,power,by/100f,from,dt);
            }
            catch(Exception e)
            {
                glareBroken=true;foreach(var f in glow.Fields)f.Visible=false;
                ModLog.Write("adaptive light glare stopped "+e);
                plants.Release();
            }
        }
        // As HDRP's ColorUtils.PrepareLiftGammaGain does it for the grey values that the game writes. A camera without them keeps the last ones.
        void Grading(Camera cam)
        {
            var g=HDCamera.GetOrCreate(cam).volumeStack?.GetComponent<LiftGammaGain>();
            if(g){gain=1+g.gain.value.w;power=1/Math.Max(1+g.gamma.value.w,.001f);}
        }
        partial void ReleaseGlare(){plants.Release();search=0;}
    }
}
