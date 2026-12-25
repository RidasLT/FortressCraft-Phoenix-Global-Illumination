using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PhoenixGlobalIllumination;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

// 0.1.5 Adaptive Light Glare.
static partial class EyeTests
{
    static float At(float ev)=>MathF.Pow(2,-ev)/1.2f; // HDRP's exposure multiplier
    // The game's Brightness and Gamma settings as its SurvivalAtmospherics writes them into HDRP, and what HDRP then shows before the tone curve.
    static readonly (float brightness,float gamma)[] sliders={(.15f,1.5f),(0,1.5f),(.5f,1.5f),(2,1.5f),(.15f,1),(.15f,2.2f),(1,5)}; // the first pair is the game's default
    static (float gain,float power) Slid((float brightness,float gamma) s)=>(s.brightness+.05f,1/MathF.Max(s.gamma-.25f,.001f));
    static float Shown(float scene,(float gain,float power) g)=>MathF.Pow(scene*g.gain,g.power);
    static float Body((float,float) s){var g=Slid(s);return GlareModel.Behind(GlareModel.KeepBody,g.gain,g.power);}
    static float Spots((float,float) s){var g=Slid(s);return GlareModel.Behind(GlareModel.KeepSpots,g.gain,g.power);}
    static void GlareRules()
    {
        Console.WriteLine("--- 7. Adaptive Light Glare rules");
        bool ends=true,falls=true,soft=true;
        for(int d=GlareModel.MinDistance;d<=GlareModel.MaxDistance;d++)
        {
            if(GlareModel.Nearness(d,d)!=0 || GlareModel.Nearness(d+5,d)!=0 || GlareModel.Nearness(d*GlareModel.Near,d)!=1 || GlareModel.Nearness(0,d)!=1)ends=false;
            for(float m=0;m<d+1;m+=.01f)
            {
                float a=GlareModel.Nearness(m,d),b=GlareModel.Nearness(m+.01f,d);
                if(b>a)falls=false;
                if(a-b>1.6f*.01f/(d*(1-GlareModel.Near)))soft=false;
            }
            if(GlareModel.Nearness(d-.01f*d,d)>.001f || GlareModel.Nearness(d*(GlareModel.Near+.01f),d)<.999f)soft=false; // no edge at either end
        }
        Check(ends,"every distance from 3 to 20 m: original at and beyond it, full reduction from a fifth of it on");
        Check(falls && soft,"in between it only grows towards the plant, without a step or an edge");
        float body=Body(sliders[0]),spots=Spots(sliders[0]);
        Check(GlareModel.Stops(55,At(0),body,0,1)==0 && GlareModel.Stops(55,At(0),body,1,0)==0,"0 % or out of reach: nothing is taken away");
        Check(GlareModel.Stops(1,At(0),body,1,1)==0 && GlareModel.Stops(2.4f,At(0),body,1,1)==0 && GlareModel.Stops(80,At(0),spots,1,1)==0 && GlareModel.Stops(1,At(-5),spots,1,1)==0,"a glow that does not dazzle stays, also at 100 %; so does the weak glow of the plants of the cold caverns in the dark");
        bool peak=true,share=true;float worst1=0;
        foreach(var s in sliders)foreach(float keep in new[]{GlareModel.KeepBody,GlareModel.KeepSpots})foreach(float glow in new[]{1f,15,55,512})foreach(float ev in new[]{0f,-2,-5,-9})
        {
            var g=Slid(s);float x=glow*At(ev),behind=GlareModel.Behind(keep,g.gain,g.power),full=GlareModel.Stops(glow,At(ev),behind,1,1);
            float off=Math.Abs(Shown(x*MathF.Pow(2,-full),g)/Math.Min(Shown(x,g),keep)-1);worst1=Math.Max(worst1,off);if(!(off<2e-3f))peak=false;
            foreach(float r in new[]{.25f,.5f,.75f})if(Math.Abs(GlareModel.Stops(glow,At(ev),behind,r,1)-r*full)>1e-4f)share=false;
        }
        Check(peak && GlareModel.KeepBody==.5f && GlareModel.KeepSpots==8,"100 %, whatever Brightness and Gamma the game is set to: a pod is shown at half of white and a glowing spot at eight times white, so it still shines","off by "+F(100*worst1)+" %");
        Check(share,"25, 50 and 75 % take away that share of the stops above it");
        float before=MathF.Log2(55*At(-5)/2),pod=GlareModel.Stops(55,At(-5),body,1,1),there=GlareModel.Nearness(3.3f,10),d4=there*MathF.Log2(512*At(-5)/GlareModel.Behind(2,.2f,.8f)),spot=GlareModel.Stops(512,At(-5),spots,1,there);
        Check(Math.Abs(pod-before)<.08f,"with the game's own Brightness and Gamma a pod looks as in 0.1.5-d3, which the owner chose in the game",$"{F(pod)} stops, {F(before)} before");
        Check(Math.Abs(spot-.75f*d4)<.06f,"100 % at a mushroom is the picture that the owner chose in the game: 75 % of 0.1.5-d4, whose 100 % was too dark",$"{F(spot)} stops at 3.3 m, {F(.75f*d4)} chosen, {F(d4)} too dark");
        Check(GlareModel.Stops(float.NaN,1,body,1,1)==0 && GlareModel.Stops(55,float.PositiveInfinity,body,1,1)==0 && GlareModel.Stops(55,0,body,1,1)==0 && GlareModel.Stops(0,5,body,1,1)==0 && GlareModel.Nearness(float.NaN,10)==0 &&
            new[]{(0f,1f),(-.1f,1),(float.NaN,1),(1,0),(1,float.NaN),(float.PositiveInfinity,1)}.All(g=>GlareModel.Stops(55,1,GlareModel.Behind(.5f,g.Item1,g.Item2),1,1)==0 && GlareModel.Stops(512,1,GlareModel.Behind(8,g.Item1,g.Item2),1,1)==0),"unusable readings change nothing");
        bool rate=true;var reached=new List<float>();
        foreach(float fps in new[]{30f,60,144}){float v=0,last=0;for(int i=0;i<fps*.4f;i++){v=GlareModel.Approach(v,5,1/fps);if(v<last || v>5)rate=false;last=v;}reached.Add(v);}
        Check(rate && reached.Max()-reached.Min()<.12f && reached[0]>4.2f && GlareModel.Approach(3,5,10)==5 && GlareModel.Approach(.004f,0,1/60f)==0,"changes run in at the same speed at 30, 60 and 144 fps, without overshoot, and really end",string.Join(" ",reached.Select(x=>F(x)))+" of 5 after 0.4 s");
        int level=GlareModel.Level(3,0),held=0;for(int i=0;i<200;i++)if(GlareModel.Level(3+(i%2==0?.006f:-.006f),level)==level)held++;
        Check(level==192 && held==200 && GlareModel.Level(0,1)==0 && GlareModel.Kept(0)==1 && GlareModel.Kept(64)==.5f && GlareModel.Kept(1)>.989f,"a trembling reading holds its level; one level is 1 % of brightness");
        // A walk to the plant and back, and a walk back and forth over the activation distance.
        foreach(float speed in new[]{3f,6,12})
        {
            float now=0;int was=0,worst=0,turns=0,dir=0;double end=0;var low=0f;
            float Path(float t)=>t<18/speed?18-speed*t:speed*t-18;
            for(int i=0;i<36/speed*60+60;i++)
            {
                float m=Math.Min(20,Path(i/60f));now=GlareModel.Approach(now,GlareModel.Stops(55,At(-3),body,.7f,GlareModel.Nearness(m,10)),1/60f);
                int l=GlareModel.Level(now,was);if(l!=was){int s=Math.Sign(l-was);if(dir!=0 && s!=dir)turns++;dir=s;}
                worst=Math.Max(worst,Math.Abs(l-was));was=l;low=Math.Max(low,now);end=l;
            }
            Check(end==0 && turns==1 && worst/64f<speed*.045f,$"walk past a plant at {F(speed)} m/s: down once, up once, exactly the original at the end",$"most {F(low)} stops, fastest change {F(worst/64f)} stops per frame");
        }
        {
            float now=0,most=0;int was=0,changes=0;var r=new Random(5);
            for(int i=0;i<1200;i++){float m=10+.3f*MathF.Sin(i/20f)+.02f*(float)r.NextDouble();now=GlareModel.Approach(now,GlareModel.Stops(55,At(-3),body,1,GlareModel.Nearness(m,10)),1/60f);int l=GlareModel.Level(now,was);if(l!=was)changes++;was=l;most=Math.Max(most,now);}
            Check(most<.05f,"stepping back and forth over the activation distance shows nothing",$"most {F(most)} stops, {changes} changes in 20 s");
        }
        // The game's own exposure sees the plant: less glow, wider eyes, a little more reduction. It must settle.
        foreach(float part in new[]{.1f,.3f,.6f})
        {
            float room=-3.5f,ev=-1,now=0;int turns=0;float was=0,step=0;
            for(int i=0;i<1200;i++)
            {
                float target=Math.Clamp((1-part)*room+part*(MathF.Log2(55*8)-3-now),-5,0);ev+=(target-ev)*(1-MathF.Pow(2,-(target>ev?5:.1f*10)/60));
                float n=GlareModel.Approach(now,GlareModel.Stops(55,At(ev),body,1,1),1/60f);if((n-now)*step<-1e-6f && i>30)turns++;if(n!=now)step=n-now;was=now;now=n;
            }
            Check(turns<=1 && Math.Abs(now-was)<1e-3f && Math.Abs(55*At(ev)*MathF.Pow(2,-now)-body)<.1f,$"together with the automatic exposure it settles, plant on {F(100*part)} % of the picture",$"EV {F(ev)}, {F(now)} stops");
        }
    }

    static readonly Shader pod=new("_Diffuse","_Glow","_GlowAmount","_Normal"),lit=new("_BaseColor","_BaseColorMap","_EmissiveColor","_EmissiveColorMap","_Smoothness");
    static Bounds Box(float x)=>new(){min=new Vector3(x-.5f,0,-.5f),max=new Vector3(x+.5f,1,.5f)};
    static GameObject Pod(float x,float glow)=>new(new MeshRenderer{bounds=Box(x),Parts=new[]{new Material(pod).With("_GlowAmount",glow)}});
    static void GlareBinding(string dir)
    {
        Console.WriteLine("--- 8. Adaptive Light Glare binding and restoration");
        HDCamera.current=new HDCamera();var world=PlantFinder.World;world.Clear();PlantFinder.Fail=false;
        var grading=HDCamera.current.grading;void Slide((float brightness,float gamma) s){float b=s.brightness-.95f;grading.gain.value=new Vector4(b,b,b,b);grading.gamma.value=new Vector4(1,1,1,s.gamma-1.25f);} // as the game does
        Slide(sliders[0]);float body=Body(sliders[0]);
        var p=new ExposurePanel(dir);double now=100;float? reading=At(0);
        const string N="Adaptive Light Glare";
        void Run(float x,float seconds,ExposurePanel q=null){for(int i=0;i<seconds*60;i++){now+=1/60.0;(q??p).Glare(HDCamera.current.camera,new Vector3(x,.5f,0),reading,1/60f,now);}}
        float Glow(GameObject g,string n="_GlowAmount",int part=0)=>g.Bodies[0].Seen(n,part).x;
        bool Clean()=>world.All(g=>g.Bodies.All(b=>!b.HasPropertyBlock()));
        var on=Row(p,N);var by=Row(p,"Glare Reduction");var from=Row(p,"Activation Distance");
        var page=p.Section.Parameters;int first=page.ToList().FindIndex(x=>x.Name==N);
        Check(page.Count==16 && first==12 && page[12].Heading && string.Join("|",page.Skip(13).Select(x=>x.Name))==N+"|Glare Reduction|Activation Distance","own subsection at the end of the Eye Adaptation page");
        Check(!on.Read().Supported,"rows hidden before the world is there");
        var orange=Pod(3,55);var green=Pod(6,15);world.Add(orange);world.Add(green);int asked=PlantFinder.Asked,writes=Renderer.Writes;
        Run(1,1);
        Check(on.Read().Supported && on.Read().Enabled && on.Read().Value==0 && !by.Read().Enabled && !from.Read().Enabled && by.Read().Value==70 && from.Read().Value==10 && by.Display(70)=="70%" && from.Display(10)=="10 m","OFF by default, 70 % and 10 m, sliders locked while OFF");
        Check(PlantFinder.Asked==asked && Renderer.Writes==writes && !p.GlareNear && Clean() && !p.Wanted,"OFF: no search, no block, no exposure reading");
        foreach(var (q,lo,hi,start) in new[]{(by,0,100,70),(from,3,20,10)})
        {
            on.Set(1);q.Set(-9);bool a=q.Read().Value==lo;q.Set(999);bool b=q.Read().Value==hi;q.ResetOne();Run(500,.05f);
            Check(a && b && q.Read().Value==start && q.Tooltip().Length<=48,q.Name+": range, single reset, tooltip",q.Tooltip().Length+" chars");
        }
        Check(on.Tooltip().Length<=52,"switch tooltip",on.Tooltip().Length+" chars");
        // One plant, amounts and distances. The camera stands at 1.5 m from the pod's surface.
        by.Set(0);asked=PlantFinder.Asked;writes=Renderer.Writes;Run(1,1);Check(Glow(orange)==55 && Clean() && PlantFinder.Asked==asked && Renderer.Writes==writes,"0 %: the original glow, nothing is touched");
        var kept=new List<float>();foreach(int v in new[]{25,50,75,100}){by.Set(v);Run(1,2);kept.Add(Glow(orange)/55);}
        float whole=MathF.Log2(55*At(0)/body);
        Check(kept.Zip(new[]{.25f,.5f,.75f,1}).All(q=>Math.Abs(-MathF.Log2(q.First)-q.Second*whole)<.03f),"25, 50, 75, 100 %: that share of the dazzling stops goes",string.Join(" ",kept.Select(k=>F(100*k)+" %"))+" of the glow stays");
        Check(orange.Bodies[0].Parts[0].GetFloat(Shader.PropertyToID("_GlowAmount"))==55,"the shared material keeps its value");
        Check(Math.Abs(Glow(green)-15*GlareModel.Kept(GlareModel.Level(GlareModel.Stops(15,At(0),body,1,GlareModel.Nearness(4.5f,10)),0)))<.05f && Glow(green)/15>Glow(orange)/55,"a second plant follows its own distance and its own glow",F(Glow(green))+" of 15");
        float near=Glow(orange);reading=At(-4);Run(1,2);float dark=Glow(orange);reading=null;Run(1,2);float lost=Glow(orange);reading=At(0);Run(1,2);
        // A level may hold one step later on the way down than on the way up, as after a walk.
        Check(Math.Abs(dark*At(-4)-near*At(0))<.05f && lost==dark && Math.Abs(MathF.Log2(Glow(orange)/near))<=1.01f/GlareModel.Steps,"with wider eyes more is taken away; a missing reading keeps the last one");
        writes=Renderer.Writes;Run(1,2);Check(Renderer.Writes==writes,"standing still: no block is written again");
        long bytes=GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<2000;i++)p.Glare(HDCamera.current.camera,new Vector3(1+i*.001f,.5f,0),reading,1/60f,now);bytes=GC.GetAllocatedBytesForCurrentThread()-bytes;
        Check(bytes<4096,"walking near plants allocates nothing per frame",bytes+" bytes in 2000 frames");
        foreach(int d in new[]{3,5,20}){from.Set(d);Run(1,2);float x=Glow(orange);Run(3.5f-d-1.01f,3);bool back=Glow(orange)==55;Run(1,2);Check(back && Math.Abs(MathF.Log2(Glow(orange)/x))<=1.01f/GlareModel.Steps && x<55,$"activation distance {d} m: the original beyond it, the same value after a return",F(x)+" of 55");}
        from.Set(10);
        // What a live session reads.
        green.name="Green";orange.name="Orange";orange.Bodies[0].name="Pod";by.Set(100);Run(1,2);string say=p.PlantText;
        Check(say==FormattableString.Invariant($"Orange | Pod glow 55 x {Glow(orange)/55:0.#####}") && Math.Abs(p.GlareReading.nearest-1.5f)<1e-3f && Math.Abs(p.GlareReading.stops-MathF.Log2(55/Glow(orange)))<.02f,"the recording names the nearest plant, its own glow and the part that is shown",say);
        var cost=new StepCost();bool none=cost.Take()==0;for(int i=0;i<3;i++){cost.Begin();System.Threading.Thread.Sleep(2);cost.End();}double us=cost.Take();
        Check(none && us>1500 && us<60000 && cost.Take()==0,"time per frame of a step, counted anew after each reading",F((float)us)+" us for 2 ms");
        // Leaving.
        Run(1,2);Run(-9,3);Check(Glow(orange)==55 && Glow(green)==15,"just behind the activation distance the glow is the original");
        Run(-60,3);Check(Clean() && !p.GlareNear && p.PlantText=="none" && p.GlareReading.nearest==-1 && p.GlareReading.stops==0,"further away the block is gone and the plant is forgotten");
        // Colours, plants with several materials, plants that do not glow.
        var shroom=new GameObject(new MeshRenderer{bounds=Box(3),Parts=new[]{new Material(lit).With("_EmissiveColor",512,307,51,683)}});
        var tube=new GameObject(new SkinnedMeshRenderer{bounds=Box(3),Parts=new[]{new Material(lit).With("_EmissiveColor",0,0,0,1),new Material(lit).With("_EmissiveColor",8,4,2,1)}},new LineRenderer{bounds=Box(3),Parts=new[]{new Material(lit).With("_EmissiveColor",9)}});
        var thorn=new GameObject(new MeshRenderer{bounds=Box(3),Parts=new[]{new Material(lit).With("_EmissiveColor",0,0,0,1),null}});
        var frost=new GameObject(new MeshRenderer{bounds=Box(3),Parts=new[]{new Material(lit).With("_EmissiveColor",1,1,1,1)}});
        world.AddRange(new[]{shroom,tube,thorn,frost});reading=At(-5);Run(1,2);
        var c=shroom.Bodies[0].Seen("_EmissiveColor");Check(c.x<5 && Math.Abs(c.x/c.y-512f/307)<1e-4f && Math.Abs(c.x/c.z-512f/51)<1e-3f && c.w==683,"a coloured glow keeps its colour",$"{F(c.x)} {F(c.y)} {F(c.z)}");
        var t0=tube.Bodies[0].Seen("_EmissiveColor",0);var t1=tube.Bodies[0].Seen("_EmissiveColor",1);
        Check(t0.x==0 && t0.w==1 && t1.x<8 && Math.Abs(t1.x-2*t1.y)<1e-5f && !tube.Bodies[1].HasPropertyBlock(),"of several materials only the glowing one changes; other renderers are left alone");
        Check(!thorn.Bodies[0].HasPropertyBlock() && !frost.Bodies[0].HasPropertyBlock(),"a plant that does not glow, or as weakly as those of the cold caverns, is not touched");
        // The game's Brightness and Gamma settings stand between the exposure and the picture.
        {
            bool holds=true,read=true;var said=new List<string>();
            foreach(var s in sliders)
            {
                // The last pair shows even the native mushroom below 8.
                Slide(s);var before=(grading.lift.value,grading.gamma.value,grading.gain.value);Run(1,2.5f);var g=Slid(s);
                float pod=Shown(Glow(orange)*At(-5),g),spot=Shown(Glow(shroom,"_EmissiveColor")*At(-5),g);said.Add(F(pod)+"/"+F(spot));
                if(Math.Abs(pod/.5f-1)>.02f || Math.Abs(spot/Math.Min(8,Shown(512*At(-5),g))-1)>.02f)holds=false;if(!before.Equals((grading.lift.value,grading.gamma.value,grading.gain.value)))read=false;
            }
            Check(holds,"100 % in the game's range of Brightness and Gamma: a pod is shown at half of white, a glowing spot at eight times white",string.Join(" ",said));
            Slide(sliders[0]);Run(1,2);float usual=Glow(orange);
            Check(read && p.GlareText.Contains(" gain=0.2 power=0.8"),"both are read for the recording and never written",p.GlareText);
            HDCamera.current.grading=null;Run(1,2);bool kept1=Glow(orange)==usual;HDCamera.current.grading=grading;Run(1,2);
            Check(kept1 && Glow(orange)==usual && on.Read().Supported,"a camera without these values for a moment: the last ones stay, no error");
        }
        // Restoration in every way out.
        bool Lit()=>orange.Bodies[0].HasPropertyBlock() && shroom.Bodies[0].HasPropertyBlock() && tube.Bodies[0].HasPropertyBlock();
        void Out(string name,Action leave,Action again){Run(1,2);bool was=Lit();leave();bool c=Clean();again();Check(was && c && Glow(orange)==55,name+": every plant has its own glow and no block");}
        reading=At(0);reading=At(-5);
        Out("feature OFF",()=>{on.Set(0);Run(1,1/60f);},()=>on.Set(1));
        Out("reduction to 0 %",()=>{by.Set(0);Run(1,1/60f);},()=>by.Set(100));
        Out("mod OFF",()=>p.Parked=true,()=>p.Parked=false);
        Check(on.Read().Value==1 && by.Read().Value==100,"the settings outlive mod OFF");
        Out("world unloaded or camera changed",()=>p.Release(),()=>{});
        p.Parked=true;Run(1,1);bool idle=Clean();p.Parked=false;Check(idle,"mod OFF: nothing is searched or changed");
        Out("Restore Defaults",()=>{p.Reset();Run(1,1/60f);},()=>{on.Set(1);by.Set(100);});
        Run(1,2);world.Remove(green);green.Destroy();orange.Destroy();Run(1,1);world.Remove(orange);p.Release();
        Check(Clean(),"plants that are removed while they are changed cause no error");
        // The game or another mod.
        int id=Shader.PropertyToID("_GlowAmount"),other=Shader.PropertyToID("_Diffuse");
        var own=Pod(3,55);var theirs=new MaterialPropertyBlock();theirs.SetFloat(id,7);own.Bodies[0].SetPropertyBlock(theirs);world.Add(own);Run(1,2);
        Check(Glow(own)==7,"a plant that already has a block is left alone");p.Release();Check(Glow(own)==7,"also when everything is restored");world.Remove(own);
        var taken=Pod(3,55);world.Add(taken);Run(1,2);bool changed=Glow(taken)<55;taken.Bodies[0].SetPropertyBlock(theirs);Run(4,2);Run(1,2);bool stays=Glow(taken)==7;p.Release();
        Check(changed && stays && Glow(taken)==7,"a block that something else sets later is neither changed nor removed");world.Remove(taken);
        var joined=Pod(3,55);world.Add(joined);Run(1,2);var both=new MaterialPropertyBlock();joined.Bodies[0].GetPropertyBlock(both);both.SetFloat(other,3);joined.Bodies[0].SetPropertyBlock(both);Run(2,1);bool lower=Glow(joined)<55 && Glow(joined,"_Diffuse")==3;p.Release();
        Check(lower && Glow(joined)==55 && Glow(joined,"_Diffuse")==3,"a value that something else adds to the block outlives the restoration");world.Remove(joined);
        // An error.
        Run(1,2);bool active=shroom.Bodies[0].HasPropertyBlock();PlantFinder.Fail=true;Run(1,1);PlantFinder.Fail=false;Run(1,1);
        Check(active && Clean() && !on.Read().Supported && p.GlareText=="stopped","an unexpected error restores every plant and ends the feature");
        bool rest=false;Row(p,"Eye Adaptation").Set(0);Frame(p);Row(p,"Eye Adaptation").Set(1);Frame(p,()=>rest=Stack.mode.value==ExposureMode.AutomaticHistogram);
        Check(rest,"Eye Adaptation goes on after it");Row(p,"Eye Adaptation").Set(0);p.Release();
        // Live Tuning changes it like every other row: nothing is stored, and each end brings back what was there before.
        {
            string place=dir+"-live";var q=new ExposurePanel(place);Run(1,.1f,q);var names=new Dictionary<string,Parameter>{["glare.enabled"]=Row(q,N),["glare.reduction"]=Row(q,"Glare Reduction"),["glare.distance"]=Row(q,"Activation Distance")};
            foreach(bool mine in new[]{false,true})
            {
                if(mine){Row(q,N).Set(1);Row(q,"Glare Reduction").Set(40);q.Save();Run(1,2,q);}
                float was=Glow(shroom,"_EmissiveColor");string disk=Directory.Exists(place)?string.Join("|",Directory.GetFiles(place).Select(File.ReadAllText)):"";
                double t=now;var live=new LiveSession(Path.Combine(place+"-files"),()=>names,f=>{},()=>"","t",()=>"0",x=>{});live.Arm(true);live.MenuClosed("user",t,"glare"+mine);
                names["glare.enabled"].Set(1);names["glare.reduction"].Set(100);names["glare.distance"].Set(20);q.Save();Run(1,2,q);bool dimmed=Glow(shroom,"_EmissiveColor")<was;
                if(mine)live.Stop("STOP file");else live.Arm(false);
                Run(1,2,q);q.Save();
                Check(dimmed && !live.Active && names["glare.enabled"].Read().Value==(mine?1:0) && names["glare.reduction"].Read().Value==(mine?40:70) && names["glare.distance"].Read().Value==10 && names["glare.distance"].Read().Applied=="Game" &&
                    Glow(shroom,"_EmissiveColor")==was && shroom.Bodies[0].HasPropertyBlock()==mine && (Directory.Exists(place)?string.Join("|",Directory.GetFiles(place).Select(File.ReadAllText)):"")==disk,
                    mine?"a live session returns the owner's own values, and the plant with them":"a live session without own values leaves nothing behind, neither on the plant nor in a file");
            }
            q.Release();
        }
        // Settings and independence.
        dir+="-own";p=new ExposurePanel(dir);Run(500,.1f);on=Row(p,N);on.Set(1);Row(p,"Glare Reduction").Set(45);Row(p,"Activation Distance").Set(6);p.Save();
        string file=File.ReadAllText(Path.Combine(dir,"glare-v1.cfg"));
        Check(file.Contains("Eye Adaptation/Adaptive Light Glare=1") && file.Contains("Glare Reduction=45") && file.Contains("Activation Distance=6") && Directory.GetFiles(dir).Length==1,"own settings file; the files of the other two are not written");
        p=new ExposurePanel(dir);Check(!p.Wanted,"stored: it does not wake the camera bindings of the other two");
        Run(1,2);Check(Row(p,N).Read().Value==1 && Row(p,"Glare Reduction").Read().Value==45 && Row(p,"Activation Distance").Read().Value==6 && shroom.Bodies[0].HasPropertyBlock(),"stored: it works from the start of the world, without the menu");
        var native=Stack.All();bool same=false;Frame(p,()=>same=native.SequenceEqual(Stack.All()));Check(same && native.SequenceEqual(Stack.All()),"no exposure value is written");
        var stored=new Dictionary<string,int>{["Eye Adaptation"]=1,["Natural Vision"]=1};
        Row(p,"Eye Adaptation").Set(1);Frame(p);Row(p,"Natural Vision").Set(1);Feed(-9,-7,p,300);float[] Vis()=>new[]{p.VisionReading.dark,p.VisionReading.scene};var a1=Vis();float g1=Glow(shroom,"_EmissiveColor");Feed(-9,-7,p,60);Run(1,1);
        Check(a1[0]>.9f && Math.Abs(Vis()[0]-a1[0])<.05f && Glow(shroom,"_EmissiveColor")==g1,"together with Eye Adaptation and Natural Vision each keeps its own work");
        p.Release();Check(Clean(),"end: nothing is left on any plant");world.Clear();
    }
}
