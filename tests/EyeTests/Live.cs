using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PhoenixGlobalIllumination;

// 0.1.4 Live Tuning: Stay Still beside the measurement lock, messages, answers, the menu during a session, and pictures without the card.
static partial class EyeTests
{
    sealed class Rig
    {
        internal readonly string Dir;internal readonly LiveSession S;internal readonly List<string> Logs=new(),Shots=new();internal readonly List<bool> Locks=new();
        internal int Gi=80,Veil;internal bool Enabled=true,Locked,Veiled,ThrowOn,ThrowOff,NeedsFrames;internal double T=5000;int n;
        internal Rig(string dir)
        {
            Dir=dir;Directory.CreateDirectory(dir);
            var map=new Dictionary<string,Parameter>{["gi.intensity"]=new("GI Intensity",()=>new Reading(true,Enabled,Gi,""),v=>Gi=v,"",0,80)};
            S=new LiveSession(dir,()=>map,f=>Shots.Add(Path.GetFileNameWithoutExtension(f)+"|"+Gi+"|"+(Veiled || !S_Shown?"clean":"CARD")),()=>"frame=1\n","t",()=>"1",Logs.Add,
                on=>{Locks.Add(on);if(on?ThrowOn:ThrowOff)throw new Exception("rules");Locked=on;},
                on=>{Veiled=on;if(!on){Veil=0;return true;}return !NeedsFrames || ++Veil>3;});
        }
        bool S_Shown=>S!=null && S.Active; // 0.1.5: the strip is there during the whole session
        internal void Go(double seconds){for(double e=T+seconds;T<e;)S.Tick(T+=1/60.0);}
        internal void Raw(string text)=>File.WriteAllText(Path.Combine(Dir,"command.txt"),"id="+(++n)+"\n"+text);
        internal string Send(string text,double seconds=.4){Raw("session="+Path.GetFileName(S.Folder)+"\nfrom=CLAUDE\n"+text);Go(seconds);return Get("result");}
        internal string Get(string key)=>File.ReadAllLines(Path.Combine(Dir,"state.txt")).First(l=>l.StartsWith(key+"=")).Substring(key.Length+1);
        internal void Start(){if(S.Active)S.Stop("test");S.Arm(true);S.MenuClosed("user",T,"n"+(++n));Go(.6);}
    }
    static void Live014(string root)
    {
        Console.WriteLine("--- 3b. Stay Still, Live Message, Live Response");
        var r=new Rig(Path.Combine(root,"still"));var s=r.S;
        // Stay Still: never without a session.
        s.SetStill(true,r.T);Check(!s.Still && !r.Locked,"Stay Still is refused without Live Tuning");
        s.Arm(true);s.SetStill(true,r.T);Check(s.Still && !s.Locked && !r.Locked,"chosen before the session starts: nothing is locked yet");
        s.MenuClosed("user",r.T,"a");Check(s.Active && s.Locked && r.Locked && s.Folder!=null,"it locks in the call that closes the menu, so closing cannot turn the camera");
        r.Go(1);Check(r.Get("still")=="1|owner" && r.Get("lock")=="Camera & Movement Locked","the state names the owner's lock",r.Get("still"));
        s.SetStill(false,r.T);r.Go(.6);Check(!s.Locked && !r.Locked && r.Get("lock")=="Movement Allowed" && r.Get("still")=="0","owner OFF");
        r.T+=11;
        Check(r.Send("still 1")=="done" && s.Locked && r.Get("still")=="1|agent","agent ON");Check(r.Send("still 0")=="done" && !r.Locked,"agent OFF");
        s.Arm(false);s.Arm(true);s.SetStill(true,r.T);s.Arm(false);s.Arm(true);s.MenuClosed("user",r.T,"b");Check(s.Active && !s.Still && !r.Locked,"switching Live Tuning OFF forgets a chosen lock");
        s.Stop("x");s.Arm(true);s.SetStill(true,r.T);s.MenuClosed("input ownership",r.T,"c");Check(!s.Active && !s.Still && !r.Locked,"a cancelled start forgets it too");

        // Manual and automatic lock together.
        r.Start();r.Locks.Clear();
        r.Send("still 1");r.Send("hold 20\nwait 1\nset gi.intensity=20",.6);bool both=s.Held && s.Still;r.Go(1.5);
        Check(both && !s.Held && s.Still && r.Locked && r.Locks.SequenceEqual(new[]{true}) && r.Get("held")=="0","the end of a measurement releases only its own lock");
        r.Send("still 0");Check(!r.Locked && r.Locks.SequenceEqual(new[]{true,false}),"then OFF frees the player");
        r.Send("hold 20\nstill 1\nwait 1",.6);r.Go(1.5);Check(!s.Held && r.Locked,"Stay Still switched on inside a measurement stays after it");
        r.Send("hold 20\nstill 0\nwait 1",.6);Check(r.Locked && s.Held && !s.Still,"Stay Still OFF does not cut a running measurement lock");r.Go(1.5);Check(!r.Locked,"it ends with the measurement");

        // The owner releases during a measurement.
        r.Gi=80;r.Send("still 1");r.Send("hold 60\nset gi.intensity=10\nwait 20\nshot late",.6);int shots=r.Shots.Count;
        Check(s.Free(r.T) && !r.Locked && !s.Still && !s.Held,"one owner release opens both locks at once");r.Go(.6);
        Check(r.Get("result").StartsWith("interrupted: ") && r.Gi==80 && s.Active,"the measurement is marked interrupted, starting values are back, the session goes on",r.Get("result"));
        r.Go(21);Check(r.Shots.Count==shots,"its later steps never run");
        r.Send("ping");s.SetStill(true,r.T);s.Free(r.T);Check(r.Send("still 1").StartsWith("refused") && !r.Locked && r.Send("hold 5\nwait 1").StartsWith("refused") && !r.Locked,"the agent cannot lock again at once",r.Get("result"));
        s.SetStill(true,r.T);Check(r.Send("hold 5\nwait 1")=="running" && s.Held,"unless the owner switches Stay Still on");r.Go(2);s.Free(r.T);
        r.Go(LiveSession.OwnerPause);Check(r.Send("still 1")=="done" && r.Locked,"later it can");
        Check(!new Rig(Path.Combine(root,"f")).S.Free(1),"a release without a lock does nothing");

        // Lost contact.
        r.Go(LiveSession.ContactSeconds+1);Check(!r.Locked && s.Active,"no command for 120 s: the agent's lock opens");
        s.SetStill(true,r.T);r.Go(LiveSession.ContactSeconds+1);Check(r.Locked,"the owner's own lock stays");r.T+=LiveSession.IdleSeconds;r.Go(.1);Check(!r.Locked && !s.Active,"until the session itself times out");

        // Every end of a session.
        var ends=new (string name,Action end)[]{("Live Tuning OFF or mod OFF",()=>s.Arm(false)),("world exit",()=>s.Stop("game/camera gate")),("unload",()=>s.Stop("shutdown")),("menu key without a menu",()=>s.Stop("menu key")),
            ("STOP file",()=>{File.WriteAllText(Path.Combine(r.Dir,"STOP"),"");r.Go(.3);}),("stop command",()=>{r.Raw("stop");r.Go(.3);}),("idle",()=>{r.T+=601;r.Go(.1);}),("menu closed for another reason",()=>{s.MenuOpened(r.T);s.MenuClosed("panel detached",r.T,"x");})};
        foreach(var (name,end) in ends)
        {
            r.Start();r.Gi=80;s.SetStill(true,r.T);r.Send("ask 60|Ar pasiruošei?|Taip|Ne");r.Send("hold 60\nset gi.intensity=5\nwait 30");int id=s.Notes.Request;
            bool on=r.Locked && s.Held && s.Notes.Visible && id>0;end();
            Check(on && !s.Active && !r.Locked && !s.Still && !s.Held && !s.Notes.Visible && s.Notes.Status==LiveNotes.Reply.Cancelled && r.Get("request")==id+"|cancelled" && r.Get("answer")=="none" && r.Get("lock")=="Movement Allowed" && !s.Answer(id,1,r.T) && r.Gi==80 && !SaveHold.On,"all locks, messages and requests end with: "+name);
        }
        // Errors.
        var x=new Rig(Path.Combine(root,"e1")){ThrowOn=true};x.Start();x.Send("still 1");Check(!x.S.Active && !x.S.Locked && !SaveHold.On,"an error while locking ends the session, nothing stays locked");
        x=new Rig(Path.Combine(root,"e2")){ThrowOn=true};x.Start();x.S.SetStill(true,x.T);Check(!x.S.Active && !x.S.Locked,"the same from the menu row");
        x=new Rig(Path.Combine(root,"e3")){ThrowOff=true};x.Start();x.S.SetStill(true,x.T);x.S.Stop("end");Check(!x.S.Active && !x.S.Locked && !SaveHold.On,"an error while releasing never stops the end of a session");

        // The menu during a session.
        r.Start();r.Gi=80;r.Send("set gi.intensity=30");s.SetStill(true,r.T);r.Send("wait 20\nset gi.intensity=40");
        s.MenuOpened(r.T);Check(s.Active && s.Paused && r.Gi==80 && !SaveHold.On && r.Locked,"opening the menu: starting values and settings files are the owner's again, Stay Still stays on");
        r.Go(.6);Check(r.Get("result").StartsWith("interrupted: ") && r.Get("paused")=="1","a running command is interrupted",r.Get("result"));
        foreach(var bad in new[]{"set gi.intensity=5","shot a","hold 5\nwait 1","restore","say info|Labas\nset gi.intensity=5"})Check(r.Send(bad)=="rejected: menu open" && r.Gi==80 && !s.Held,"with the menu open nothing is measured or changed: "+bad.Replace("\n"," / "));
        Check(r.Send("say info|Uždaryk meniu.")=="done" && s.Notes.Visible && r.Send("still 0")=="done" && !r.Locked && r.Send("still 1")=="done","messages and Stay Still work with the menu open");
        r.Gi=55;s.MenuClosed("user",r.T,"other");Check(s.Active && !s.Paused && SaveHold.On && r.Locked && Path.GetFileName(s.Folder)!="session-other","closing it continues the same session, still locked");
        r.Send("set gi.intensity=7");s.Stop("menu key");Check(r.Gi==55,"the owner's own change in the menu is the new starting value",r.Gi.ToString());
        r.Start();s.MenuOpened(r.T);r.Gi=33;s.Arm(false);Check(r.Gi==33 && !s.Active,"ending the session from the menu keeps what the owner has just set");
        r.Start();s.MenuOpened(r.T);File.WriteAllText(Path.Combine(r.Dir,"STOP"),"");r.Go(.3);Check(!s.Active && !s.Paused,"STOP works with the menu open");s.MenuClosed("user",r.T,"y");Check(!s.Active,"and nothing restarts when it closes");
        s.MenuOpened(r.T);Check(!s.Paused,"opening the menu without a session changes nothing");

        // Messages.
        r=new Rig(Path.Combine(root,"note"));s=r.S;var m=s.Notes;
        s.Arm(true);r.Raw("say info|Labas");r.Go(1);Check(!m.Visible,"no message without a running session");s.MenuClosed("user",r.T,"m");r.Go(.6);Check(!m.Visible,"an older command is dropped at the start");
        foreach(var (k,kind) in new[]{("info",LiveNotes.Kind.Info),("action",LiveNotes.Kind.Action),("success",LiveNotes.Kind.Success),("critical",LiveNotes.Kind.Critical)})
        {int v=m.Version;Check(r.Send("say "+k+"|Vykdomas apšvietimo testas.")=="done" && m.Visible && m.Type==kind && m.Text=="Vykdomas apšvietimo testas." && m.Sender=="CLAUDE" && m.Options.Length==0 && m.Version!=v && r.Get("message")==m.Id+"|"+k,"message: "+k);}
        foreach(var text in new[]{"Palauk kitos užduoties.","Prašau sustoti ir nejudinti kameros.","Pavaikščiok iš bazės į urvą ir atgal.","Gali laisvai judėti.","Surask kitą šviesos šaltinį.","Visi testai baigti. Gali išjungti žaidimą.","ĄČĘĖĮŠŲŪŽ ąčęėįšųūž „taip“ – 50 %, 4 m."})
            {bool ok=r.Send("say action|"+text)=="done" && m.Text==text;if(ok)pass++;else Check(false,"Lithuanian text: "+text,r.Get("result"));}
        r.Send("say info|Trumpa");r.Go(LiveNotes.InfoSeconds+.5);Check(!m.Visible,"information disappears by itself");
        r.Send("say info|Vykdomas testas\nwait 25");r.Go(20);Check(m.Visible,"but not while its command still runs");r.Go(8);Check(!m.Visible,"it goes afterwards");
        r.Send("say success|Baigta");r.Go(LiveNotes.InfoSeconds+5);Check(m.Visible,"a completion message stays longer");r.Go(LiveNotes.SuccessSeconds);Check(!m.Visible,"and ends");
        foreach(var k in new[]{"action","critical"}){r.Send("say "+k+"|Palauk");r.Go(100);Check(m.Visible,k+": stays until it is closed or replaced");}
        int old=m.Id;r.Send("say info|Nauja");Check(m.Id==old+1 && m.Text=="Nauja","a new message replaces the old one");Check(!s.Dismiss(old,r.T) && m.Visible && s.Dismiss(m.Id,r.T) && !m.Visible,"the owner closes the shown message only");
        r.Send("say action|A");Check(r.Send("clear")=="done" && !m.Visible,"clear");
        int seen=m.Version;r.Go(5);Check(m.Version==seen,"nothing changes for the card while nothing happens");
        int refused=pass;foreach(var bad in new[]{"say","say info","say info|","say info|   ","say blue|x","say info|a|b","say info|<b>x</b>","say info|a\\n","say info|a\tb","say info|"+new string('x',161),"say info|\u0001","say info|\U0001F600","say info|{0}",
            "ask 60|Ar?","ask 60|Ar?|","ask 9|Ar?|Taip","ask 601|Ar?|Taip","ask x|Ar?|Taip","ask 60||Taip","ask 60|Ar?|Taip|Taip","ask 60|Ar?|a|b|c|d","ask 60|Ar?|"+new string('x',21),"ask 60|Ar?|<i>","got","got x","got 99","clear all","still","still 2","still on"})
        {int v=m.Version;bool ok=r.Send(bad).StartsWith("rejected") && !m.Visible && m.Version==v && !r.Locked;if(ok)pass++;else Check(false,"refused: "+bad.Substring(0,Math.Min(30,bad.Length)),r.Get("result"));}
        Console.WriteLine($"PASS {pass-refused} invalid message, question and lock commands rejected");
        r.Raw("session=session-old\nsay info|Labas");r.Go(.4);Check(r.Get("result")=="rejected: other session" && !m.Visible,"a command of another session is refused");
        r.Raw("say info|Labas");r.Go(.4);Check(r.Get("result")=="rejected: session missing" && !m.Visible,"new commands must name their session");
        r.Raw("session="+Path.GetFileName(s.Folder)+"\nfrom=<b>X\nsay info|Labas");r.Go(.4);Check(r.Get("result").StartsWith("rejected") && !m.Visible,"a bad sender name is refused");
        r.Raw("session="+Path.GetFileName(s.Folder)+"\nsay info|Labas");r.Go(.4);Check(m.Visible && m.Sender=="AGENT","no name: AGENT");

        // Answers.
        string Ask(string what="Ar pasiruošei?|Pasiruošęs|Dar ne",int time=60){r.Send("ask "+time+"|"+what);return r.Get("request");}
        Check(Ask()==m.Request+"|pending" && m.Type==LiveNotes.Kind.Action && m.Options.SequenceEqual(new[]{"Pasiruošęs","Dar ne"}) && r.Get("answer")=="none","a question is pending, no answer yet",r.Get("request"));
        int q=m.Request;r.Go(1);
        Check(!s.Answer(q-1,1,r.T) && !s.Answer(q+1,1,r.T) && !s.Answer(q,0,r.T) && !s.Answer(q,3,r.T) && m.Status==LiveNotes.Reply.Pending,"unrelated and impossible answers are refused");
        Check(s.Answer(q,2,r.T) && !s.Answer(q,1,r.T) && !s.Answer(q,2,r.T),"one answer, a second one is refused");r.Go(.6);
        Check(r.Get("request")==q+"|answered" && r.Get("answer")==q+"|2|Dar ne" && m.Visible && !m.Received,"the agent reads the real choice",r.Get("answer"));
        Check(r.Send("got "+q)=="done" && m.Received && m.Visible,"the card shows that the answer has arrived");Check(r.Send("got "+q).StartsWith("rejected"),"it is confirmed once");r.Go(LiveNotes.EchoSeconds+1);
        Check(!m.Visible && r.Get("answer")==q+"|2|Dar ne","the card goes, the answer can still be read");
        Ask();q=m.Request;Check(r.Get("answer")=="none","a new question has no old answer");
        double asked=r.T;r.Send("ask 60|Kita?|Taip|Ne",.1);while(m.Request==q)r.Go(.05);Check(!s.Answer(m.Request,1,r.T) && m.Status==LiveNotes.Reply.Pending,"a key pressed while the question appears does not answer it");
        r.Go(.6);Check(s.Answer(m.Request,1,r.T),"half a second later it does");
        Ask("Ar?|Taip|Ne",10);q=m.Request;r.Go(11);Check(r.Get("request")==q+"|expired" && r.Get("answer")=="none" && !m.Visible && !s.Answer(q,1,r.T),"a timeout is no answer, and a late one is refused");
        Ask("Ar?|Taip|Ne",10);q=m.Request;Check(!s.Answer(q,1,r.T+20) && m.Status!=LiveNotes.Reply.Answered,"also in the frame before the timer runs");
        Ask();q=m.Request;r.Go(1);s.Dismiss(m.Id,r.T);r.Go(.6);Check(r.Get("request")==q+"|dismissed" && r.Get("answer")=="none" && !s.Answer(q,1,r.T),"closing the card is no answer");
        Ask();q=m.Request;r.Send("say info|Kita");Check(r.Get("request")==q+"|replaced" && r.Get("answer")=="none" && !s.Answer(q,1,r.T),"a replaced question cannot be answered");
        Ask();q=m.Request;r.Send("clear");Check(r.Get("request")==q+"|cancelled" && !s.Answer(q,1,r.T),"nor a cancelled one");
        Ask("Baigta?|Baigta");r.Go(1);Check(s.Answer(m.Request,1,r.T) && m.Options.Length==1,"one option is enough");
        Ask();q=m.Request;s.MenuOpened(r.T);r.Go(1);Check(m.Visible && s.Answer(q,1,r.T),"a question can be answered with the menu open");s.MenuClosed("user",r.T,"z");
        Ask("Ar?|Taip",600);r.Go(590);r.Go(5);Check(s.Answer(m.Request,1,r.T),"answered after 9.9 minutes");r.Go(30);Check(s.Active,"an answer is a sign of life: the session does not time out behind it");
        Ask();q=m.Request;s.Stop("menu key");r.Start();Check(!s.Answer(q,1,r.T) && s.Notes.Request==0 && r.Get("request")=="none","an answer to a question of an earlier session is refused");
        // The closing message.
        Check(r.Send("say success|Visi testai baigti. Gali išjungti žaidimą.\nwait 10\nstop")=="running","completion message, then the end");r.Go(9);Check(s.Active && m.Visible,"readable for 10 s");r.Go(1.5);Check(!s.Active && !m.Visible && r.Get("result")=="stopped: stop command","then a safe shutdown");

        // Pictures without the card.
        r=new Rig(Path.Combine(root,"veil")){NeedsFrames=true};s=r.S;r.Start();
        r.Send("say info|Vykdomas testas\nhold 20\nshot a\nset gi.intensity=10\nwait 1\nshot b\nwait 1",.45);bool hidden=r.Veiled;r.Go(.6);bool back=!r.Veiled && s.Notes.Visible;r.Go(3);
        Check(r.Shots.SequenceEqual(new[]{"001-a|80|clean","002-b|10|clean"}) && hidden && back && !r.Veiled,"the card leaves before each picture and comes back after it",string.Join(" ",r.Shots));
        r.NeedsFrames=false;r.Send("say info|Testas\nshot c\nshot d");r.Go(2);Check(r.Shots.Count==4 && r.Shots.All(p=>p.EndsWith("clean")) && !r.Veiled,"two pictures in a row");
        r.NeedsFrames=true;r.Send("shot e\nwait 5",.25);s.Free(r.T);s.SetStill(true,r.T);r.Send("ping");s.Stop("x");Check(!r.Veiled,"a session that ends in the middle of a picture leaves nothing hidden");
        r.Start();r.Raw("session="+Path.GetFileName(s.Folder)+"\nhold 9\nshot f\nwait 3");while(!s.Held && r.T<1e9)s.Tick(r.T+=1/60.0);s.Free(r.T);r.Go(1);Check(!r.Veiled && r.Get("result").StartsWith("interrupted"),"nor an interrupted one");s.Stop("end");

        // What the mod reports about itself without a session.
        string f=Path.Combine(root,"mod.txt");var st=new LiveStatus(f,"0.1.4-d1","abc",42,r.Logs.Add);
        Check(!File.Exists(f),"no status file before the first report");st.Report("loading",true,"off");string one=File.ReadAllText(f);File.Delete(f);st.Report("loading",true,"off");Check(!File.Exists(f) && one.Contains("version=0.1.4-d1\n") && one.Contains("build=abc\n") && one.Contains("pid=42\n") && one.Contains("world=loading\n") && one.EndsWith("end=1\n"),"written on a change only");
        st.Report("ready",true,"active");Check(File.ReadAllText(f).Contains("world=ready\n") && File.ReadAllText(f).Contains("live=active\n") && File.ReadAllText(f).Contains("enabled=1\n"),"world and session state");
        Directory.CreateDirectory(Path.Combine(root,"dir.txt"));var broken=new LiveStatus(Path.Combine(root,"dir.txt"),"1","a",1,r.Logs.Add);bool calm=true;try{broken.Report("ready",true,"off");broken.Report("menu",true,"off");}catch{calm=false;}Check(calm,"a file error is harmless");
    }
    // 0.1.5 the word on the strip above the hotbar: what the session really does, never more.
    static void Live015(string root)
    {
        Console.WriteLine("--- 3c. Live Tuning status");
        const string Active="LIVE ACTIVE",Paused="LIVE PAUSED",Waiting="WAITING FOR OWNER",Running="TEST RUNNING",Still="STAY STILL",Completed="TEST COMPLETED";
        var r=new Rig(root);var s=r.S;string Word(){r.Go(.6);return r.Get("phase");}
        Check(LiveSession.Phases.SequenceEqual(new[]{Active,Paused,Waiting,Running,Still,Completed}) && Enum.GetValues<LiveSession.Phase>().Length==6,"six words, no number and no percentage",string.Join(", ",LiveSession.Phases));
        r.Start();Check(Word()==Active,"a session without a task");
        r.Send("say info|Labas");Check(Word()==Active,"information asks for nothing");
        r.Send("say action|Palauk kitos užduoties.");Check(Word()==Waiting,"a message that asks for something");
        s.Dismiss(s.Notes.Id,r.T);Check(Word()==Active,"closed by the owner");
        r.Send("say critical|Svarbu");Check(Word()==Active,"a warning is not a task");r.Send("clear");
        r.Send("ask 60|Ar pasiruošei?|Taip|Ne");bool asked=Word()==Waiting;s.Answer(s.Notes.Request,1,r.T);
        Check(asked && s.Notes.Visible && s.Current(r.T)==LiveSession.Phase.Active,"a question waits until its answer, not until its card goes");
        r.Send("ask 10|Ar?|Taip");r.Go(11);Check(Word()==Active,"nor after its time");
        // Locks and measurements.
        r.Send("still 1");Check(Word()==Still,"the agent's Stay Still");
        r.Send("hold 9\nwait 2");bool run=Word()==Running;r.Go(2);Check(run && Word()==Still,"a measurement inside it, then Stay Still again");
        r.Send("still 0");s.SetStill(true,r.T);Check(Word()==Still,"the owner's Stay Still");s.Free(r.T);Check(Word()==Active,"NUM 0");r.T+=11;
        r.Send("wait 3");Check(Word()==Active,"waiting alone is not a test");r.Go(3);
        r.Send("set gi.intensity=10\nwait 2");run=Word()==Running;r.Go(2);Check(run && Word()==Active,"a changed setting under test, until its command ends");
        r.Send("shot a\nwait 1",.5);run=s.Current(r.T)==LiveSession.Phase.Running;r.Go(1.5);Check(run && Word()==Active,"a picture");
        r.Send("say info|x\nset gi.intensity=99");Check(s.Current(r.T)==LiveSession.Phase.Active,"a rejected command runs nothing");
        // A test of several commands.
        Check(r.Send("test done")=="rejected: no test is running" && Word()==Active,"a test that has not begun cannot be completed");
        Check(r.Send("test begin")=="done" && Word()==Running,"test begin");r.Send("say info|Pavaikščiok");r.Go(20);Check(Word()==Running,"it goes on between commands");
        r.Send("ask 60|Ar matai?|Taip|Ne");asked=Word()==Waiting;s.Answer(s.Notes.Request,2,r.T);Check(asked && Word()==Running,"a question inside a test");
        Check(r.Send("test done")=="done" && Word()==Completed,"test done");r.Go(LiveSession.CompletedSeconds);Check(Word()==Active,"it is said for 10 s");
        r.Send("test begin");r.Send("test cancel");Check(Word()==Active && r.Send("test done").StartsWith("rejected"),"a cancelled test is never completed");
        r.Send("test begin");r.Send("test done");r.Send("set gi.intensity=20\nwait 1");r.Go(1.5);Check(Word()==Active,"a new measurement ends the old completion");
        Check(r.Send("test begin\nset gi.intensity=30\nwait 1\ntest done",.5)=="running" && s.Current(r.T)==LiveSession.Phase.Running,"in one command");r.Go(1);Check(Word()==Completed,"and its end");
        // Interrupted tests.
        r.Send("test begin");s.SetStill(true,r.T);s.Free(r.T);Check(Word()==Active && r.Get("result").StartsWith("interrupted") && r.Send("test done").StartsWith("rejected"),"released by the owner: not running, not completed",r.Get("result"));
        r.Send("test begin");s.MenuOpened(r.T);Check(Word()==Paused && r.Get("result").StartsWith("interrupted") && r.Send("test begin")=="rejected: menu open" && r.Send("test done")=="rejected: menu open","menu opened: the same, and no test starts there");
        r.Send("ask 60|Ar?|Taip");Check(Word()==Waiting,"a question with the menu open");r.Send("clear");s.MenuClosed("user",r.T,"m");Check(Word()==Active && r.Send("test done").StartsWith("rejected"),"menu closed: the session goes on, the test does not");
        r.Send("test begin");r.Go(LiveSession.ContactSeconds+1);Check(Word()==Active && r.Send("test done").StartsWith("rejected"),"no command for 120 s: the test has no end, so it is not completed");
        foreach(var bad in new[]{"test","test on","test done now","test 50"})Check(r.Send(bad).StartsWith("rejected"),"refused: "+bad);
        r.Raw("test begin");r.Go(.4);Check(r.Get("result")=="rejected: session missing","a test must name its session");
        // The end of the session.
        r.Send("test begin");r.Send("test done");s.Stop("menu key");Check(r.Get("phase")=="none" && r.Get("active")=="0","no word without a session");
        s.Arm(true);s.MenuClosed("user",r.T,"again");r.Go(.1);Check(r.Get("phase")==Active,"a new session does not repeat the old completion");
        r.Send("test begin");File.WriteAllText(Path.Combine(r.Dir,"STOP"),"");r.Go(.3);Check(!s.Active && r.Get("phase")=="none","STOP during a test");r.Start();Check(Word()==Active,"and it is forgotten");
        // The language of the fixed words beside a message.
        Check(!s.Lithuanian && r.Send("lang=lt\nsay info|Labas")=="done" && s.Lithuanian && r.Send("ping")=="done" && s.Lithuanian,"the agent names the language of its texts once");
        Check(r.Send("lang=de\nsay info|x")=="rejected: bad language" && s.Lithuanian && s.Notes.Text=="Labas" && r.Send("lang=en\nping")=="done" && !s.Lithuanian,"only two languages exist");
        r.Send("lang=lt\nping");s.Stop("x");r.Start();Check(!s.Lithuanian,"a new session starts without one");
        // The game ends without any shutdown while everything is on. The next start finds only files, and believes none of them.
        r.Send("test begin");r.Send("ask 600|Ar?|Taip|Ne");r.Send("still 1");bool busy=r.Get("active")=="1" && r.Get("phase")==Waiting && r.Get("still")=="1|agent" && r.Get("request").EndsWith("|pending");
        r.Raw("session="+Path.GetFileName(s.Folder)+"\nstill 1\nhold 60\nwait 9");SaveHold.On=false; // a new process
        var next=new Rig(root);next.Go(2);Check(busy && !next.S.Active && !next.S.Armed && !next.S.Still && !next.Locked && !next.S.Notes.Visible && next.Locks.Count==0,"after a crash the next start has no session, no lock and no question, and runs nothing from the old files");
        next.S.Arm(true);next.S.MenuClosed("user",next.T,"new");next.Go(1);Check(next.S.Active && !next.Locked && next.S.Notes.Request==0 && next.Get("phase")==Active && next.Get("request")=="none" && next.Get("still")=="0" && next.Locks.Count==0,"nor does its next session");
        next.S.Stop("end");s.Stop("end");
    }
}
