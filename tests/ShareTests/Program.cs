using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using PhoenixGlobalIllumination;

namespace PhoenixGlobalIllumination
{
    internal sealed class ExposureHistory{internal ExposureHistory(Action<int,float> s){} internal bool Reset(UnityEngine.Rendering.HighDefinition.HDCamera c)=>false; internal void Request(UnityEngine.Rendering.HighDefinition.HDCamera c,int f){}}
    internal sealed class SceneMeter{internal bool Broken=>false; internal SceneMeter(Action<float> s){} internal void Request(){}}
}
static partial class ShareTests
{
    static int pass,fail;
    static void Check(bool ok,string name,string detail=""){if(ok)pass++;else fail++;System.Console.WriteLine((ok?"PASS ":"FAIL ")+name+(detail==""?"":"  "+detail));}
    static string Meta(string key)=>typeof(ShareTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().First(a=>a.Key==key).Value;
    static int Main(string[] args)
    {
        string managed=Meta("Managed");
        AssemblyLoadContext.Default.Resolving+=(c,n)=>{string f=Path.Combine(managed,n.Name+".dll");return File.Exists(f)?c.LoadFromAssemblyPath(f):null;};
        string dir=Directory.CreateTempSubdirectory("share").FullName;
        try{Run(dir);Loader(dir,args.Length>1?args[1]:null);if(args.Length>0)Texts(dir,args[0]);}finally{Directory.Delete(dir,true);}
        System.Console.WriteLine($"TOTAL pass={pass} fail={fail}");return fail==0?0:1;
    }
    sealed class Sink:UnityEngine.ILogHandler
    {
        internal static readonly List<string> Lines=new();
        public void LogFormat(UnityEngine.LogType t,UnityEngine.Object o,string f,params object[] a)=>Lines.Add(string.Format(f,a));
        public void LogException(Exception e,UnityEngine.Object o)=>Lines.Add(e.ToString());
    }
    // The real exposure backend; GI needs the running engine to change, so its rows are held here
    // and their definitions are compared with the real ones.
    sealed class World
    {
        internal readonly List<ShareItem> Items=new();internal readonly ExposurePanel Graphics;internal readonly int[] Gi={0,10,16,0,0,50,50,0};
        internal string Clipboard;internal bool GiFails,Local=true;internal readonly SettingsShare Share;internal readonly string Dir;internal int GiSaves;
        internal World(string dir,bool gi=true)
        {
            Dir=dir;Directory.CreateDirectory(dir);
            Graphics=new ExposurePanel(dir);
            var names=new[]{"GI Enabled","GI Intensity","Trace Distance","GI Quality","GI Resolution","GI Softness","GI Stability","GI Light Falloff"};int[] lo={0,0,2,0,0,0,0,0},hi={1,80,16,5,2,100,100,100};
            if(gi)for(int i=0;i<8;i++){int n=i;Items.Add(new ShareItem{Key="GI/"+names[n],Label=names[n],Min=lo[n],Max=hi[n],Scope=ShareScope.Gi,Since=n==7?2:1,Legacy=0,Get=()=>Gi[n],Set=v=>Gi[n]=v.Value,Show=v=>v.ToString()});}
            Items.AddRange(Graphics.ShareItems());
            Share=new SettingsShare(Items,gi,dir,()=>Clipboard,t=>Clipboard=t,()=>{GiSaves++;return Graphics.SaveNow() & !GiFails;},s=>Local || s==ShareScope.Eye?null:"Global Illumination can only change in local single-player.",Sink.Lines.Add);
        }
        internal int?[] All()=>Items.Select(i=>i.Get()).ToArray();
        internal void Load(int?[] v){for(int i=0;i<v.Length;i++)if(Items[i].Get()!=v[i])Items[i].Set(v[i]);}
        internal Parameter Row(string n)=>Share.Parameters.First(p=>p.Name==n);
        internal string Press(string n){Row(n).Set(1);return Share.Message;}
        internal string Import(string code){Clipboard=code;Press("Paste settings code");return Press("Validate code");}
        internal Dictionary<string,string> Files()=>Directory.GetFiles(Dir,"*.cfg").Where(f=>!f.EndsWith("share-undo.cfg")).ToDictionary(Path.GetFileName,File.ReadAllText);
    }
    static int?[] Random(World w,int seed){var r=new System.Random(seed);return w.Items.Select(i=>i.Optional && r.Next(3)==0?(int?)null:r.Next(i.Min,i.Max+1)).ToArray();}
    static bool Same(IEnumerable<int?> a,IEnumerable<int?> b)=>a.SequenceEqual(b);
    static List<byte> Bytes(string code)
    {
        const string L="ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";var d=new List<byte>();int bits=0,n=0;
        foreach(char c in code.Substring(code.LastIndexOf('-')+1)){bits=bits<<5|L.IndexOf(c);n+=5;if(n>=8){n-=8;d.Add((byte)(bits>>n));bits&=(1<<n)-1;}}
        d.RemoveRange(d.Count-ShareCode.Sum,ShareCode.Sum);return d;
    }
    // A code whose checksum is right although its content was altered: a hostile or foreign code, not a damaged one.
    static string Forge(string code,Action<List<byte>> change,ShareScope scope=ShareScope.All,int schema=ShareCode.Schema){var d=Bytes(code);change(d);return ShareCode.Write(schema,scope,d);}

    // Every text of the new page and the vision rows with the space it gets in Surface.cs: width|size|bold|lines|text (measured by Layout.ps1).
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Texts(string dir,string file)
    {
        var w=new World(Path.Combine(dir,"t"));var o=new List<string>();void Add(int width,int size,bool bold,int lines,string t){string l=$"{width}|{size}|{(bold?1:0)}|{lines}|{t}";if(t!="" && !o.Contains(l))o.Add(l);}
        void Page(){foreach(var p in w.Share.Parameters){var r=p.Read();if(!r.Supported)continue;Add(p.Heading?Layout.Heading:p.Button!=null?Layout.ButtonName:p.Wide?Layout.WideName:Layout.Name,p.Heading || p.Wide?Layout.Chip:Layout.Main,!p.Heading && !p.Wide,1,p.Name);Add(p.Wide?Layout.WideApplied:p.Diagnostic?Layout.Info:Layout.ButtonApplied,Layout.Small,false,1,r.Applied);if(p.Button!=null)Add(Layout.Button,Layout.Chip,true,1,p.Button);}}
        Page();
        foreach(bool top in new[]{false,true}){var v=w.Items.Select(i=>(int?)(top?i.Max:i.Min)).ToArray();w.Load(w.Items.Select(i=>(int?)(top?i.Min:i.Max)).ToArray());w.Import(ShareCode.Encode(ShareScope.All,ShareCode.Select(w.Items,ShareScope.All),v,"100.100.100"));w.Press("Preview Changes");Page();w.Press("Apply Settings");Page();}
        w.Load(w.Items.Select(i=>i.Optional?null:(int?)i.Min).ToArray());w.Import(ShareCode.Encode(ShareScope.All,ShareCode.Select(w.Items,ShareScope.All),w.Items.Select(i=>(int?)i.Min).ToArray()));w.Press("Preview Changes");Page();
        foreach(string l in Sink.Lines.Where(l=>l.StartsWith("share ") && !l.StartsWith("share restore") && !l.StartsWith("share undo") && !l.Contains("Exception")))Add(Layout.Body,Layout.Small,false,2,l.StartsWith("share refused: ")?"!   "+l.Substring(15):l.Substring(6));
        foreach(var t in new[]{"Global Illumination","Eye Adaptation","Diagnostics"})Add(Layout.Tab,Layout.Chip,true,1,t);Add(Layout.Brand,Layout.Title,true,1,"PHOENIX");Add(Layout.Product,Layout.Title,true,1,"GLOBAL ILLUMINATION");Add(Layout.ModName,Layout.Small,false,1,"Mod Enabled");Add(Layout.ModChip,Layout.Chip,true,1,"OFF");Add(Layout.Key,Layout.Small,false,1,Surface.KeysMenu);Add(Layout.Key,Layout.Small,false,1,Surface.KeysWalk);DiagnosticTexts(Add);Add(Layout.Share,Layout.Chip,true,1,"Share Settings");Add(Layout.Defaults,Layout.Chip,true,1,"Restore Game Defaults");
        void Values(IEnumerable<Parameter> rows){foreach(var p in rows.Where(p=>!p.Diagnostic)){Add(Layout.Name,Layout.Main,true,1,p.Name);if(!p.IsSwitch)foreach(int v in new[]{p.Min,p.Max})Add(p.Cycle?Layout.Cycle:Layout.Value,p.Cycle?Layout.Chip:Layout.Main,true,1,p.Display(v)+(p.Cycle?" >":""));if(p.Native!=null)Add(Layout.Body,Layout.Small,false,2,p.Name+"    /    Default: "+(p.NativeLabel?.Invoke()??p.Display(p.Native()))+(p.Tooltip==null?"":"    /    "+p.Tooltip())+"    /    Reset one");}}
        var gi=RealGi(Path.Combine(dir,"rows"));Values(gi.Parameters);
#if !PUBLIC_EDITION
        Values(gi.DiagnosticRows);
#endif
        Values(w.Graphics.Section.Parameters);foreach(var p in gi.Parameters.Where(p=>p.Diagnostic))Add(Layout.Name,Layout.Main,true,1,p.Name);
        foreach(var p in w.Graphics.Section.Parameters)Add(p.Heading?Layout.Heading:Layout.Name,p.Heading?Layout.Chip:Layout.Main,!p.Heading,1,p.Name);
        File.WriteAllLines(file,o);
    }

    // 0.1.5 real codes of 0.1.0 to 0.1.4, written by the plugins that were released (released-codes.txt).
    static void Released(World w,Action<string,string,string> refused)
    {
        var lines=File.ReadAllLines(Path.Combine(Meta("Root"),"tests","ShareTests","released-codes.txt")).Where(l=>l!="" && l[0]!='#').Select(l=>l.Split('\t')).ToArray();
        var recorded=new[]{1,2}.ToDictionary(n=>n,n=>File.ReadAllText(Path.Combine(Meta("Root"),"tests","ShareTests",$"schema-{n}.txt")).Trim().Split(' '));
        Check(lines.Length==60 && lines.All(l=>{var d=Bytes(l[1]);return recorded[d[0]][d[4]-1]==$"{d[5]:X2}{d[6]:X2}{d[7]:X2}{d[8]:X2}";}),"released codes: their lists are the recorded ones of schema 1 and 2",lines.Length+" codes");
        var start=w.All();var glare=w.Graphics.Section.Parameters.First(p=>p.IsSwitch && p.Name=="Adaptive Light Glare");int seed=100;
        foreach(string version in new[]{"0.1.0","0.1.1","0.1.2","0.1.3","0.1.4"})foreach(string kind in new[]{"ALL","GI","EYE"})
        {
            int good=0,n=0;string m="",first="";
            foreach(var l in lines.Where(l=>l[0]==version && l[1].Substring(5,kind.Length+1)==kind+"-"))
            {
                n++;w.Load(Random(w,seed++));w.Graphics.Save();var was=w.All();var files=w.Files();
                var sent=l[2].Split(';').Select(x=>x.Split('=')).ToDictionary(x=>x[0],x=>x[1]=="game"?(int?)null:int.Parse(x[1]));
                bool Mine(ShareItem i)=>kind=="ALL" || (i.Scope==ShareScope.Gi)==(kind=="GI");
                // What the code could not contain: the light of that time (falloff 0 %) and Adaptive Light Glare OFF.
                var want=w.Items.Select((i,k)=>!Mine(i)?was[k]:sent.TryGetValue(i.Key,out var v)?v:i.Key=="GI/GI Light Falloff"?0:null).ToArray();
                int newer=w.Items.Count(i=>Mine(i) && !sent.ContainsKey(i.Key));
                m=w.Import(l[1]);bool ok=!w.Share.Warning && m.Contains(newer>0?$"Mod {version} did not have {newer} of the settings":version==Release.Version?"differ.":$"Mod {version} has the same settings");
                w.Press("Preview Changes");var rows=w.Share.Parameters.Where(p=>p.Wide && p.Read().Supported).ToList();
                ok&=rows.Count==want.Where((v,k)=>v!=was[k]).Count() && Same(was,w.All()) && files.SequenceEqual(w.Files());
                foreach(var p in rows){bool absent=!sent.ContainsKey(w.Items.First(i=>i.Label==p.Name).Key);string text=p.Read().Applied;ok&=text.EndsWith(" (default)")==absent;if(absent && first=="")first=p.Name+": "+text;}
                w.Press("Apply Settings");ok&=!w.Share.Warning && Same(want,w.All()) && (kind=="GI" || glare.Read().Value==0) && Same(new World(w.Dir).All().Skip(8),want.Skip(8));
                w.Press("Undo Last Import");ok&=!w.Share.Warning && Same(was,w.All()) && files.SequenceEqual(w.Files());
                if(ok)good++;
            }
            Check(good==n && n==4,$"{kind} codes of {version}: every value, defaults for what is newer, the other part untouched, undo",$"{good} of {n}  {m}  {first}");
        }
        w.Load(start);w.Graphics.Save();
        string Of(string version,string kind)=>lines.Last(l=>l[0]==version && l[1].Contains("-"+kind+"-"))[1];
        string all1=Of("0.1.3","ALL"),all2=Of("0.1.4","ALL"),today=ShareCode.Encode(ShareScope.All,w.Items,start);
        refused("a code of today that claims schema 2",Forge(today,d=>d[0]=2,ShareScope.All,2),"different list");
        refused("a code of 0.1.4 that claims schema 3",Forge(all2,d=>d[0]=3),"different list");
        refused("a code of 0.1.4 that claims schema 1",Forge(all2,d=>d[0]=1,ShareScope.All,1),"different list");
        refused("a code of 0.1.3 with an extra value",Forge(all1,d=>{d.Add(0);d.Add(9);},ShareScope.All,1),"wrong length");
        refused("a code of 0.1.3 with one value less",Forge(all1,d=>d.RemoveRange(d.Count-2,2),ShareScope.All,1),"wrong length");
        refused("a code of 0.1.3 that counts today's settings",Forge(all1,d=>d[9]=(byte)w.Items.Count,ShareScope.All,1),"wrong length");
        refused("a code of 0.1.3 with GI Intensity 81",Forge(all1,d=>{d[ShareCode.Header+2]=0;d[ShareCode.Header+3]=81;},ShareScope.All,1),"GI Intensity = 81");
        refused("a code of 0.1.4 with GI Light Falloff 101",Forge(all2,d=>{d[ShareCode.Header+14]=0;d[ShareCode.Header+15]=101;},ShareScope.All,2),"GI Light Falloff = 101");
        refused("a damaged code of 0.1.3",all1.Remove(40,1),"damaged");
        int caught=0,tried=0;
        foreach(string code in new[]{all1,Of("0.1.0","GI"),Of("0.1.1","EYE"),all2})for(int i=9;i<code.Length;i++)foreach(char x in "A7"){if(code[i]==x)continue;tried++;if(ShareCode.Decode(code.Substring(0,i)+x+code.Substring(i+1),s=>ShareCode.Select(w.Items,s),out _)==null)caught++;}
        Check(caught==tried,"every single wrong character is found in older codes too",$"{caught} of {tried}");
        // The undo copy that an older mod left on disk.
        string undo=Path.Combine(w.Dir,"share-undo.cfg");w.Load(Random(w,300));w.Graphics.Save();var here=w.All();File.WriteAllText(undo,all1);
        var next=new World(w.Dir);next.Load(here);next.Press("Undo Last Import");var values=lines.Last(l=>l[1]==all1)[2].Split(';').Select(x=>x.Split('=')).ToDictionary(x=>x[0],x=>x[1]=="game"?(int?)null:int.Parse(x[1]));
        Check(!next.Share.Warning && !File.Exists(undo) && Same(next.All(),next.Items.Select((i,k)=>values.TryGetValue(i.Key,out var v)?v:here[k])),"an undo copy of 0.1.3 brings its settings back and leaves the newer ones as they are",next.Share.Message);
        w.Load(start);w.Graphics.Save();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Run(string dir)
    {
        UnityEngine.Debug.unityLogger.logHandler=new Sink();
        System.Console.WriteLine("--- 1. the shared list");
        var w=new World(Path.Combine(dir,"a"));
        var real=(PhoenixUltraGI.NativeObserver)RuntimeHelpers.GetUninitializedObject(typeof(PhoenixUltraGI.NativeObserver));
        typeof(PhoenixUltraGI.NativeObserver).GetField("settings",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(real,new PhoenixUltraGI.GiSettings());
        real.Connect(Path.Combine(dir,"gi"));
        string Def(ShareItem i)=>$"{i.Key}|{i.Min}|{i.Max}|{i.Optional}|{i.Scope}|since {i.Since}|older codes {(i.Legacy.HasValue?i.Legacy.ToString():"no value")}";
        var gi=real.ShareItems().ToList();
        Check(gi.Select(Def).SequenceEqual(w.Items.Take(8).Select(Def)),"GI: the eight settings of the real module",string.Join(", ",gi.Select(i=>i.Label)));
        foreach(var i in w.Items)System.Console.WriteLine("     "+Def(i));
        Check(w.Items.Select(i=>i.Key).Distinct().Count()==w.Items.Count && w.Items.Count<=255 && w.Items.All(i=>i.Min>short.MinValue && i.Max<=short.MaxValue && i.Min<i.Max),"unique keys, values fit the code",w.Items.Count+" settings");
        Check(!w.Items.Any(i=>Regex.IsMatch(i.Key,"live|view|diagnos|debug|path|folder|name|user",RegexOptions.IgnoreCase)),"Live Tuning, GI View, diagnostics, paths and names are not in the list");
        var pages=w.Graphics.Section.Parameters.Where(p=>!p.Diagnostic).Select(p=>p.Name).OrderBy(x=>x).ToArray();
        Check(pages.SequenceEqual(w.Graphics.ShareItems().Select(i=>i.Label).OrderBy(x=>x)),"every exposure and vision slider and switch is in it",pages.Length+" rows");
        uint F(ShareScope s)=>ShareCode.Fingerprint(ShareCode.Select(w.Items,s));
        string prints=$"{F(ShareScope.All):X8} {F(ShareScope.Gi):X8} {F(ShareScope.Eye):X8}";
        Check(prints==File.ReadAllText(Path.Combine(Meta("Root"),"tests","ShareTests",$"schema-{ShareCode.Schema}.txt")).Trim(),$"the list is the one recorded for schema {ShareCode.Schema} (a changed list needs a new schema number)",prints);

        System.Console.WriteLine("--- 2. round trip");
        bool ok=true;int longest=0;
        for(int n=0;n<200;n++)
        {
            var want=Random(w,n);w.Load(want);w.Press("All settings");string code=w.Clipboard;longest=Math.Max(longest,code.Length);
            w.Load(Random(w,n+1000));w.Import(code);var got=w.Press("Apply Settings");if(!Same(want,w.All()) || w.Share.Warning){ok=false;System.Console.WriteLine(got);break;}
        }
        Check(ok,"200 random configurations: export, import, equal in every setting",longest+" characters at most");
        w.Load(Random(w,1));var before=w.All();
        foreach(var (row,scope) in new[]{("Global Illumination only",ShareScope.Gi),("Eye Adaptation + Vision only",ShareScope.Eye)})
        {
            w.Load(Random(w,2));w.Press(row);string code=w.Clipboard;var src=w.All();w.Load(before);w.Import(code);w.Press("Apply Settings");var now=w.All();
            bool part=true;for(int i=0;i<now.Length;i++)if(now[i]!=(w.Items[i].Scope==scope?src[i]:before[i]))part=false;
            Check(part && !w.Share.Warning,row+": changes exactly its own settings",$"{ShareCode.Select(w.Items,scope).Count} settings, {code.Length} characters: {code}");w.Load(before);
        }
        {var again=new World(Path.Combine(dir,"a"));w.Load(before);w.Graphics.Save();again=new World(Path.Combine(dir,"a"));Check(Same(again.All().Skip(8),before.Skip(8)),"imported values are the saved ones after a restart");}
        w.Press("All settings");string good=w.Clipboard;
        Check(Regex.IsMatch(good,"^PGI3-ALL-[A-Z2-7]+$"),"only letters, digits and two dashes",good);
        w.Load(Random(w,3));w.Import("  `"+string.Join("\r\n",Enumerable.Range(0,good.Length/40+1).Select(i=>good.Substring(i*40,Math.Min(40,good.Length-i*40))))+"` \n");Check(!w.Share.Warning,"line breaks, spaces and code marks from a chat are accepted");
        w.Import(good.ToLowerInvariant());Check(!w.Share.Warning,"lower case is accepted");

        System.Console.WriteLine("--- 3. versions");
        var items=ShareCode.Select(w.Items,ShareScope.All);var target=Random(w,5);
        foreach(string v in new[]{"0.1.0","0.4.0","1.12.255"}){string m=w.Import(ShareCode.Encode(ShareScope.All,items,target,v));Check(!w.Share.Warning && m.Contains(v) && w.Row("Mod version").Read().Applied.Contains("this "+Release.Version) && w.Row("Mod version").Read().Applied.Contains("code "+v),"other mod version, same verified schema: accepted and shown "+v,m);}
        void Refused(string what,string code,string expect)
        {
            var was=w.All();var files=w.Files();string m=w.Import(code);bool apply=w.Row("Apply Settings").Read().Enabled,preview=w.Row("Preview Changes").Read().Enabled;w.Press("Apply Settings");
            Check(w.Share.Warning && !apply && !preview && m.Contains(expect) && Same(was,w.All()) && files.SequenceEqual(w.Files()),"refused: "+what,m);
        }
        w.Graphics.Save();
        Refused("newer schema",Forge(good,d=>d[0]=4,ShareScope.All,4),"schema 4. This mod reads schemas 1 to 3");
        Released(w,Refused);
        Refused("same schema number but another list",Forge(good,d=>d[7]^=1),"different list");
        Refused("schema 0",Forge(good,d=>d[0]=0,ShareScope.All,0),"schema 0");

        System.Console.WriteLine("--- 4. damaged, malformed and out of range");
        foreach(var (n,c,e) in new[]{("empty",""," no text"),("blank"," \r\n\t","no text"),("ordinary text","hello world","not a Phoenix"),("only the prefix","PGI3-ALL-","incomplete"),("cut in the middle",good.Substring(0,good.Length/2),"damaged"),("one character missing",good.Remove(60,1),"damaged"),("one character too many",good+"A","damaged"),("one character changed",good.Substring(0,60)+(good[60]=='A'?'B':'A')+good.Substring(61),"damaged"),("a character that cannot occur",good.Substring(0,60)+"!"+good.Substring(61),"character"),("very long text",new string('A',100000),"Too long"),("a GI code named ALL","PGI3-ALL-"+Gi(),"type"),("another product","ABC1-ALL-"+good.Substring(9),"not a Phoenix"),("a code of the older combined mod","PUG1-ALL-"+good.Substring(9),"not a Phoenix"),("two codes",good+good,"damaged")})Refused(n,c,e);
        string Gi(){w.Press("Global Illumination only");return w.Clipboard.Substring(8);}
        int caught=0,all=0;var chars=good.ToCharArray();
        for(int i=9;i<good.Length;i++)foreach(char x in "A7"){if(good[i]==x)continue;chars[i]=x;all++;if(ShareCode.Decode(new string(chars),s=>ShareCode.Select(w.Items,s),out _)==null)caught++;chars[i]=good[i];}
        Check(caught==all,"every single wrong character is found",$"{caught} of {all}");
        var rnd=new System.Random(9);bool thrown=false;for(int i=0;i<20000;i++){string x=(i%2==0?"PGI3-ALL-":"")+new string(Enumerable.Range(0,rnd.Next(0,400)).Select(_=>i%3==0?(char)rnd.Next(1,65535):"ABCDEFGHIJKLMNOPQRSTUVWXYZ234567-"[rnd.Next(33)]).ToArray());try{if(ShareCode.Decode(x,s=>ShareCode.Select(w.Items,s),out string why)!=null || why==null)thrown=true;}catch{thrown=true;}}
        Check(!thrown,"20000 random texts: always a reason, never an exception");
        int bad=0,tried=0;
        for(int i=0;i<items.Count;i++)foreach(int v in new[]{items[i].Min-1,items[i].Max+1,short.MaxValue,short.MinValue+1,int.MinValue})
        {
            if(v==int.MinValue && items[i].Optional)continue;int at=ShareCode.Header+2*i;short s=v==int.MinValue?short.MinValue:(short)v;tried++;
            string c=Forge(good,d=>{d[at]=(byte)(s>>8);d[at+1]=(byte)s;});if(ShareCode.Decode(c,q=>ShareCode.Select(w.Items,q),out string why)==null && why.Contains(items[i].Label))bad++;
        }
        Check(bad==tried,"every setting refuses values outside its range, or a missing value where none is allowed",$"{bad} of {tried}");
        Refused("a value out of range",Forge(good,d=>{d[ShareCode.Header+2]=0;d[ShareCode.Header+3]=81;}),"GI Intensity = 81");
        Refused("a wrong number of settings",Forge(good,d=>d[9]--),"wrong length");Refused("an extra setting",Forge(good,d=>{d.Add(0);d.Add(1);}),"wrong length");

        System.Console.WriteLine("--- 5. preview, atomic import, undo");
        w.Load(Random(w,20));w.Graphics.Save();var start=w.All();var disk=w.Files();target=Random(w,21);string next=ShareCode.Encode(ShareScope.All,items,target);int differ=start.Zip(target).Count(p=>p.First!=p.Second);
        Check(!new World(Path.Combine(dir,"b")).Row("Undo Last Import").Read().Enabled,"nothing to undo at first");
        w.Import(next);string msg=w.Press("Preview Changes");var shown=w.Share.Parameters.Where(p=>p.Wide && p.Read().Supported).ToList();
        Check(shown.Count==differ && msg.StartsWith(differ+" changes") && Same(start,w.All()) && disk.SequenceEqual(w.Files()),"preview lists every difference and changes nothing",$"{differ} changes, for example {shown[0].Name}: {shown[0].Read().Applied}");
        w.Press("Apply Settings");Check(Same(target,w.All()) && !w.Row("Apply Settings").Read().Enabled && w.Row("Undo Last Import").Read().Enabled,"applied; Apply needs a new validation",w.Share.Message);
        w.Load(Random(w,22));w.Press("Undo Last Import");Check(Same(start,w.All()) && !w.Row("Undo Last Import").Read().Enabled && !File.Exists(Path.Combine(w.Dir,"share-undo.cfg")),"Undo Last Import restores the complete previous configuration",w.Share.Message);
        w.Import(next);w.Press("Apply Settings");w=new World(w.Dir){};Check(w.Row("Undo Last Import").Read().Enabled,"undo is still there after a restart");
        for(int i=0;i<7;i++)w.Gi[i]=target[i].Value;w.Press("Undo Last Import");Check(Same(start,w.All()),"and works");
        // Failures in the middle.
        items=ShareCode.Select(w.Items,ShareScope.All);w.Load(start);w.Graphics.Save();disk=w.Files();int broken=0,cases=0;
        for(int k=0;k<items.Count;k++)
        {
            if(start[k]==target[k])continue;
            foreach(bool throws in new[]{true,false})
            {
                var item=items[k];var set=item.Set;int calls=0;cases++;
                item.Set=v=>{if(++calls==1 && throws)throw new InvalidOperationException("x");if(calls>1)set(v);};
                w.Import(next);w.Press("Apply Settings");item.Set=set;
                if(!Same(start,w.All()) || !w.Share.Warning || !w.Share.Message.Contains("All previous settings are restored") || w.Row("Undo Last Import").Read().Enabled || File.Exists(Path.Combine(w.Dir,"share-undo.cfg")))broken++;
            }
        }
        Check(broken==0 && disk.SequenceEqual(w.Files()),"a setting that throws or ignores its value: complete rollback, in memory and on disk",$"{cases} failure points");
        w.GiFails=true;w.Import(next);msg=w.Press("Apply Settings");Check(Same(start,w.All()) && w.Share.Warning && msg.Contains("could not be written") && disk.SequenceEqual(w.Files()),"a settings file that cannot be written: complete rollback",msg);w.GiFails=false;
        foreach(string file in new[]{"eye-v1.cfg","vision-v1.cfg","glare-v1.cfg"})
        {
            string f=Path.Combine(w.Dir,file);using(var hold=new FileStream(f,FileMode.Open,FileAccess.Read,FileShare.Read)){w.Import(next);msg=w.Press("Apply Settings");}
            bool mem=Same(start,w.All()) && w.Share.Warning;w.Graphics.SaveNow();Check(mem && disk.SequenceEqual(w.Files()),"locked file "+file+": previous settings stay",msg);
        }
        {
            var f=w.Graphics.ShareItems().First(i=>i.Key=="Eye Adaptation/Light to Dark Time");f.Set(77);bool first,second;string path=Path.Combine(w.Dir,"eye-v1.cfg");
            using(var hold=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){first=w.Graphics.SaveNow();second=w.Graphics.SaveNow();}
            Check(!first && !second && w.Graphics.SaveNow() && File.ReadAllText(path).Contains("Eye Adaptation/Light to Dark Time=77"),"a failed write is tried again, never reported as saved");w.Load(start);w.Graphics.Save();
        }
        Directory.CreateDirectory(Path.Combine(w.Dir,"share-undo.cfg.tmp"));w.Import(next);msg=w.Press("Apply Settings");Check(Same(start,w.All()) && w.Share.Warning,"no undo copy, no import",msg);Directory.Delete(Path.Combine(w.Dir,"share-undo.cfg.tmp"));
        w.Local=false;w.Import(next);msg=w.Press("Apply Settings");Check(Same(start,w.All()) && w.Share.Warning,"GI codes are refused outside local single-player",msg);
        var eye=ShareCode.Select(w.Items,ShareScope.Eye);w.Import(ShareCode.Encode(ShareScope.Eye,eye,eye.Select(i=>(int?)i.Max).ToList()));w.Press("Apply Settings");Check(eye.All(i=>i.Get()==i.Max) && !w.Share.Warning,"Eye + Vision codes are allowed there");w.Press("Undo Last Import");w.Local=true;
#if !PUBLIC_EDITION
        SaveHold.On=true;w.Import(next);msg=w.Press("Apply Settings");Check(Same(start,w.All()) && w.Share.Warning,"no import while Live Tuning runs",msg);SaveHold.On=false;
#endif
        w.Import(ShareCode.Encode(ShareScope.All,items,start));Check(w.Press("Preview Changes").Contains("equals"),"a code with the current settings",w.Share.Message);
        var none=new World(Path.Combine(dir,"c"),false);Check(!none.Row("All settings").Read().Enabled && none.Import(next).Contains("not available") && none.Row("Eye Adaptation + Vision only").Read().Enabled,"without the GI module only Eye + Vision can be shared",none.Share.Message);
        File.WriteAllText(Path.Combine(dir,"c","share-undo.cfg"),"garbage");none=new World(Path.Combine(dir,"c"));Check(!none.Row("Undo Last Import").Read().Enabled,"a damaged undo copy is ignored");
        w.Clipboard=null;w.Press("Paste settings code");Check(w.Share.Warning && !w.Row("Validate code").Read().Enabled,"an empty clipboard",w.Share.Message);

        System.Console.WriteLine("--- 6. privacy and safety");
        int mark=Sink.Lines.Count;w.Import("my secret text 12345");w.Import(good);w.Press("Apply Settings");w.Press("Undo Last Import");
        Check(!Sink.Lines.Skip(mark).Any(l=>l.Contains("secret") || l.Contains(good.Substring(20,20))),"clipboard text never reaches the log",Sink.Lines.Count-mark+" log lines");
        var raw=System.Text.Encoding.ASCII.GetString(Bytes(good).ToArray());Check(!raw.Contains(Environment.UserName,StringComparison.OrdinalIgnoreCase) && Bytes(good).Count==ShareCode.Header+2*items.Count,"a code holds the header and one number per setting, nothing else",Bytes(good).Count+" bytes");
        string src2=string.Concat(new[]{"Share.cs","ShareCode.cs"}.Select(f=>File.ReadAllText(Path.Combine(Meta("Root"),"src","settings",f))));
        Check(!Regex.IsMatch(src2,@"System\.Net|WebRequest|HttpClient|Socket|Process\.Start|Arm\("),"no network, no process, no way to arm Live Tuning");
        Check(w.Share.Parameters.Where(p=>p.Button!=null).All(p=>p.IsSwitch && p.Read().Value==0) && string.Join("|",w.Share.Parameters.Take(11).Select(p=>p.Name))=="Export (copies a code)|All settings|Global Illumination only|Eye Adaptation + Vision only|Import|Paste settings code|Validate code|Mod version|Preview Changes|Apply Settings|Undo Last Import","menu order");
    }
}
