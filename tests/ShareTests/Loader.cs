using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using PhoenixGlobalIllumination;

// The native loader's view of the mod, the menu pages, the Live Tuning allowlist and the HDRP components in use.
static partial class ShareTests
{
    const string ModId="InferSSD.PhoenixGlobalIllumination";
#if !PUBLIC_EDITION
    static readonly string[] DiagnosticRows={"Live Tuning","Stay Still","GI View","Selected view","GI status","GPU frame time","Frame rate","GI pass, GPU","GI work, CPU","GI quality in use","GI lights","Trace / coverage","HDR color buffer","Total VRAM","GI memory","Exposure","Natural Vision"};
#endif
    static T Blank<T>()=>(T)RuntimeHelpers.GetUninitializedObject(typeof(T));
    static void Put(object o,string field,object value)=>o.GetType().GetField(field,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(o,value);
    static PhoenixUltraGI.NativeObserver RealGi(string dir)
    {
        var gi=Blank<PhoenixUltraGI.NativeObserver>();Put(gi,"settings",new PhoenixUltraGI.GiSettings());gi.Connect(dir);return gi;
    }
    // plugin: the built DLL, or null to check the test build only.
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Loader(string dir,string plugin)
    {
        System.Console.WriteLine("--- 7. native loader, menu and allowlist");
        string src=Path.Combine(Meta("Root"),"src");
#if PUBLIC_EDITION
        const string config="mod.public.config";
#else
        const string config="mod.config";
#endif
        using(var r=File.OpenText(Path.Combine(src,config)))
        {
            var c=(ModConfiguration)new XmlSerializer(typeof(ModConfiguration)).Deserialize(r); // the game's own class
            Check(c.Id==ModId && c.Name=="Phoenix Global Illumination" && c.Version==1 && c.IsLocalMod && !c.IsServerOnlyMod && c.Visability=="Private" && c.Description.Contains(Release.Version),"mod.config read by the game's own class",$"{c.Id} {c.Version} {c.Name}");
        }
        var section=new Lease(dir);
        var mod=Blank<PhoenixGlobalIlluminationMod>();var panel=new ExposurePanel(Path.Combine(dir,"m"));Put(mod,"exposurePanel",panel);
#if !PUBLIC_EDITION
        Put(mod,"development",new Parameter("Live Tuning",()=>new Reading(true,true,0,""),_=>{}));
        Put(mod,"stay",new Parameter("Stay Still",()=>new Reading(true,false,0,""),_=>{}));
#endif
        var pages=mod.MenuPages(section.Gi);
#if PUBLIC_EDITION
        Check(string.Join("|",pages.Select(p=>p.Title))=="Global Illumination|Eye Adaptation" && pages[0].Parameters.Count==8,"menu: exactly the two categories, and only the eight settings on the first",string.Join(", ",pages.Select(p=>p.Title)));
#else
        Check(string.Join("|",pages.Select(p=>p.Title))=="Global Illumination|Eye Adaptation|Diagnostics","menu: exactly the three categories",string.Join(", ",pages.Select(p=>p.Title)));
#endif
        Check(pages[0].Parameters.Take(8).Select(p=>p.Name).SequenceEqual(new[]{"GI Enabled","GI Intensity","Trace Distance","GI Quality","GI Resolution","GI Softness","GI Stability","GI Light Falloff"}) && pages[0].Parameters.Skip(8).All(p=>p.Diagnostic),"Global Illumination: eight settings, then information",pages[0].Parameters.Count+" rows");
        Check(pages[1].Parameters.Where(p=>!p.Diagnostic).Select(p=>p.Name).SequenceEqual(new[]{"Eye Adaptation","Adaptation Strength","Maximum Dark Boost","Light to Dark Time","Dark to Light Time","Natural Vision","Dark Desaturation","Dark Color Shift","Light Recovery Glare","Adaptive Light Glare","Glare Reduction","Activation Distance"}),"Eye Adaptation: five settings, the four of Natural Vision and the three of Adaptive Light Glare");
        Check(string.Join("|",pages[1].Parameters.Where(p=>p.Heading).Select(p=>p.Name)).EndsWith("Adaptive Light Glare"),"Adaptive Light Glare is a subsection of its own",string.Join(", ",pages[1].Parameters.Where(p=>p.Heading).Select(p=>p.Name)));
#if !PUBLIC_EDITION
        Check(pages[2].Parameters.Select(p=>p.Name).SequenceEqual(DiagnosticRows) && pages[2].Parameters.Count(p=>!p.Diagnostic)==3,"Diagnostics: Live Tuning, Stay Still, GI View and read-only values",string.Join(", ",DiagnosticRows));
        Check(mod.MenuPages(null).Length==2,"without the GI module the other two categories stay");
#endif
        Check(pages[0].Parameters.Concat(pages[1].Parameters).Where(p=>!p.Diagnostic).All(p=>p.ResetOne!=null && p.Native!=null && p.NativeLabel!=null && p.Tooltip!=null),"every setting has its own reset, default marker and explanation");
#if !PUBLIC_EDITION
        // Live Tuning may change exactly these keys, and each names a row that exists.
        string live=File.ReadAllText(Path.Combine(src,"diagnostics","LiveHost.cs"));
        var keys=Regex.Matches(live,"Add\\(\"([a-z.]+)\",[^\"]+\"([^\"]+)\"\\)").Select(m=>(m.Groups[1].Value,m.Groups[2].Value)).ToArray();
        var rows=pages.SelectMany(p=>p.Parameters).Where(p=>!p.Diagnostic).Select(p=>p.Name).ToHashSet();
        Check(keys.Length==21 && keys.All(k=>rows.Contains(k.Item2)) && keys.Select(k=>k.Item1).Distinct().Count()==21 && !keys.Any(k=>k.Item2=="Live Tuning"),"Live Tuning allowlist: 21 rows of this menu",string.Join(" ",keys.Select(k=>k.Item1)));
        Card(File.ReadAllText(Path.Combine(src,"Mod.cs")),live,File.ReadAllText(Path.Combine(src,"menu","LiveCard.cs")));
#endif
        section.Dispose();
        Check(Directory.GetFiles(src,"*.cs",SearchOption.AllDirectories).Where(f=>!f.Contains("PhoenixUltraGI")).All(f=>!Regex.IsMatch(File.ReadAllText(f),"Astra|Cave0|InferSSD\\.PhoenixReflections|Phoenix-Ultra-GI|PhoenixReflection")),"no source names the old project");
        if(plugin==null)return;
        var a=AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(plugin));
        var entry=a.GetTypes().Where(t=>t.IsSubclassOf(typeof(FortressCraftMod))).ToArray();
        Check(entry.Length==1 && !entry[0].IsAbstract && entry[0].GetMethod("Register").DeclaringType==entry[0] && a.GetName().Name==ModId && a.GetName().Version.ToString(3)==Release.Version,"built plugin: one FortressCraftMod with Register()",$"{entry[0]} {a.GetName().Version}");
        var allowed=new[]{"Assembly-CSharp","netstandard","UnityEngine.CoreModule","UnityEngine.UIElementsModule","UnityEngine.TextRenderingModule","UnityEngine.IMGUIModule","UnityEngine.AssetBundleModule",
#if !PUBLIC_EDITION
            "UnityEngine.ScreenCaptureModule",
#endif
            "Unity.RenderPipelines.Core.Runtime","Unity.RenderPipelines.HighDefinition.Runtime","Unity.RenderPipelines.HighDefinition.Config.Runtime"};
        var refs=a.GetReferencedAssemblies().Select(n=>n.Name).ToArray();Check(refs.All(allowed.Contains),"it references only the game's own assemblies",string.Join(", ",refs));
        // The three it writes, the fog and sky that the GI log reads and, since 0.1.5, the game's Brightness and Gamma (LiftGammaGain)
        // that Adaptive Light Glare reads. SkySettings is the base class of GradientSky.
#if PUBLIC_EDITION
        var used=new[]{"ColorCurves","Exposure","LiftGammaGain","ShadowsMidtonesHighlights"}; // without the fog and sky lines of the log
#else
        var used=new[]{"ColorCurves","Exposure","Fog","GradientSky","LiftGammaGain","ShadowsMidtonesHighlights","SkySettings"};
#endif
        using var pe=new System.Reflection.PortableExecutable.PEReader(File.OpenRead(plugin));var md=System.Reflection.Metadata.PEReaderExtensions.GetMetadataReader(pe);
        var named=md.TypeReferences.Select(h=>md.GetString(md.GetTypeReference(h).Name)).ToHashSet();
        var volumes=typeof(UnityEngine.Rendering.HighDefinition.Exposure).Assembly.GetTypes().Where(t=>t.IsSubclassOf(typeof(UnityEngine.Rendering.VolumeComponent))).Select(t=>t.Name).Distinct().Where(named.Contains).OrderBy(x=>x,StringComparer.Ordinal).ToArray();
        Check(volumes.SequenceEqual(used),"of all HDRP volume components it uses only these",string.Join(", ",volumes));
        Check(Directory.GetFiles(Path.Combine(src,"gi"),"*.cs").All(f=>!Regex.IsMatch(File.ReadAllText(f),@"\.(value|overrideState)\s*=[^=]")),"the GI engine writes no HDRP volume value");
        Check(new[]{"Glare.cs","GlareModel.cs","PlantGlare.cs","PlantFinder.cs"}.All(f=>!Regex.IsMatch(File.ReadAllText(Path.Combine(src,"exposure",f)),@"\.(value(\.\w)?|overrideState)\s*[-+*/]?=[^=]|\.Override\(|\bLight\b(?! Glare)|LightData")),"Adaptive Light Glare writes no HDRP volume value and names no light");
#if PUBLIC_EDITION
        Public(a,md);
#endif
    }
#if !PUBLIC_EDITION
    // 0.1.4 the engine side of the card cannot run offline. These are the rules that its source must keep.
    static void Card(string mod,string host,string card)
    {
        // 0.1.5 bottom centre. All numbers are pixels, heights count from the lower edge. The bar: 888 units wide, its top 177
        // units up; on a narrow screen a square slot stands on it. Seen in pictures at 3840x2160, other sizes by the game's own rule.
        foreach(var (w,h) in new[]{(1920,1080),(2560,1440),(3840,2160),(7680,4320),(3440,1440),(5120,1440),(3840,1600),(5120,2160),(1920,1200),(2560,1600),(3840,2400),(1600,900),(1366,768),(1280,720),(1024,768),(1600,1200),(1920,1440)})
        {
            float z=Layout.CardZoom(w,h),left=Layout.CardLeft(w,z)*z,right=left+Layout.Card*z,low=Layout.CardBottom(w,h),top=low+Layout.CardMost*z;
            float bar=Math.Min((h>=1440?2:1)*Math.Min(1,h/1080f),w/932f),barTop=177*bar;bool narrow=w<1238*bar;if(narrow)barTop+=155*bar;
            Check(Math.Abs((left+right)/2-w/2f)<.01f && left>=8-.01f && low>barTop+4 && low<barTop+h*.03f,$"card at {w}x{h}: centred, directly above the hotbar",$"{left:0}..{right:0} of {w}, from {low:0} up, bar to {barTop:0}");
            Check(z>=.8f-1e-4f && (top<=h/2f+1 || z<=.8f+1e-4f && Layout.CardText*z<15),"its longest message stays below the middle of the screen, or has the smallest readable size",$"to {top:0} of {h}, text {Layout.CardText*z:0.0} px");
            // The game's description of the selected item, bottom left, and Quest Assistant, bottom right: seen beside the bar at 16:9.
            if(!narrow && w*9>=h*16)Check(left>w*.2832f && right<w*.767f,"clear of the item description and of Quest Assistant",$"{left/w:0.000}..{right/w:0.000}");
            // The menu opens at the right edge, in the middle of the height. Below 900 lines there is no room for both side by side.
            float menu=Layout.Zoom(w,h);if(w*9>=h*16 && h>=900)Check(right<w-(Layout.Width+24)*menu,"clear of the menu where that opens",$"menu from {w-(Layout.Width+24)*menu:0}");
        }
        Check(Layout.CardText*Layout.CardZoom(3840,2160)>=30 && Layout.CardOption*Layout.CardZoom(3840,2160)>=26 && Layout.Small*Layout.CardZoom(3840,2160)>=22,"text at 3840x2160: 31, 28 and 23 pixels",$"{Layout.CardText*Layout.CardZoom(3840,2160):0.0} {Layout.CardOption*Layout.CardZoom(3840,2160):0.0} {Layout.Small*Layout.CardZoom(3840,2160):0.0}");
        // Three lines of text (24 units each), two rows of answers, header, kind, hint, strip. Fixed at the lower edge, so it grows upwards.
        Check(2*Layout.CardPadY+26+26+2+3*24+10+2*(Layout.CardAnswer+Layout.CardGap)+26+Layout.CardGap+Layout.CardStrip<=Layout.CardMost && card.Contains("stack.style.bottom = Layout.CardBottom(width, height) / zoom;") && !Regex.IsMatch(card,"stack\\.style\\.top"),"the height that this counts with, fixed at the lower edge");
        Check(card.IndexOf("window = Surface.Box(stack")<card.IndexOf("strip = Surface.Strip(stack") && Regex.Matches(card,"Surface\\.Show\\(stack, ").Count==3 && Regex.Matches(card,"PickingMode\\.Ignore").Count==2,"message above, strip below, hidden together, and neither takes the mouse");
        // What the keys are called, and that only a working key is named.
        Check(LiveCard.Key("1","Pasiruošęs")=="NUM 1 — Pasiruošęs" && LiveCard.Key("2","Dar ne")=="NUM 2 — Dar ne" && LiveCard.Key("0",LiveCard.Lithuanian.Unlock)=="NUM 0 — Atrakinti kamerą" && LiveCard.Key("0",LiveCard.English.Unlock)=="NUM 0 — Unlock camera","keys: NUM 1 — answer, NUM 0 — unlock");
        Check(card.Contains("options[i].text = keys ? Key((i + 1).ToString(), n.Options[i]) : n.Options[i];") && card.Contains("Surface.Show(release, isLocked);") && card.Contains("Surface.Show(hint, !answered && stays && (mouse || close));") && Regex.Matches(card,"Key\\(").Count==4,"a key is shown only while it works");
        Check(host.Contains("answerKeys=!(Bound(\"numpad1\") || Bound(\"numpad2\") || Bound(\"numpad3\"));") && host.Contains("closeKey=!Bound(\"numpadPeriod\");") && host.Contains("if(answerKeys)for(") && host.Contains("if(closeKey && ") && host.Contains("!KeysFree())return;"),"a key that the owner has given to the game neither answers nor closes, and none does while the game needs the keyboard");
        Check(host.Contains("Away(veiled || !KeysFree());") && host.Contains("if(!live.Active){if(card!=null){card.Dispose();card=null;}cardVersion=-1;return;}"),"inventory, pause screen, console or picture: card and strip are out of the way; without a session they do not exist");
        Check(Regex.Matches(host,"BeginTextInput|Cursor\\.|lockState|ShowCursor").Count==0 && Regex.Matches(card,"BeginTextInput|Cursor|PhoenixInput").Count==0,"the card and its keys take neither the cursor nor the keyboard: there is nothing to give back");
        Check(Regex.Matches(card,"enableRichText = false; v.parseEscapeSequences = false").Count==1 && Regex.Matches(card,"Plain\\(").Count==5,"sender, text, options and answer are shown as plain text");
        Check(!Regex.IsMatch(host,"GamePaused\\s*=[^=]|timeScale|ShowHud|HideHud") && Regex.Matches(host,"UIManager\\.AddUIRules").Count==1,"the lock neither pauses the game nor touches the HUD, and it is one rule");
        int keys=mod.IndexOf("LiveKeys(now)"),open=mod.IndexOf("live.MenuOpened(now)"),stop=mod.IndexOf("if (stop && !open) live.Stop"),tick=mod.IndexOf("live.Tick(now)"),draw=mod.IndexOf("Card(now)");
        Check(keys>0 && keys<open && open<stop && stop<tick && tick<draw && Regex.Matches(mod,"if \\(stop\\) live.Stop\\(\"menu key\"\\)").Count==2,"order in a frame: owner's keys, menu or STOP, agent's command, card");
    }
#endif
    sealed class Lease:IDisposable
    {
        internal readonly PhoenixUltraGI.NativeObserver Gi;readonly IDisposable old;
        internal Lease(string dir)
        {
            var f=typeof(PhoenixUltraGI.NativeObserver).GetField("lease",BindingFlags.Instance|BindingFlags.NonPublic);
            if(PhoenixGlobalIllumination.Integration.Additional is PhoenixUltraGI.NativeObserver before)(f.GetValue(before) as IDisposable)?.Dispose();
            Gi=RealGi(Path.Combine(dir,"lease"));old=(IDisposable)f.GetValue(Gi);
        }
        public void Dispose()=>old.Dispose();
    }
#if !PUBLIC_EDITION
    static void DiagnosticTexts(Action<int,int,bool,int,string> add)
    {
        foreach(string n in DiagnosticRows)add(Layout.Name,Layout.Main,true,1,n);
        foreach(string v in new[]{"GI requires local single-player","GI preferences could not be saved","GI: GPU ON / CHECK COUNTERS","GI: GPU ON / ZERO RADIANCE","GI OFF (mod is OFF)","GI: BLOCKED / atlas","Diagnostic view Incident active (Diagnostics)","GPU timing unavailable","Recent GPU 100.00 ms","256 MiB of 256 MiB budget","-10.0 EV  (x1000.0)","-10.0 EV / dark 100% / glare 100%","144.0 FPS, 16.7 ms","N/A; frame with GI 16.7, without 14.2 ms","N/A (frame with and without GI: not measured)","12.5 ms: blocks 5.5, lights 5.5, commands 1.5","128 rays, 100% = 3840x2160","64 of 64 used, 1533 found, 999 over the limit","32 m; full to 40 m, ends at 52 m","N/A in the released game",PhoenixUltraGI.NativeObserver.Hdr(UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat),PhoenixUltraGI.NativeObserver.Hdr(UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm)})add(Layout.Info,Layout.Small,false,1,v);
        foreach(string v in new[]{"Starts when the menu closes","Goes on when the menu closes","Session ended","Mod is OFF","Locks when the menu closes","Only with Live Tuning",LiveSession.LockedText,LiveSession.FreeText})add(Layout.SwitchApplied,Layout.Small,false,1,v);
        foreach(var (n,t) in new[]{("Live Tuning",PhoenixGlobalIlluminationMod.LiveTip),("Stay Still",PhoenixGlobalIlluminationMod.StayTip)})add(Layout.Body,Layout.Small,false,2,n+"    /    Default: OFF    /    "+t+"    /    Reset one");
        // 0.1.4 the Live Message card, with the longest text and options that the session accepts.
        string wide=string.Concat(Enumerable.Repeat("Pavaikščiok iš bazės į urvą ir atgal. ",5)).Substring(0,LiveNotes.MaxText);
        add(Layout.CardTitle,Layout.Title,true,1,LiveCard.Title);add(Layout.CardSender,Layout.Chip,true,1,"CLAUDE");add(Layout.CardSender,Layout.Chip,true,1,"ABCDEFGHKLMNOPRS");
        foreach(string v in LiveCard.Kinds.Append(LiveCard.Needed))add(Layout.CardBody,Layout.Small,true,1,v);
        add(Layout.CardBody,Layout.CardText,false,3,wide);
        add(Layout.CardBody-2*Layout.CardChip,Layout.CardOption,true,1,LiveCard.Key("3",new string('w',LiveNotes.MaxOption)));
        // Two answers of the greatest length side by side, three usual ones in one row.
        add((Layout.CardBody-2*Layout.CardGap)/2-2*Layout.CardChip,Layout.CardOption,true,1,LiveCard.Key("3","Pakeisiu vietą dabar"));
        add(Layout.CardBody-2*Layout.CardGap-3*2*Layout.CardChip-Layout.CardGap,Layout.CardOption,true,1,LiveCard.Key("1","Taip")+LiveCard.Key("2","Dar ne")+LiveCard.Key("3","Praleisti"));
        foreach(var words in new[]{LiveCard.English,LiveCard.Lithuanian})
        {
            foreach(string v in new[]{words.Mouse,LiveCard.Key(".",words.Close),LiveCard.Key(".",words.Skip)})add(Layout.CardBody,Layout.Small,false,1,v);
            foreach(string v in new[]{words.Arrived,words.Sent})add(Layout.CardBody,Layout.CardOption,true,1,v+new string('w',LiveNotes.MaxOption));
            // The strip with everything on it is not wider than the card.
            foreach(string v in LiveSession.Phases)add(Layout.Card-5*Layout.CardChip-Layout.CardDot-Layout.CardGap,Layout.Small,true,1,v+LiveSession.LockedText+LiveCard.Key("0",words.Unlock));
        }
        foreach(string v in new[]{"GI: BLOCKED / Expected TB_diffuse sRGB terrain atlas is missing (found 1024x2048 RGBA_DXT1_...",Surface.ModOff+"Recent GPU 100.00 ms","Arrow resets one slider     /     Recent GPU 100.00 ms","Development tools. GI View is never stored.",Surface.WalkStatus})add(Layout.Body,Layout.Small,false,2,v);
    }
#endif
}
