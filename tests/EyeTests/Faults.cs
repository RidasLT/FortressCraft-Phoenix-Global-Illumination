using System;
using System.IO;
using System.Linq;
using PhoenixGlobalIllumination;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

// Settings files, camera faults and other mods that write to the same HDRP volume stack.
static partial class EyeTests
{
    static void Faults(string dir)
    {
        Console.WriteLine("--- 2b. settings files, camera faults, other mods");
        HDCamera.current=new HDCamera();SceneMeter.Missing=false;Directory.CreateDirectory(dir);
        object[] All()=>Stack.All().Concat(HDCamera.current.curves.All()).Concat(HDCamera.current.zones.All()).ToArray();
        var native=All();bool Clean()=>native.SequenceEqual(All());
        string eye=Path.Combine(dir,"eye-v1.cfg"),vision=Path.Combine(dir,"vision-v1.cfg");
        foreach(var (what,text) in new[]{("a value out of range","Eye Adaptation/Eye Adaptation=1\nEye Adaptation/Adaptation Strength=101"),("an unknown setting","Eye Adaptation/Eye Adaptation=1\nLighting/Exposure comp.=40"),
            ("a repeated setting","Eye Adaptation/Eye Adaptation=1\nEye Adaptation/Eye Adaptation=1"),("text that is no number","Eye Adaptation/Eye Adaptation=on"),("a huge file",new string('x',20000))})
        {
            File.WriteAllText(eye,text);File.WriteAllText(vision,"Eye Adaptation/Dark Desaturation=70");
            var x=new ExposurePanel(dir);Frame(x);
            Check(Row(x,"Eye Adaptation").Read().Value==0 && Row(x,"Adaptation Strength").Read().Value==50 && Row(x,"Dark Desaturation").Read().Value==70 && x.Section.Status=="Settings file error" && File.ReadAllText(eye)==text,"eye-v1.cfg with "+what+": defaults, the other file still counts, the file is kept");
        }
        File.Delete(eye);File.Delete(vision);
        var p=new ExposurePanel(dir);Frame(p);Row(p,"Eye Adaptation").Set(1);Frame(p);
        p.Begin(cam);bool changed=!Clean();p.Check();Check(changed && Clean() && !Row(p,"Eye Adaptation").Read().Supported,"a camera without an end event: everything restored, module suspended");
        Time.frameCount++;p.Begin(cam);Check(Clean(),"and it writes nothing afterwards");
        p=new ExposurePanel(dir);Frame(p);Row(p,"Eye Adaptation").Set(1);p.Begin(cam);p.Begin(cam);Check(Clean(),"overlapping cameras: everything restored");p.End();
        p=new ExposurePanel(dir);Frame(p);Row(p,"Eye Adaptation").Set(1);p.Begin(cam);p.Release();Check(Clean(),"release in the middle of a camera restores");
        // Another mod with the same functions, for example the older combined build: only the first one writes.
        foreach(bool same in new[]{true,false})
        {
            HDCamera.current=new HDCamera();native=All();
            var b=new ExposurePanel(Path.Combine(dir,"b"+same));var a=new ExposurePanel(Path.Combine(dir,"a"+same)); // the stub feeds measurements to the last one
            foreach(var x in new[]{a,b}){Frame(x);Row(x,"Eye Adaptation").Set(1);Frame(x);Row(x,"Natural Vision").Set(1);}
            Feed(-9,-7,a,600);bool one=true,wrote=false;
            for(int i=0;i<120;i++)
            {
                Time.frameCount++;Time.Now+=Time.deltaTime;a.Begin(cam);var first=All();wrote=!native.SequenceEqual(first);b.Begin(cam);one&=first.SequenceEqual(All()) && !Row(b,"Eye Adaptation").Read().Supported;
                if(same){a.End();b.End();}else{b.End();a.End();}
                one&=Clean();SceneMeter.Sink(-9);ExposureHistory.Sink(Time.frameCount,-7);
            }
            Check(wrote && one,"two mods with Eye Adaptation and Natural Vision: the second stays out, native values return, end order "+(same?"a b":"b a"));
        }
        // The separate Control Center owns compensation, saturation and contrast. Any nesting order must leave no trace.
        foreach(bool before in new[]{true,false})foreach(bool endFirst in new[]{true,false})
        {
            HDCamera.current=new HDCamera();native=All();var c=HDCamera.current.colors;
            p=new ExposurePanel(Path.Combine(dir,"n"+before+endFirst));Frame(p);Row(p,"Eye Adaptation").Set(1);Frame(p);Row(p,"Natural Vision").Set(1);Feed(-9,-7,p,600);bool ok=true;
            void On(){Stack.compensation.value=4;c.saturation.value=30;c.contrast.value=-20;}
            void Off(){ok&=Stack.compensation.value==4 && c.saturation.value==30 && c.contrast.value==-20;Stack.compensation.value=0;c.saturation.value=c.contrast.value=0;}
            for(int i=0;i<60;i++)
            {
                Time.frameCount++;Time.Now+=Time.deltaTime;if(before)On();p.Begin(cam);if(!before)On();ok&=Stack.mode.value==ExposureMode.AutomaticHistogram;
                if(endFirst){p.End();Off();}else{Off();p.End();}
                ok&=Clean();SceneMeter.Sink(-9);ExposureHistory.Sink(Time.frameCount,-7);
            }
            Check(ok && Row(p,"Eye Adaptation").Read().Supported && Row(p,"Natural Vision").Read().Supported,$"compensation and colours of another mod, set {(before?"before":"after")} and removed {(endFirst?"after":"before")} this one: both work, native values return");
        }
        HDCamera.current=new HDCamera();
    }
}
