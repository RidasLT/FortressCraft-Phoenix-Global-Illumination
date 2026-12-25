using System;
using System.IO;

namespace PhoenixGlobalIllumination
{
    // 0.1.4 Live Message and Live Response, engine-free part. One current message; a new one replaces it. Plain text only.
    // A question has its own number. Only the owner's choice while it is on screen counts. Closing the card, a timeout, a
    // new message or the end of the session is never an answer.
    internal sealed class LiveNotes
    {
        internal enum Kind { Info, Action, Success, Critical }
        internal enum Reply { None, Pending, Answered, Dismissed, Replaced, Cancelled, Expired }
        internal const int MaxText=160, MaxOption=20, MaxOptions=3, MinAsk=10, MaxAsk=600;
        internal const double InfoSeconds=12, SuccessSeconds=30, EchoSeconds=5;
        internal const double GuardSeconds=.5; // a key pressed while the question appears was meant for something else
        static readonly string[] None=new string[0];
        static readonly string[] kinds={"info","action","success","critical"};
        double shown, expires;
        internal int Version {get;private set;} // the card is drawn again only when this changes
        internal int Id {get;private set;}
        internal bool Visible {get;private set;}
        internal Kind Type {get;private set;}
        internal string Sender {get;private set;}="";
        internal string Text {get;private set;}="";
        internal string[] Options {get;private set;}=None;
        // The last question of this session. It outlives its card, so that the answer can be read later.
        internal int Request {get;private set;}
        internal Reply Status {get;private set;}
        internal int Choice {get;private set;}
        internal string Answer {get;private set;}="";
        internal bool Received {get;private set;}
        internal bool Question => Visible && Id==Request;
        // 0.1.5 the owner has to do something: answer a question, or what a message asks for.
        internal bool Waiting => Visible && Type==Kind.Action && (!Question || Status==Reply.Pending);

        // "kind|text". Null when it is valid.
        internal static string CheckSay(string arg)
        {
            var a=arg.Split('|');
            if(a.Length!=2 || Array.IndexOf(kinds,a[0])<0)return "say needs info, action, success or critical|text";
            return CheckText(a[1],MaxText);
        }
        // "seconds|text|option|option|option"
        internal static string CheckAsk(string arg)
        {
            var a=arg.Split('|');
            if(a.Length<3 || a.Length>2+MaxOptions)return "ask needs seconds|text and 1 to 3 options";
            if(!int.TryParse(a[0],System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out int t) || t<MinAsk || t>MaxAsk)return "ask needs 10..600 seconds";
            string error=CheckText(a[1],MaxText);
            for(int i=2;i<a.Length && error==null;i++)
            {
                error=CheckText(a[i],MaxOption);
                if(Array.IndexOf(a,a[i],2)!=i)error="the same option twice";
            }
            return error;
        }
        static string CheckText(string s,int max)
        {
            if(s.Trim().Length==0)return "empty text";
            if(s.Length>max)return "text longer than "+max;
            foreach(char c in s)
                if(!(char.IsLetterOrDigit(c) && c<0x250) && " .,:;!?()[]-+/%'\"&=*#@\u2026\u2013\u2014\u201E\u201C\u201D\u2018\u2019\u00B7\u00D7\u00B0".IndexOf(c)<0)return "character not allowed";
            return null;
        }
        // The texts below have passed the checks above.
        internal void Say(string arg,string sender,double now)
        {
            var a=arg.Split('|');
            Show((Kind)Array.IndexOf(kinds,a[0]),a[1],None,sender,now);
            expires=Type==Kind.Info?now+InfoSeconds:Type==Kind.Success?now+SuccessSeconds:double.PositiveInfinity;
        }
        internal void Ask(string arg,string sender,double now)
        {
            var a=arg.Split('|');var o=new string[a.Length-2];Array.Copy(a,2,o,0,o.Length);
            for(int i=0;i<o.Length;i++)o[i]=o[i].Trim();
            Show(Kind.Action,a[1],o,sender,now);
            expires=now+int.Parse(a[0],System.Globalization.CultureInfo.InvariantCulture);
            Request=Id;Status=Reply.Pending;Choice=0;Answer="";Received=false;
        }
        void Show(Kind kind,string text,string[] options,string sender,double now)
        {
            End(Reply.Replaced);
            Id++;Type=kind;Text=text.Trim();Options=options;Sender=sender;shown=now;Visible=true;Version++;
        }
        void End(Reply why)
        {
            if(Status==Reply.Pending)Status=why;
            if(!Visible)return;
            Visible=false;Version++;
        }
        internal bool Respond(int request,int option,double now)
        {
            if(!Question || request!=Request || Status!=Reply.Pending || option<1 || option>Options.Length || now<shown+GuardSeconds)return false;
            if(now>=expires){End(Reply.Expired);return false;}
            Status=Reply.Answered;Choice=option;Answer=Options[option-1];expires=now+EchoSeconds;Version++;
            return true;
        }
        internal bool Unconfirmed(string number)=>Status==Reply.Answered && !Received && number==Request.ToString(System.Globalization.CultureInfo.InvariantCulture);
        internal void Confirm(double now)
        {
            Received=true;
            if(!Question)return;
            expires=now+EchoSeconds;Version++;
        }
        internal bool Dismiss(int id)
        {
            if(!Visible || id!=Id)return false;
            End(Reply.Dismissed);return true;
        }
        internal void Clear()=>End(Reply.Cancelled);
        internal void Reset(){End(Reply.Cancelled);Id=Request=Choice=0;Status=Reply.None;Answer="";Received=false;}
        // Information and completion texts stay as long as the command that shows them runs.
        internal void Tick(double now,bool busy)
        {
            if(!Visible || now<expires || busy && Options.Length==0)return;
            End(Reply.Expired);
        }
        internal string State()=>$"message={(Visible?Id+"|"+kinds[(int)Type]:"none")}\nrequest={(Request==0?"none":Request+"|"+Status.ToString().ToLowerInvariant())}\nanswer={(Status==Reply.Answered?Request+"|"+Choice+"|"+Answer:"none")}\n";
    }

    // 0.1.4 what the running mod says about itself, also without a session: one small local file, written on a change only.
    // The PC tool believes it only while the process named here is alive.
    internal sealed class LiveStatus
    {
        readonly string path, head;
        readonly Action<string> log;
        string world, live;
        bool enabled, failed;
        internal LiveStatus(string path,string version,string build,int pid,Action<string> log)
        {this.path=path;this.log=log;head="version="+version+"\nbuild="+build+"\npid="+pid.ToString(System.Globalization.CultureInfo.InvariantCulture)+"\n";}
        internal void Report(string world,bool enabled,string live)
        {
            if(this.world==world && this.enabled==enabled && this.live==live)return;
            this.world=world;this.enabled=enabled;this.live=live;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path,head+"world="+world+"\nenabled="+(enabled?1:0)+"\nlive="+live+"\nend=1\n");
            }
            catch(Exception e){if(!failed)log("live status "+e.Message);failed=true;}
        }
    }
}
