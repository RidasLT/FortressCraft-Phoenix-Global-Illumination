using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace PhoenixGlobalIllumination
{
    // 0.3.14 Live Tuning, engine-free part. OFF by default, never stored, switched on by the owner in Diagnostics.
    // Local files only, in one fixed folder. A command may set allowlisted menu parameters, request a picture of the
    // game's own frame, wait, restore or stop. No network, no code loading, no input, no desktop access.
    // Every stop (Live Tuning OFF, STOP file, stop command, idle, world exit, unload) restores the starting values.
    internal sealed class LiveSession
    {
        internal const int MaxBytes=2048, MaxSteps=24, MaxShots=200;
        internal const double IdleSeconds=600, PollSeconds=.2, StateSeconds=.5, TraceSeconds=.1, ShotSettle=.4;
        readonly string root;
        readonly Func<IReadOnlyDictionary<string,Parameter>> resolve;
        readonly Action<string> shoot, log;
        readonly Action<bool> hold;
        readonly Func<bool,bool> veil;
        readonly Func<string> readings, trace;
        readonly string traceHeader;
        struct Saved { internal int Value; internal bool Game; }
        readonly Dictionary<string,Saved> saved=new Dictionary<string,Saved>();
        IReadOnlyDictionary<string,Parameter> targets;
        readonly Queue<string[]> steps=new Queue<string[]>();
        readonly StringBuilder rows=new StringBuilder();
        string folder, id="0", result="", sender="";
        double poll, state, sample, wait, lastCommand, clock;
        bool Busy=>steps.Count>0 || clock<wait;
        // 0.1.5 what the strip above the hotbar says. Each one is a fact of this session: a message waits for the owner, a
        // measuring command runs or the agent has announced a test, a lock is on, the menu is open, or the agent has just ended
        // its test. There is no progress value, because nobody knows it. An interrupted test can no longer be ended as completed.
        internal enum Phase { Active, Paused, Waiting, Running, Still, Completed }
        internal static readonly string[] Phases={"LIVE ACTIVE","LIVE PAUSED","WAITING FOR OWNER","TEST RUNNING","STAY STILL","TEST COMPLETED"};
        internal const double CompletedSeconds=10;
        bool testing, measures;
        double completed=double.NegativeInfinity;
        internal bool Lithuanian {get;private set;} // the language of the agent's texts, for the fixed words beside them
        internal Phase Current(double now)=>Notes.Waiting?Phase.Waiting:testing || measures && Busy?Phase.Running:Locked?Phase.Still:Paused?Phase.Paused:
            now<completed+CompletedSeconds?Phase.Completed:Phase.Active;
        void Forget(){testing=measures=Lithuanian=false;completed=double.NegativeInfinity;}
        int shots, faults;
        internal bool Armed {get;private set;}
        internal bool Active {get;private set;}
        internal string Folder=>folder;
        // Two reasons, one lock. 0.1.3 Held: a "hold" step of a running command; it ends with that command, with its own time
        // limit, and with every way a session can end. 0.1.4 Still: "Stay Still", set by the owner in Diagnostics or by the
        // agent; it ends when either of them ends it, and with the session. Neither is ever stored.
        internal const double MaxHold=120, ContactSeconds=120, OwnerPause=10;
        double holdEnd, freed=double.NegativeInfinity;
        bool agent; // who set Stay Still
        internal bool Held {get;private set;}
        internal bool Still {get;private set;}
        internal bool Locked {get;private set;}
        internal const string LockedText="Camera & Movement Locked", FreeText="Movement Allowed";
        void Apply()
        {
            bool want=Active && (Held || Still);
            if(want==Locked)return;
            Locked=want;
            if(want){hold?.Invoke(true);return;}
            try{hold?.Invoke(false);}catch(Exception e){log("live hold "+e.Message);}
        }
        void Release(string why)
        {
            if(!Held)return;
            Held=false;Apply();
            Note((Still?"measurement lock ended, Stay Still goes on: ":"movement free: ")+why);
        }
        void SetStill(bool on,bool byAgent)
        {
            if(on==Still && !on)return;
            Still=on;agent=on && byAgent;Apply();
            Note("stay still "+(on?"ON":"OFF")+(byAgent?" by the agent":" by the owner"));
        }
        // The row in Diagnostics. Chosen before the menu closes for the first time, it locks in the call that starts the session.
        internal void SetStill(bool on,double now)
        {
            if(!on){if(!Free(now))Still=false;return;}
            if(!Active){Still=Armed;agent=false;return;}
            freed=double.NegativeInfinity; // the owner wants a lock again
            try{SetStill(true,false);state=0;}
            catch(Exception e){log("live lock "+e.Message);Stop("fault");}
        }
        // The owner's release, at any time: both locks at once. A measurement that needed them is not continued.
        internal bool Free(double now)
        {
            if(!Locked)return false;
            Held=Still=false;freed=now;state=0;Apply();
            Note("released by the owner");
            if(Busy || testing)Interrupt("the owner released the lock");
            return true;
        }
        void Interrupt(string why)
        {
            steps.Clear();wait=0;testing=false;Unveil();
            Release("interrupted");
            if(!Paused)Restore();
            result="interrupted: "+why+", starting values restored";Note(result);
        }
        // The message card is not part of any picture: it is hidden some frames before one is taken.
        bool veiled;
        void Unveil(){if(!veiled)return;veiled=false;veil?.Invoke(false);}
        internal LiveNotes Notes {get;}=new LiveNotes();
        internal bool Answer(int request,int option,double now)
        {
            if(!Active || !Notes.Respond(request,option,now))return false;
            lastCommand=now;state=0;Note("answer "+request+" "+option+" "+Notes.Answer);return true;
        }
        internal bool Dismiss(int message,double now)
        {
            if(!Active || !Notes.Dismiss(message))return false;
            state=0;Note("message "+message+" closed by the owner");return true;
        }
        // 0.1.4 The menu during a session. Its owner gets the starting values and the settings files back, and nothing is
        // measured or changed from outside until it closes. Messages, answers and Stay Still go on.
        internal bool Paused {get;private set;}
        int opened;
        internal void MenuOpened(double now)
        {
            if(!Active || Paused)return;
            if(Busy || testing)Interrupt("the owner opened the menu");else Restore();
            Release("menu open");
            Paused=true;SaveHold.On=false;opened++;state=0;
            Note("menu open, starting values restored");
        }
        internal LiveSession(string root,Func<IReadOnlyDictionary<string,Parameter>> resolve,Action<string> shoot,
            Func<string> readings,string traceHeader,Func<string> trace,Action<string> log,Action<bool> hold=null,Func<bool,bool> veil=null)
        {
            this.hold=hold;this.veil=veil;
            this.root=root;this.resolve=resolve;this.shoot=shoot;this.readings=readings;
            this.traceHeader=traceHeader;this.trace=trace;this.log=log;
        }
        string In=>Path.Combine(root,"command.txt");
        string StopFile=>Path.Combine(root,"STOP");
        internal bool Ended {get;private set;} // a session was stopped by opening the menu that is now on screen
        internal void Arm(bool on){Ended=false;if(on)Armed=!Active;else Stop("switched off");}
        // The menu closed. The owner's own close and a switch to another window both start a session that the owner has
        // switched ON; every other reason cancels the switch. Nothing starts without that switch.
        internal void MenuClosed(string reason,double now,string stamp)
        {
            Ended=false;
            bool own=reason=="user" || reason=="focus";
            if(own && Active && Paused){Snapshot();SaveHold.On=true;Paused=false;state=0;Note("menu closed, session goes on");}
            else if(own && Armed)Begin(now,stamp);
            else Arm(false);
        }
        // A window change is only recorded. It never stops a session.
        internal void Focus(bool focused){if(Active)Note(focused?"window back":"window left");}

        // Starts when the menu closes, after the menu has saved its own changes.
        internal void Begin(double now,string stamp)
        {
            if(!Armed || Active)return;
            Armed=false;
            try{Open(now,stamp);}
            catch(Exception e){Still=Held=SaveHold.On=Active=false;Apply();log("live tuning could not start "+e.Message);}
        }
        void Remove(string file){try{File.Delete(file);}catch(Exception e){log("live file "+e.Message);}}
        void Open(double now,string stamp)
        {
            folder=Path.Combine(root,"session-"+stamp);
            Directory.CreateDirectory(folder);
            File.Delete(In);File.Delete(StopFile);
            targets=resolve();
            Snapshot();steps.Clear();rows.Clear();Notes.Reset();
            Forget();shots=faults=opened=0;id="0";result="started";freed=double.NegativeInfinity;Paused=false;
            poll=state=sample=wait=clock=0;lastCommand=now;
            File.WriteAllText(Path.Combine(folder,"trace.csv"),traceHeader+"\n");
            File.WriteAllText(Path.Combine(folder,"start.txt"),Values()+readings());
            SaveHold.On=true;Active=true;
            Note("started");
            if(Still){Apply();Note("stay still ON by the owner");}
        }
        void Snapshot()
        {
            saved.Clear();
            foreach(var t in targets)
            {
                var r=t.Value.Read();
                saved[t.Key]=new Saved{Value=r.Value,Game=r.Applied=="Game"};
            }
        }
        internal void Tick(double now)
        {
            if(!Active)return;
            clock=now;
            try
            {
                if(now>=poll)
                {
                    poll=now+PollSeconds;
                    if(File.Exists(StopFile)){Stop("STOP file");Remove(StopFile);return;}
                    if(File.Exists(In))
                    {
                        string text=null;
                        if(new FileInfo(In).Length<=MaxBytes)text=File.ReadAllText(In);
                        File.Delete(In);
                        lastCommand=now;
                        Accept(text);
                        if(!Active)return;
                        state=0;
                    }
                    if(now-lastCommand>IdleSeconds){Stop("idle");return;}
                }
                if(veiled && now>=wait && (steps.Count==0 || steps.Peek()[0]!="shot"))Unveil();
                while(steps.Count>0 && now>=wait && Active)
                {
                    if(steps.Peek()[0]=="shot"){veiled=true;if(veil!=null && !veil(true))break;}
                    Run(steps.Dequeue(),now);
                }
                if(!Active)return;
                if(Held && !Busy)Release("done");
                if(Held && now>=holdEnd)Release("time limit");
                if(Still && agent && now-lastCommand>ContactSeconds){SetStill(false,true);Note("no contact with the agent");state=0;}
                if(testing && now-lastCommand>ContactSeconds){testing=false;Note("no contact with the agent, its test has no end");state=0;}
                Notes.Tick(now,Busy);
                if(now>=sample){sample=now+TraceSeconds;rows.Append(trace()).Append('\n');}
                if(now>=state){state=now+StateSeconds;WriteState();}
                faults=0;
            }
            catch(Exception e)
            {
                // A reader may hold a file for a moment. Persistent trouble ends the session.
                if(++faults<20 && e is IOException)return;
                log("live tuning fault "+e);Stop("fault");
            }
        }
        void Accept(string text)
        {
            var parsed=new List<string[]>();
            string next="?",error=null,session=null,from="AGENT";
            bool test=testing;bool? lt=null;
            if(text==null)error="command too large";
            else foreach(string raw in text.Split('\n'))
            {
                string line=raw.Trim();
                if(line.Length==0)continue;
                if(line.StartsWith("id=",StringComparison.Ordinal)){next=Name(line.Substring(3))?line.Substring(3):"?";continue;}
                if(line.StartsWith("session=",StringComparison.Ordinal)){session=line.Substring(8);if(session!=Path.GetFileName(folder)){error="other session";break;}continue;}
                if(line.StartsWith("from=",StringComparison.Ordinal)){from=line.Substring(5);if(!Name(from) || from.Length>16){error="bad sender";break;}continue;}
                if(line.StartsWith("lang=",StringComparison.Ordinal)){lt=line=="lang=lt";if(lt==false && line!="lang=en"){error="bad language";break;}continue;}
                var a=line.Split(new[]{' '},2);
                string arg=a.Length>1?a[1].Trim():"";
                error=Check(a[0],arg);
                if(error==null && session==null && Array.IndexOf(scoped,a[0])>=0)error="session missing";
                if(error==null && Paused && Array.IndexOf(measuring,a[0])>=0)error="menu open";
                if(error==null && a[0]=="test"){if(arg=="done" && !test)error="no test is running";test=arg=="begin";}
                if(error!=null)break;
                parsed.Add(new[]{a[0],arg});
                if(parsed.Count>MaxSteps){error="too many steps";break;}
            }
            id=next;
            if(error==null && parsed.Count==1 && parsed[0][0]=="stop"){Stop("stop command");return;}
            if(error==null && Busy)error="busy";
            if(error==null && parsed.Count==0)error="empty";
            if(error!=null){result="rejected: "+error;Note("command "+id+" "+result);return;}
            result="running";sender=from;if(lt.HasValue)Lithuanian=lt.Value;
            measures=parsed.Exists(p=>Array.IndexOf(measuring,p[0])>=0);
            foreach(var p in parsed)steps.Enqueue(p);
        }
        static readonly string[] scoped={"say","ask","got","clear","still","test"}, measuring={"set","hold","shot","restore","test"};
        // The whole command is checked before any step runs.
        string Check(string verb,string arg)
        {
            switch(verb)
            {
                case "set":
                    var a=arg.Split('=');
                    if(a.Length!=2 || !targets.TryGetValue(a[0],out var p))return "unknown parameter "+arg;
                    if(!int.TryParse(a[1],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out int v) || v<p.Min || v>p.Max)
                        return $"{a[0]} needs {p.Min}..{p.Max}";
                    return null;
                case "wait":
                    return Seconds(arg)>0?null:"wait needs 0..30 seconds";
                case "hold":
                    return HoldSeconds(arg)>0?null:"hold needs 0..120 seconds";
                case "shot": return !Name(arg)?"bad picture name":null;
                case "mark": return Name(arg)?null:"bad mark";
                case "say": return LiveNotes.CheckSay(arg);
                case "ask": return LiveNotes.CheckAsk(arg);
                case "got": return Notes.Unconfirmed(arg)?null:"no such answer";
                case "still": return arg=="0" || arg=="1"?null:"still needs 0 or 1";
                case "test": return arg=="begin" || arg=="done" || arg=="cancel"?null:"test needs begin, done or cancel";
                case "clear": case "restore": case "ping": case "stop": return arg.Length==0?null:verb+" takes no argument";
                default: return "unknown command "+verb;
            }
        }
        static double Seconds(string s)=>double.TryParse(s,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out double v) && v>0 && v<=30?v:0;
        static double HoldSeconds(string s)=>double.TryParse(s,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out double v) && v>0 && v<=MaxHold?v:0;
        static bool Name(string s)
        {
            if(s.Length==0 || s.Length>40)return false;
            foreach(char c in s)if(!(c>='a' && c<='z' || c>='A' && c<='Z' || c>='0' && c<='9' || c=='-' || c=='_'))return false;
            return true;
        }
        void Run(string[] step,double now)
        {
            string verb=step[0],arg=step[1];
            if(verb=="ask" || Array.IndexOf(measuring,verb)>=0)completed=double.NegativeInfinity;
            if(verb=="set")
            {
                var a=arg.Split('=');int v=int.Parse(a[1],CultureInfo.InvariantCulture);
                var p=targets[a[0]];
                p.Set(v);
                if(p.Read().Value!=v){steps.Clear();result="refused: "+arg+" (row disabled or unavailable)";Note(result);return;}
            }
            else if(verb=="wait")wait=now+Seconds(arg);
            else if(verb=="hold" || verb=="still" && arg=="1")
            {
                if(now<freed+OwnerPause){steps.Clear();result="refused: the owner has just released the lock";Note(result);return;}
                if(verb=="still"){if(!Still)SetStill(true,true);}
                else{holdEnd=now+HoldSeconds(arg);Held=true;Apply();}
            }
            else if(verb=="still")SetStill(false,true);
            else if(verb=="test"){testing=arg=="begin";if(arg=="done")completed=now;}
            else if(verb=="say")Notes.Say(arg,sender,now);
            else if(verb=="ask")Notes.Ask(arg,sender,now);
            else if(verb=="got")Notes.Confirm(now);
            else if(verb=="clear")Notes.Clear();
            else if(verb=="shot")
            {
                if(shots>=MaxShots){steps.Clear();result="refused: picture limit";return;}
                string name=Path.Combine(folder,(++shots).ToString("000",CultureInfo.InvariantCulture)+"-"+arg);
                File.WriteAllText(name+".txt",Values()+readings());
                shoot(name+".png");
                wait=now+ShotSettle; // the picture is taken at the end of this frame; later steps must not change it
            }
            else if(verb=="restore")Restore();
            else if(verb=="stop"){Stop("stop command");return;}
            Note(verb+(arg.Length>0?" "+arg:""));
            if(steps.Count==0)result="done";
        }
        void Restore()
        {
            foreach(var s in saved)
                try
                {
                    var p=targets[s.Key];var r=p.Read();
                    if(s.Value.Game){if(r.Applied!="Game")p.ResetOne();}
                    else if(r.Value!=s.Value.Value || r.Applied=="Game")p.Force(s.Value.Value);
                }
                catch(Exception e){log("live restore "+s.Key+" "+e.Message);}
        }
        internal void Stop(string reason)
        {
            Armed=false;
            bool was=Active;
            Active=Held=Still=false;Apply(); // first of all the player is free
            Notes.Clear();Forget();
            if(!was)return;
            Ended=true;
            steps.Clear();
            try{Unveil();}catch(Exception e){log("live card "+e.Message);}
            if(!Paused)Restore(); // with the menu open the values are the owner's own
            Paused=false;SaveHold.On=false;
            result="stopped: "+reason;
            try{Note(result);WriteState();}catch(Exception e){log("live stop "+e.Message);}
            log("live tuning stopped reason="+reason+" values restored");
        }
        string Values()
        {
            var b=new StringBuilder();
            foreach(var t in targets)
            {
                var r=t.Value.Read();
                b.Append(t.Key).Append('=').Append(r.Value.ToString(CultureInfo.InvariantCulture)).Append(" | ").Append(t.Value.Display(r.Value))
                    .Append(r.Supported?r.Enabled?"":" | disabled":" | unavailable").Append(saved.TryGetValue(t.Key,out var s) && s.Value!=r.Value?" | was "+s.Value:"").Append('\n');
            }
            return b.ToString();
        }
        void Note(string text)
        {
            rows.Append("# ").Append(text).Append('\n');
            log("live "+text);
        }
        void WriteState()
        {
            File.AppendAllText(Path.Combine(folder,"trace.csv"),rows.ToString());
            rows.Clear();
            string file=Path.Combine(root,"state.txt");
            File.WriteAllText(file+".tmp",$"active={(Active?1:0)}\nid={id}\nresult={(Active && Busy?"running":result)}\nsession={Path.GetFileName(folder)}\nshots={shots}\nheld={(Held?1:0)}\nstill={(Still?agent?"1|agent":"1|owner":"0")}\nlock={(Locked?LockedText:FreeText)}\npaused={(Paused?1:0)}\nopened={opened}\nphase={(Active?Phases[(int)Current(clock)]:"none")}\n"+Notes.State()+Values()+(Active?readings():"")+"end=1\n");
            if(File.Exists(file))File.Replace(file+".tmp",file,null);else File.Move(file+".tmp",file);
        }
    }
}
