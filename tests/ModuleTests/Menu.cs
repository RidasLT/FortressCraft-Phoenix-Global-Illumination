using System;
using System.IO;
using PhoenixGlobalIllumination;
using PhoenixUltraGI;
using UnityEngine;
using Do=PhoenixGlobalIllumination.MenuLife.Do;

// 0.1.1 menu lifetime and memory, window size, and the "Mod Enabled" switch with the real GI settings module.
partial class Check{
 static void Menu(){
  // focused, paused, owner, free, gameplay, held
  var m=new MenuLife();m.Opened();double t=0;
  Do N(bool focused,bool paused,bool owner,bool free,bool gameplay,bool held=false)=>m.Next(focused,paused,owner,free,gameplay,held,t+=1/60.0);
  Must(N(true,false,true,false,false)==Do.Run);
  // Alt-tab: visible without input, the game pauses after 0.5 s, the owner comes back and leaves the pause screen.
  for(int i=0;i<30;i++)Must(N(false,false,true,false,false)==Do.Idle);
  Must(N(false,true,true,false,false)==Do.Suspend && m.Suspended);
  for(int i=0;i<600;i++)Must(N(false,true,false,true,false)==Do.Idle);
  for(int i=0;i<60;i++)Must(N(true,true,false,true,false)==Do.Idle);
  Must(N(true,false,false,true,false,true)==Do.Idle);           // the key or button that closed the pause screen is still down
  Must(N(true,false,false,true,true,true)==Do.Resume && !m.Suspended);
  Must(N(true,false,true,false,false,true)==Do.Idle);           // that click presses nothing
  Must(N(true,false,true,false,false)==Do.Idle);
  Must(N(true,false,true,false,false)==Do.Run);
  // A short focus loss without a pause: the click that brings the window back presses nothing either.
  Must(N(false,false,true,false,false)==Do.Idle);
  Must(N(true,false,true,false,false,true)==Do.Idle && N(true,false,true,false,false)==Do.Idle && N(true,false,true,false,false)==Do.Run);
  // Minutes away, many times: never closed.
  for(int k=0;k<200;k++){
   Must(N(false,false,true,false,false)==Do.Idle);Must(N(false,true,true,false,false)==Do.Suspend);t+=60;
   Must(N(true,false,false,true,true)==Do.Resume);Must(N(true,false,true,false,false)==Do.Idle);Must(N(true,false,true,false,false)==Do.Run);
  }
  // Another text field owns the keyboard: the menu waits for it.
  Must(N(true,false,false,false,false)==Do.Suspend);for(int i=0;i<100;i++)Must(N(true,false,false,false,false)==Do.Idle);
  Must(N(true,false,false,true,true)==Do.Resume);
  // Something that takes the input every frame ends the menu instead of flickering for ever.
  m.Opened();bool closed=false;for(int i=0;i<60 && !closed;i++){var d=N(true,false,false,false,false);if(d==Do.Close)closed=true;else N(true,false,false,true,true);}
  Must(closed);
  // Camera missing for a moment.
  m.Opened();m.Aside();Must(m.Suspended && N(true,false,false,true,true)==Do.Resume);
  Walking();
  // Memory per page.
  MenuState.Clear();Must(MenuState.Category==0 && !MenuState.Sharing && MenuState.Scroll("A")==0);
  MenuState.Keep("A",4);MenuState.Keep("B",1);Must(MenuState.Scroll("A")==4 && MenuState.Scroll("B")==1 && MenuState.Scroll("C")==0);MenuState.Clear();
  // Window size: fits every screen, no text below 10.5 real pixels at 1080 lines and above.
  foreach(var (w,h) in new[]{(1920,1080),(2560,1440),(3840,2160),(3440,1440),(5120,1440),(1920,1200)}){
   float z=Layout.Zoom(w,h);
   Must(z*Layout.Width<=w-15.9f && z*Layout.Height<=h-15.9f && z*Layout.Small>=10.5f && z*Layout.Main>=12);
   Console.WriteLine($"menu {w}x{h}: scale {z:0.000}, {z*Layout.Width:0}x{z*Layout.Height:0} px = {100*z*Layout.Width/w:0} % x {100*z*Layout.Height/h:0} %, text {z*Layout.Main:0.0} / {z*Layout.Small:0.0} px");
  }
  foreach(var (w,h) in new[]{(1280,720),(1024,768),(800,600)}){float z=Layout.Zoom(w,h);Must(z>.3f && z*Layout.Width<=w && z*Layout.Height<=h);}
  // Columns: no element of a row, the header, the tabs or the footer overlaps the next one.
  int inner=Layout.RowWidth-Layout.Indent-Layout.Edge;
  Must(Layout.Name+Layout.Track+Layout.Value+6+Layout.Undo<=inner);
  Must(Layout.Name+Layout.Applied+Layout.Cycle+6+Layout.Undo<=inner);
  Must(Layout.Name+Layout.Info<=inner && Layout.Heading<=inner && Layout.WideName+Layout.WideApplied<=inner);
  Must(Layout.ButtonName+Layout.ButtonApplied+Layout.Button<=inner);
  Must(Layout.Grip+Layout.Brand+Layout.Product+Layout.ModName+Layout.ModChip+10+Layout.Close<=Layout.Body);
  Must(3*Layout.Tab+2*Layout.TabGap<=Layout.Body && Layout.Share+12+Layout.Key+Layout.Defaults<=Layout.Body);
  Must(Layout.RowWidth+Layout.RailGap+Layout.Rail==Layout.Body && Layout.Row*Layout.Rows+Layout.Fixed==Layout.Height);
 }

 // 0.1.3: the right button lets the player walk with the menu open, and brings the mouse back.
 static void Walking(){
  var m=new MenuLife();m.Opened();double t=0;
  Do N(bool owner,bool held=false,bool right=false,bool left=false,bool focused=true,bool paused=false,bool free=false)=>m.Next(focused,paused,owner,free || !owner,!owner,held,t+=1/60.0,right,left);
  Must(N(true)==Do.Run && !m.Walking);
  Must(N(true,true,true)==Do.Idle);for(int i=0;i<30;i++)Must(N(true,true)==Do.Idle && !m.Walking); // button down: nothing can be pressed
  Must(N(true)==Do.Walk && m.Walking);
  for(int i=0;i<600;i++)Must(N(false,i%7==0)==Do.Walk);                                            // clicks of the player change nothing
  Must(N(false,true,true)==Do.Walk && N(false,true)==Do.Walk && N(false)==Do.Back && !m.Walking && N(true)==Do.Run);
  // Dragging a slider: the right button is ignored, also after the left one is released.
  Must(N(true,true,false,true)==Do.Run && N(true,true,true,true)==Do.Run && N(true,true,false,true)==Do.Run && N(true)==Do.Run && !m.Walking);
  // Focus loss, pause screen, another text field: the menu steps aside and comes back with the mouse.
  foreach(int why in new[]{0,1,2}){
   Must(N(true,true,true)==Do.Idle && N(true)==Do.Walk);
   Must(m.Next(why!=0,why==1,false,why!=2,why==0,false,t+=1)==Do.Suspend && m.Suspended && !m.Walking);
   Must(m.Next(true,false,false,true,true,false,t+=1)==Do.Resume && N(true)==Do.Idle && N(true)==Do.Run);
  }
  // A focus loss between press and release does not start walking afterwards.
  Must(N(true,true,true)==Do.Idle && N(true,false,false,false,false)==Do.Idle && N(true)==Do.Idle && N(true)==Do.Run && !m.Walking);
  // The camera is missing for a moment, or the menu opens again.
  Must(N(true,true,true)==Do.Idle && N(true)==Do.Walk);m.Aside();Must(!m.Walking && m.Suspended);m.Opened();Must(!m.Walking && !m.Suspended && N(true)==Do.Run);
 }

 static void Master(){
  var dir=Directory.CreateTempSubdirectory();var log=new System.Collections.Generic.List<string>();
  try{
   string file=Path.Combine(dir.FullName,"mod-v1.cfg");
   var s=new MasterSwitch(dir.FullName,log.Add);Must(s.On && !File.Exists(file));                      // first start: ON, nothing written
   s.Set(false);Must(!s.On && !new MasterSwitch(dir.FullName,log.Add).On && !File.Exists(file+".tmp")); // OFF survives a restart
   s.Set(true);Must(new MasterSwitch(dir.FullName,log.Add).On);
   foreach(string bad in new[]{"","garbage","1|2","2|0",new string('x',5000)}){File.WriteAllText(file,bad);Must(new MasterSwitch(dir.FullName,log.Add).On);}
   File.WriteAllText(file,"1|0");using(File.Open(file,FileMode.Open,FileAccess.Read,FileShare.Read)){s=new MasterSwitch(dir.FullName,log.Add);Must(!s.On);s.Set(true);Must(s.On && s.Failed && log.Count>0);}
   s.Set(true);Must(!s.Failed);

   // The GI module: OFF stops the engine, the setting, the file and the Share value stay.
   string gi=Path.Combine(dir.FullName,"gi-v1.cfg");File.WriteAllText(gi,"1|1|13|7|12|100|30|80");
   Time.realtimeSinceStartupAsDouble=100;
   var m=new NativeObserver();m.Connect(dir.FullName);var p=m.Parameters;
   int[] want=new int[7];for(int i=0;i<7;i++)want[i]=p[i].Read().Value;
   bool Same(){for(int i=0;i<7;i++)if(p[i].Read().Value!=want[i])return false;return true;}
   var items=new System.Collections.Generic.List<ShareItem>(m.ShareItems());
   Must(m.Running && want[0]==1);
   m.Master(true);Must(m.Running && !m.MasterRelease);
   m.Master(false);Must(!m.Running && Same() && items[0].Get()==1 && m.Status=="GI OFF (mod is OFF)");
   for(int i=0;i<7;i++){Must(p[i].Read().Supported && !p[i].Read().Enabled);p[i].Set(want[i]==0?1:0);}Must(Same() && !m.Running); // locked
   m.Master(false);Must(!m.Running && Same());
   Must(!m.MasterRelease);Time.realtimeSinceStartupAsDouble+=NativeObserver.MasterReleaseSeconds;Must(m.MasterRelease);              // memory goes later
   m.Disconnect();Must(File.ReadAllText(gi)=="1|1|13|7|12|100|30|80");
   m=new NativeObserver();m.Connect(dir.FullName);p=m.Parameters;m.Master(false);Must(!m.Running && Same());                          // a start with the mod OFF
   m.Master(true);Must(m.Running && Same() && !m.MasterRelease && p[0].Read().Enabled);
   // GI switched OFF by the owner stays OFF through a master OFF and ON.
   p[0].Set(0);m.Master(false);m.Master(true);Must(!m.Running && p[0].Read().Value==0);
   // An import or Restore Game Defaults while the mod is OFF changes the setting, not the engine.
   m.Master(false);items=new System.Collections.Generic.List<ShareItem>(m.ShareItems());items[0].Set(1);Must(!m.Running && items[0].Get()==1 && m.SaveNow() && File.ReadAllText(gi).StartsWith("1|1|"));
   m.Master(true);Must(m.Running);
   m.Master(false);m.RestoreDefaults();m.Master(true);Must(!m.Running);
   m.Disconnect();Time.realtimeSinceStartupAsDouble=0;
  }finally{dir.Delete(true);}
 }
}
