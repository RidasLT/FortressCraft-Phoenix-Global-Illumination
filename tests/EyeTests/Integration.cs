using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PhoenixGlobalIllumination;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

// 0.1.1 stored settings start without the menu, and "Mod Enabled" OFF.
static partial class EyeTests
{
    static void Integration011(string dir)
    {
        Console.WriteLine("--- 6. start without the menu, Mod Enabled");
        string[] names={"Eye Adaptation","Adaptation Strength","Maximum Dark Boost","Light to Dark Time","Dark to Light Time","Natural Vision","Dark Desaturation","Dark Color Shift","Light Recovery Glare"};
        HDCamera.current=new HDCamera();
        var p=new ExposurePanel(dir);
        Check(!p.Wanted,"nothing stored: nothing to start");
        // What a locked row shows before any camera was seen must be what the camera sampling reports.
        p.Parked=true;var shown=names.Select(n=>Row(p,n).Read().Value).ToArray();p.Parked=false;
        Frame(p);var sampled=names.Select(n=>Row(p,n).Read().Value).ToArray();
        Check(shown.SequenceEqual(sampled),"default values shown while OFF are the sampled ones",string.Join(" ",shown)+" / "+string.Join(" ",sampled));
        Row(p,"Eye Adaptation").Set(1);Row(p,"Adaptation Strength").Set(80);Frame(p);Row(p,"Natural Vision").Set(1);Row(p,"Dark Desaturation").Set(70);p.Release();
        string Files()=>string.Join("\n---\n",Directory.GetFiles(dir).OrderBy(f=>f).Select(f=>Path.GetFileName(f)+"\n"+File.ReadAllText(f)));
        string stored=Files();

        HDCamera.current=new HDCamera();var native=Stack.All();
        p=new ExposurePanel(dir);
        Check(p.Wanted,"a stored setting is known before a camera exists");
        bool on=false;Frame(p,()=>on=Stack.mode.value==ExposureMode.AutomaticHistogram);
        Check(on && Stack.All().SequenceEqual(native),"the first frame of the world has the stored exposure, without a menu");
        for(int n=0;n<3;n++){p.Release();HDCamera.current=new HDCamera();native=Stack.All();on=false;Frame(p,()=>on=Stack.mode.value==ExposureMode.AutomaticHistogram);if(!on || !Stack.All().SequenceEqual(native))break;}
        Check(on && Stack.All().SequenceEqual(native) && Files()==stored,"the same after a reload or a new camera, three times");

        object[] All()=>Stack.All().Concat(HDCamera.current.curves.All()).Concat(HDCamera.current.zones.All()).ToArray();
        var before=All();p.Parked=true;bool touched=false;
        for(int n=0;n<200;n++)Frame(p,()=>touched|=!All().SequenceEqual(before));
        Check(!touched && All().SequenceEqual(before),"OFF: 200 frames, no exposure or colour value is written");
        Check(Row(p,"Eye Adaptation").Read().Value==1 && Row(p,"Adaptation Strength").Read().Value==80 && Row(p,"Dark Desaturation").Read().Value==70 && names.All(n=>Row(p,n).Read().Supported && !Row(p,n).Read().Enabled),"OFF: rows show the owner's values and are locked");
        Row(p,"Adaptation Strength").Set(10);p.Save();
        Check(Row(p,"Adaptation Strength").Read().Value==80 && Files()==stored,"OFF: settings files unchanged");
        p.Parked=false;on=false;Frame(p,()=>on=Stack.mode.value==ExposureMode.AutomaticHistogram);
        Check(on && Row(p,"Adaptation Strength").Read().Value==80 && Row(p,"Adaptation Strength").Read().Enabled,"ON: active in the next frame with the same values");
        // OFF in the middle of a camera (between Begin and End) hands the native values back at once.
        native=new HDCamera().exposure.All().Take(0).ToArray();p.End();native=Stack.All();Time.frameCount++;p.Begin(cam);bool bound=!Stack.All().SequenceEqual(native);p.Parked=true;
        Check(bound && Stack.All().SequenceEqual(native),"OFF inside a camera restores the native values immediately");p.Parked=false;Frame(p);

        // Mod.SetMaster order: Live Tuning ends and restores first, then the rows are locked.
        var map=names.ToDictionary(n=>n,n=>Row(p,n));
        var live=new LiveSession(Path.Combine(dir,"live"),()=>map,f=>{},()=>"","t",()=>"0",x=>{});
        live.Arm(true);live.Begin(1,"master");bool active=live.Active;
        map["Adaptation Strength"].Set(15);map["Natural Vision"].Set(0);
        live.Arm(false);p.Parked=true;p.Save();
        Check(active && !live.Active && !live.Armed && !SaveHold.On && map["Adaptation Strength"].Read().Value==80 && map["Natural Vision"].Read().Value==1,"OFF during Live Tuning: session ended, owner's values restored");
        Check(Files()==stored,"and the files still hold them");
        live.MenuClosed("input ownership",2,"x");Check(!live.Active,"a menu that lost its input starts no session");
        live.Arm(true);live.Focus(false);live.Focus(true);Check(!live.Active && live.Armed,"leaving the window starts no session");
        live.MenuClosed("game/camera gate",3,"y");Check(!live.Active && !live.Armed,"leaving the world cancels the switch");
    }
}
