#if PUBLIC_EDITION
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.Loader;
using System.Text.RegularExpressions;
using PhoenixGlobalIllumination;

// The Public (Steam Workshop) edition, checked in the built DLL itself: what must not be in it, what it may touch, and that its
// graphics code is the code of the approved 0.1.5. The approved DLL is read from the stable package.
static partial class ShareTests
{
    const string Baseline="releases/stable/v0.1.5/Phoenix-Global-Illumination-0.1.5.zip", BaselineSha="7FA37B15F0B6102DDC32CFF251CDBF14DC2016DB10071A5223DBC668C92CA54A";
    static void DiagnosticTexts(Action<int,int,bool,int,string> add)
    {
        add(Layout.Tab,Layout.Small,false,1,Surface.VersionText);
        foreach(string v in new[]{"GI: BLOCKED / Expected TB_diffuse sRGB terrain atlas is missing (found 1024x2048 RGBA_DXT1_...",Surface.ModOff+"Recent GPU 100.00 ms","Arrow resets one slider     /     Recent GPU 100.00 ms",Surface.WalkStatus,"GI requires local single-player","GI: GPU ON / CHECK COUNTERS"})add(Layout.Body,Layout.Small,false,2,v);
    }
    // One instruction with its operand as text. Compiler-made numbers and the length of a branch say nothing about the code.
    static readonly Dictionary<short,OpCode> Codes=typeof(OpCodes).GetFields().Select(f=>(OpCode)f.GetValue(null)).ToDictionary(o=>o.Value);
    static string Plain(string name)=>name.Contains('<')?Regex.Replace(name,@"\d+","#"):name;
    static string Of(MemberInfo m)=>m switch
    {
        null=>"",Type t=>Plain(t.ToString()),
        MethodBase b=>Plain(b.DeclaringType+"::"+b.Name+(b is MethodInfo {IsGenericMethod:true} g?"<"+string.Join(",",g.GetGenericArguments().Select(Of))+">":"")+"("+string.Join(",",b.GetParameters().Select(p=>p.ParameterType))+")"),
        _=>Plain(m.DeclaringType+"::"+m.Name)
    };
    static List<string> Code(MethodBase m)
    {
        var list=new List<string>();var il=m.GetMethodBody()?.GetILAsByteArray();if(il==null)return list;
        var ta=m.DeclaringType.IsGenericType?m.DeclaringType.GetGenericArguments():null;var ma=m.IsGenericMethod?m.GetGenericArguments():null;
        for(int i=0;i<il.Length;)
        {
            short v=il[i++];if(v==0xFE)v=(short)(0xFE00|il[i++]);var op=Codes[v];string name=op.Name,arg="";int at=i;
            switch(op.OperandType)
            {
                case OperandType.InlineNone:break;
                case OperandType.ShortInlineBrTarget:i+=1;break;
                case OperandType.InlineBrTarget:i+=4;break;
                case OperandType.ShortInlineI:arg=((sbyte)il[i]).ToString();i+=1;break;
                case OperandType.ShortInlineVar:i+=1;break;
                case OperandType.InlineVar:i+=2;break;
                case OperandType.InlineI:arg=BitConverter.ToInt32(il,i).ToString();i+=4;break;
                case OperandType.InlineI8:case OperandType.InlineR:arg=BitConverter.ToInt64(il,i).ToString("X");i+=8;break;
                case OperandType.ShortInlineR:arg=BitConverter.ToInt32(il,i).ToString("X");i+=4;break;
                case OperandType.InlineSwitch:int n=BitConverter.ToInt32(il,i);arg=n.ToString();i+=4+4*n;break;
                case OperandType.InlineString:arg="\""+m.Module.ResolveString(BitConverter.ToInt32(il,i))+"\"";i+=4;break;
                case OperandType.InlineSig:arg="sig";i+=4;break;
                default:arg=Of(m.Module.ResolveMember(BitConverter.ToInt32(il,i),ta,ma));i+=4;break;
            }
            if(op.OperandType==OperandType.InlineNone && Regex.IsMatch(name,@"^ldc\.i4\.")){arg=name.EndsWith("m1")?"-1":name.Substring(7);name="ldc.i4";}
            name=Regex.Replace(name,@"^(ld|st)loc(a)?(\..*)?$","$1loc$2");
            if(name!="nop")list.Add((Regex.Replace(name,@"\.s$","")+" "+arg).TrimEnd());
        }
        return list;
    }
    static Dictionary<string,List<List<string>>> Methods(Assembly a)=>a.GetTypes().Where(t=>!t.FullName.StartsWith("Microsoft.CodeAnalysis") && !t.FullName.StartsWith("System."))
        .SelectMany(t=>t.GetMembers(BindingFlags.DeclaredOnly|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance).OfType<MethodBase>())
        .GroupBy(Of).ToDictionary(g=>g.Key,g=>g.Select(Code).ToList());
    static bool Within(List<string> small,List<string> big){int i=0;foreach(var s in big)if(i<small.Count && small[i]==s)i++;return i==small.Count;}

    static void Public(Assembly a,MetadataReader md)
    {
        System.Console.WriteLine("--- 8. the Public edition: the DLL itself");
        var texts=new List<string>();
        for(var h=MetadataTokens.UserStringHandle(1);!h.IsNil;h=md.GetNextHandle(h)){string s=md.GetUserString(h);if(s!="")texts.Add(s);}
        var names=md.TypeDefinitions.Select(h=>md.GetString(md.GetTypeDefinition(h).Name)).Concat(md.MethodDefinitions.Select(h=>md.GetString(md.GetMethodDefinition(h).Name)))
            .Concat(md.FieldDefinitions.Select(h=>md.GetString(md.GetFieldDefinition(h).Name))).Concat(md.TypeReferences.Select(h=>md.GetString(md.GetTypeReference(h).Name)))
            .Concat(md.MemberReferences.Select(h=>md.GetString(md.GetMemberReference(h).Name))).Distinct().ToList();
        string Found(IEnumerable<string> where,string what)=>string.Join(" | ",where.Where(s=>Regex.IsMatch(s,what,RegexOptions.IgnoreCase)).Take(5));
        // A name for each part that this edition must not have. "Alive" and "Delivered" are not Live Tuning.
        const string Agent="(?<!A)(?<!a)Live(?!r)|Agent|StayStill|LockedText|SaveHold|StepCost|Screenshot|ScreenCapture|Veil|Readouts|DiagnosticRows|Inspect|RobotState|OnCompare|DumpMaterial|Gift|Referral|Claude|Codex|OpenAI|Anthropic|InferenceService";
        Check(Found(names,Agent)=="","no type, method, field or outside name of Live Tuning, its card, pictures, measurements or the Gift",Found(names,Agent));
        const string Words=@"\blive\b|tuning|stay still|command\.txt|\bstop\b.*\bagent|answer|screenshot|\.png|\.jpg|claude|codex|anthropic|openai|referral|guest pass|gift|benchmark|https?:|www\.|[A-Z]:\\|/Users/|\\Users|AI-Projects|appdata|desktop|telemetry|token=|api.?key|password";
        Check(Found(texts,Words)=="",$"none of its {texts.Count} texts names an agent, a command file, a picture, an address, a local folder or a secret",Found(texts,Words));
        // Files: only the player's settings and its own shader bundle.
        var files=texts.Where(t=>Regex.IsMatch(t,@"\.(cfg|txt|json|xml|csv|log|bundle|tmp|dll|exe|bat|ps1|cs)$",RegexOptions.IgnoreCase)).Select(t=>t.Trim()).Distinct().OrderBy(t=>t,StringComparer.Ordinal).ToArray();
        Check(files.SequenceEqual(new[]{".tmp","eye-v1.cfg","gi-v1.cfg","glare-v1.cfg","mod-v1.cfg","phoenix_ultra_gi_shaders.bundle","share-undo.cfg","vision-v1.cfg"}),"files that it can name: six settings files and its shader bundle",string.Join(" ",files));
        string Whole(TypeReference r)=>md.GetString(r.Namespace)+"."+md.GetString(r.Name);
        var types=md.TypeReferences.Select(h=>Whole(md.GetTypeReference(h))).Distinct().ToArray();
        const string Outside=@"^System\.(Net|Threading|Web|Xml|Runtime\.(InteropServices|Loader|Remoting)|Diagnostics\.Process|Security\.(Principal|AccessControl))\b|^Microsoft\.|^UnityEngine\.(Networking|Windows|Cloud|Analytics)|FileSystemWatcher|^System\.(Timers|AppDomain|Activator)|Steam|DirectoryInfo";
        string Calls(Type t)=>string.Join(" ",md.MemberReferences.Select(h=>md.GetMemberReference(h)).Where(m=>m.Parent.Kind==HandleKind.TypeReference && Whole(md.GetTypeReference((TypeReferenceHandle)m.Parent))==t.FullName).Select(m=>md.GetString(m.Name)).Distinct().OrderBy(n=>n,StringComparer.Ordinal));
        // The type that Directory.CreateDirectory returns, and the cast of the mod's own block array. Neither is used for anything else.
        types=types.Except(new[]{"System.IO.DirectoryInfo","System.Runtime.InteropServices.MemoryMarshal"}).ToArray();
        Check(Calls(typeof(DirectoryInfo))=="" && Calls(typeof(System.Runtime.InteropServices.MemoryMarshal))=="Cast" && Found(types,Outside)=="","it uses no network, thread, timer, process, native library, registry, Steam or file watcher",Found(types,Outside));
        Check(md.MethodDefinitions.All(h=>(md.GetMethodDefinition(h).Attributes&MethodAttributes.PinvokeImpl)==0),"no native import");
        Check(Calls(typeof(Directory))=="CreateDirectory" && Calls(typeof(Environment))=="GetEnvironmentVariable SetEnvironmentVariable get_CurrentManagedThreadId" && Calls(typeof(File))=="Delete Exists Move OpenRead ReadAllLines ReadAllText Replace WriteAllText","it lists no folder and asks nothing about the computer or the account","Directory: "+Calls(typeof(Directory))+"; Environment: "+Calls(typeof(Environment))+"; File: "+Calls(typeof(File)));
        Check(!Regex.IsMatch(Calls(typeof(UnityEngine.Application)),"OpenURL|Quit"),"Application",Calls(typeof(UnityEngine.Application)));
        // Nothing runs by itself except the two frame steps and the camera callbacks.
        const string Runs="StartCoroutine|InvokeRepeating|^Invoke$|CreateDelegate|MoveNext|OnGUI|FixedUpdate";
        var made=md.MethodDefinitions.Select(h=>md.GetMethodDefinition(h)).ToArray();
        var steps=made.Where(m=>Regex.IsMatch(md.GetString(m.Name),"^(Update|LateUpdate|FixedUpdate|OnGUI)$") && a.GetType(Whole2(md,m)) is Type t && t.IsSubclassOf(typeof(UnityEngine.MonoBehaviour))).Select(m=>Whole2(md,m).Split('.').Last()+"."+md.GetString(m.Name)).OrderBy(n=>n,StringComparer.Ordinal).ToArray();
        Check(steps.SequenceEqual(new[]{"NativeObserver.Update","PhoenixGlobalIlluminationMod.LateUpdate"}) && Found(names.Where(n=>n!="Invoke"),Runs.Replace("|^Invoke$","").Replace("|MoveNext",""))=="","its frame steps",string.Join(", ",steps));

        var mine=Methods(a);
        // Keys: every number that stands directly before a call that reads the keyboard.
        var keys=new SortedSet<string>();foreach(var c in mine.Values.SelectMany(x=>x))for(int i=0;i<c.Count;i++)if(Regex.IsMatch(c[i],@"PhoenixInput::(GetKey|GetKeyDown|GetKeyUp|PhysicalKey|TextKey|TextKeyDown)\(|UnityEngine\.Input::"))
            keys.Add(Enumerable.Range(1,3).Select(d=>i-d>=0 && c[i-d].StartsWith("ldc.i4 ") && int.TryParse(c[i-d].Substring(7),out int k) && k>1?((UnityEngine.KeyCode)k).ToString():null).FirstOrDefault(k=>k!=null)??"? "+c[i]);
        Check(string.Join(" ",keys)=="Escape KeypadMultiply","the only keys that it reads: NUM * and Escape",string.Join(" ",keys));

        // Subscribers get the version folder itself as steamapps/workshop/content/1038080/<item>/, without Mods/<Id>/<version>/.
        string item=Path.Combine(Directory.CreateTempSubdirectory("pgi").FullName,"content","1038080","3869999999"),source=Path.Combine(Meta("Root"),"src");Directory.CreateDirectory(Path.Combine(item,"GI"));
        File.Copy(Path.Combine(source,"shaders","prebuilt","phoenix_ultra_gi_shaders.bundle"),Path.Combine(item,"GI","phoenix_ultra_gi_shaders.bundle"));
        var file=a.GetTypes().Single(t=>t.Name=="PhoenixBundleFile");string pin=(string)a.GetTypes().Single(t=>t.Name=="NativeObserver").GetField("pinnedBundleSha256",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
        object at=file.GetMethod("ResolveBundlePath").Invoke(null,new object[]{Path.Combine(item,"plugin_"+ModId+".dll")});
        object why=file.GetMethod("Verify").Invoke(null,new[]{at,pin,"6000.2.7f2"});Check(why==null,"in a Steam Workshop folder it finds and accepts its shader bundle",(why??"accepted").ToString());
        // What the game sends to Steam when the owner submits the mod.
        var mc=(ModConfiguration)new System.Xml.Serialization.XmlSerializer(typeof(ModConfiguration)).Deserialize(new StringReader(File.ReadAllText(Path.Combine(source,"mod.public.config"))));
        var open=Regex.Matches(mc.Description,@"\[(b|h2|list|olist)\]").Select(m=>m.Groups[1].Value).OrderBy(x=>x,StringComparer.Ordinal);var shut=Regex.Matches(mc.Description,@"\[/(b|h2|list|olist)\]").Select(m=>m.Groups[1].Value).OrderBy(x=>x,StringComparer.Ordinal);
        Check(System.Text.Encoding.UTF8.GetByteCount(mc.Description)<8000 && open.SequenceEqual(shut) && mc.Description.EndsWith("InferSSD") && Found(new[]{mc.Description},@"https?:|referral|guest pass|gift|claude|codex|60 ?fps|dlss|guarantee|\?\?|\uFFFD")=="","Workshop text: below Steam's limit, its tags closed, no address, advertising or promise",mc.Description.Length+" characters");
        Check(mc.Tags.Split(',').All(t=>t.Length>=5 && Regex.IsMatch(t,"^[A-Za-z0-9 _]+$")) && mc.Visability=="Private" && mc.ChangeNode.Contains(Release.Version),"tags that the game keeps, a change note, and the first upload stays private",mc.Tags);

        System.Console.WriteLine("--- 9. the graphics code is the code of the approved 0.1.5");
        string old=Path.Combine(Directory.CreateTempSubdirectory("pgi").FullName,"approved.dll");
        using(var zip=ZipFile.OpenRead(Path.Combine(Meta("Root"),Baseline)))zip.Entries.Single(e=>e.Name.EndsWith(".dll")).ExtractToFile(old);
        Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(old)))==BaselineSha,"the approved DLL of the stable package");
        var before=Methods(new AssemblyLoadContext("approved").LoadFromAssemblyPath(old));
        var added=mine.Keys.Where(k=>!before.ContainsKey(k)).OrderBy(k=>k,StringComparer.Ordinal).ToArray();
        bool Kept(string k){var left=before[k].Select(x=>string.Join("\n",x)).ToList();return mine[k].All(x=>left.Remove(string.Join("\n",x)));}
        var other=mine.Keys.Where(k=>before.ContainsKey(k) && !Kept(k)).OrderBy(k=>k,StringComparer.Ordinal).ToArray();
        string Short(string k)=>Regex.Replace(k.Substring(0,k.IndexOf("(",k.IndexOf("::"))),@"^(PhoenixGlobalIllumination|PhoenixUltraGI)\.","");
        System.Console.WriteLine($"     {mine.Values.Sum(x=>x.Count)} methods, {before.Values.Sum(x=>x.Count)} in 0.1.5. Changed: "+string.Join(", ",other.Select(Short))+". New: "+string.Join(", ",added.Select(Short)));
        Check(!other.Concat(added).Any(k=>Regex.IsMatch(Short(k),"^(Exposure|Eye|Glare|GlareModel|PlantGlare|PlantFinder|VisionModel|NaturalVision|SceneMeter|FrameValue|GiFalloff|GiLights|GiChange|GiRetry|GiSettings|GiViewport|VoxelWindow|Palette|Variants|Visibility|LightMath|MasterSwitch|ShareCode|MenuLife|MenuState)")),"exposure, vision, glare, lights, blocks, falloff, gate, share codes and menu rules: every method identical");
        var trimmed=new[]{"NativeObserver+Diagnostic::DrawGi","NativeObserver+Diagnostic::Execute","NativeObserver+Diagnostic::Activate","NativeObserver+Owned::Create","NativeObserver+Owned::Dispose","NativeObserver::ServiceDiagnostic","NativeObserver::UpdateLights","NativeObserver::ToggleGi","NativeObserver::ReleaseDiagnostic","NativeObserver::OnPalette","NativeObserver::OnProbe","NativeObserver::Calibrate"};
        foreach(string t in trimmed)
        {
            string k=other.FirstOrDefault(x=>Short(x)==t);if(k==null){Check(mine.Keys.Any(x=>Short(x)==t),t+": identical");continue;}
            // With less code the compiler keeps a few values on the stack instead of in a local variable (DrawGi). That is no other calculation.
            List<string> Moves(List<string> c)=>c.Where(s=>s!="dup" && s!="ldloc" && s!="stloc").ToList();
            bool exact=Within(mine[k][0],before[k][0]);
            Check(exact || t.EndsWith("DrawGi") && Within(Moves(mine[k][0]),Moves(before[k][0])),t+": the approved instructions in the approved order, some left out",$"{mine[k][0].Count} of {before[k][0].Count}{(exact?"":", local variables aside")}");
        }
        // What DrawGi leaves out is the comparison of the centre region before and after the composite: two copies and two dispatches of one kernel.
        string draw=other.Single(x=>Short(x)==trimmed[0]);int Less(string what)=>before[draw][0].Count(s=>s.Contains(what))-mine[draw][0].Count(s=>s.Contains(what));
        Check(Less("CommandBuffer::DispatchCompute(")==2 && Less("CommandBuffer::CopyTexture(")==2 && Less("CommandBuffer::DrawProcedural(")==0 && Less("CommandBuffer::SetRenderTarget(")==0 && Less("RequestAsyncReadback(")==0 && Less("ReadbackCompare(")==1 && Less("\"PhxGiCompare\"")==1 && Regex.Matches(string.Join("\n",mine[draw][0]),"\"PhxGi(Direct|Gather|Smooth|Trace|AlbedoProbe)\"").Count==5,"DrawGi: every GI kernel and the composite are there, only the self-check of the picture is gone");
        var rest=other.Select(Short).Except(trimmed).ToArray();
        Check(rest.All(k=>Allowed.Contains(k)),"no other method differs, except those of the menu, start, stop and log lines",string.Join(", ",rest.Where(k=>!Allowed.Contains(k))));
    }
    // The menu and the entry point without Live Tuning, two save rules without its hold, and the engine's start, stop, settings rows and log lines.
    static readonly string[] Allowed={"PhoenixGlobalIlluminationMod::.ctor","PhoenixGlobalIlluminationMod::<OnEnable>b__#_#","PhoenixGlobalIlluminationMod::Close","PhoenixGlobalIlluminationMod::Menu","PhoenixGlobalIlluminationMod::MenuPages","PhoenixGlobalIlluminationMod::OnDisable","PhoenixGlobalIlluminationMod::OnEnable","PhoenixGlobalIlluminationMod::RestoreDefaults","PhoenixGlobalIlluminationMod::SetMaster","PhoenixGlobalIlluminationMod::Tick",
        "SettingsShare::Block","SettingsState::Save","Surface::Open",
        "NativeObserver::.cctor","NativeObserver::.ctor","NativeObserver::Connect","NativeObserver::EvaluateIndicator","NativeObserver::FlushIfDue","NativeObserver::Log","NativeObserver::LogChange","NativeObserver::StartObserver","NativeObserver::StopObserver","NativeObserver::Update","NativeObserver::get_Status"};
    static string Whole2(MetadataReader md,MethodDefinition m){var t=md.GetTypeDefinition(m.GetDeclaringType());return md.GetString(t.Namespace)+"."+md.GetString(t.Name);}
}
#endif
