using System;
using System.Collections.Generic;
using System.Linq;
using PhoenixUltraGI;

// 0.1.1 engine-free GI rules: restart after a stop, the light set that does not depend on the look direction, change spheres.
partial class Check{
 static void Restart(){
  foreach(string r in new[]{"atlas","palette","frustrum","size","memory","owned","claimed","claim","rejected","guard","late guard","duplicate","resize","HDR colour changed","HDR colour format"}){
   bool now=r=="resize" || r=="HDR colour changed";
   var x=new GiRetry();Must(!x.Due(1e9));x.Ended(r,10);Must(x.Due(now?10:11) && (now || !x.Due(10.9)) && x.Reason==r);
  }
  // The bundle and unexpected faults stay final, also when the owner switches GI again.
  foreach(string r in new[]{"bundle","fault","detach"}){var x=new GiRetry();x.Ended(r,0);x.Now();Must(!x.Due(1e9));}
  var y=new GiRetry();double t=0;var steps=new List<double>();
  for(int i=0;i<8;i++){y.Ended("atlas",t);double from=t;while(!y.Due(t))t+=.25;steps.Add(t-from);}
  Must(steps.SequenceEqual(new double[]{1,2,4,8,16,30,30,30}));
  y.Ended("atlas",t);y.Now();Must(y.Due(t));                 // GI OFF and ON tries at once
  y.Clear();Must(!y.Due(1e9));y.Ended("atlas",0);Must(y.Due(1)); // after GI ran the wait starts small again
 }

 // The game's own rule (PointLightPool, source inspection): the cone at 2.6 and the torch height rule at 24 m.
 static bool Pool(float[] at,float[] eye,float[] look,float fov,bool torch){
  double x=at[0]-eye[0],y=at[1]-eye[1],z=at[2]-eye[2],d=Math.Sqrt(x*x+y*y+z*z),f=x*look[0]+y*look[1]+z*look[2];
  double h=Math.Atan(Math.Tan(fov*Math.PI/360)*2.6),side=Math.Sqrt(Math.Max(0,d*d-f*f));
  if(d>at[7] && f*Math.Sin(h)-side*Math.Cos(h)<-at[7])return false;
  return !torch || Math.Abs(y)<=24 || Math.Abs(y)*(1-Math.Clamp(f/d,0,1))<=24;
 }
 static float[] Lamp(float x,float y,float z,float range=16,float power=70)=>GiLightMath.Pack(GiLightMath.Point,x,y,z,power,power*.8f,power*.6f,range,0,-1,0,0,0,true);
 static float[] Dir(double pitch,double yaw=0){double p=pitch*Math.PI/180,w=yaw*Math.PI/180;return new[]{(float)(Math.Cos(p)*Math.Sin(w)),(float)Math.Sin(p),(float)(Math.Cos(p)*Math.Cos(w))};}
 static bool View(float[] l,float[] eye,float[] look,float fov,bool torch)=>GiPoolRules.InView(l[0]-eye[0],l[1]-eye[1],l[2]-eye[2],look[0],look[1],look[2],l[7],fov,torch?24:float.PositiveInfinity);
 // HDRP punctual irradiance on a wall face with normal +x: what PhxGiDirect computes without shadows.
 static double Wall(IEnumerable<float[]> lights,float x,float y,float z){
  double e=0;foreach(var l in lights){double a=l[0]-x,b=l[1]-y,c=l[2]-z,d2=a*a+b*b+c*c;if(d2>=l[7]*l[7] || a<=0)continue;double w=Math.Max(0,1-Math.Pow(d2*l[13],2));e+=l[4]*a/Math.Sqrt(d2)/Math.Max(d2,1e-4)*w*w;}return e;
 }

 static void Views(){
  // Every light that this rule calls "in view" is offered by the pool: a missing light there is a real one.
  var r=new System.Random(4);int seen=0,wrong=0;
  for(int i=0;i<200000;i++){
   var l=Lamp(r.Next(-60,60),r.Next(-60,60),r.Next(-60,60),1+15*(float)r.NextDouble());var eye=new float[3];var look=Dir(r.Next(-90,91),r.Next(360));float fov=r.Next(40,100);bool torch=r.Next(2)==0;
   if(View(l,eye,look,fov,torch)){seen++;if(!Pool(l,eye,look,fov,torch))wrong++;}
  }
  Must(seen>40000 && wrong==0);

  // The owner's shaft: 5 x 5 m, 60 m deep, a torch every 10 m on one wall. The player stands in the middle.
  var shaft=Enumerable.Range(0,7).Select(i=>Lamp(4.5f,-30+10*i,2.5f)).ToArray();var stand=new float[]{2.5f,0,2.5f};
  double[] Column(IEnumerable<float[]> set)=>Enumerable.Range(0,13).Select(i=>Wall(set,0,-30+5*i,2.5f)).ToArray();
  var held=new GiHeldLights();double now=0;
  float[][] Gi(float[] look){
   float[][] use=null;for(int k=0;k<120;k++){now+=1/60.0;held.Begin(-1,-1);use=shaft.Select((l,i)=>held.Step(i,Pool(l,stand,look,70,true)?l:null,l,View(l,stand,look,70,true),now)).Where(x=>x!=null).ToArray();held.End();}return use;}
  var full=Column(shaft);double before=0;int least=99;
  foreach(int pitch in new[]{-90,-60,-30,0,30,60,90}){
   var look=Dir(pitch);var pool=shaft.Where(l=>Pool(l,stand,look,70,true)).ToArray();var old=Column(pool);var gi=Column(Gi(look));
   least=Math.Min(least,pool.Length);for(int i=0;i<full.Length;i++)before=Math.Max(before,(full[i]-old[i])/full[i]);
   Must(gi.SequenceEqual(full));
  }
  Must(least<7 && before>.9);
  Console.WriteLine($"shaft: pool draws {least} to 7 of 7 torches by look direction; light missing on a wall face up to {100*before:0} % before, 0 % now");

  // Turning away and back: the pool drops the torch at once and fades it in over 5 s.
  held=new GiHeldLights();var one=Lamp(2,0,-30);double fade=1,lowOld=1,lowNew=1;now=0;var origin=new float[3];
  for(int f=0;f<60*20;f++){
   now+=1/60.0;var look=Dir(0,f/240%2==0?180:0);bool on=Pool(one,origin,look,70,true);fade=on?Math.Min(1,fade+1/300.0):0;
   float[] native=fade>0?Lamp(2,0,-30,16,(float)(70*fade)):null;
   held.Begin(-1,-1);var use=held.Step(1,native,one,View(one,origin,look,70,true),now);held.End();
   lowOld=Math.Min(lowOld,fade);lowNew=Math.Min(lowNew,use==null?0:use[4]/one[4]);
  }
  Must(lowOld==0 && lowNew==1);

  // Other pooled lights have no readable state of their own: the last one is kept while they are out of view.
  held=new GiHeldLights();now=0;float[] lamp=Lamp(0,3,-20,6),small=Lamp(0,3,-20,.05f);
  float[] Go(float[] native,bool view,double dt=1/60.0){now+=dt;held.Begin(-1,-1);var u=held.Step(9,native,null,view,now);held.End();return u;}
  Must(Go(null,false)==null);                                   // never drawn: nothing to keep
  Must(Go(small,true)==small && Go(lamp,true)==lamp);           // first growth is followed as before
  Must(Go(null,false)==lamp && held.Holding==1 && Go(null,false,600)==lamp);
  Must(Go(null,true)==lamp && Go(small,true)==lamp && Go(lamp,true)==lamp); // back in view: no second growth
  Must(Go(null,true)==null && Go(null,false)==null);            // switched off in view: gone, also after turning away
  Must(Go(lamp,true)==lamp && Go(null,false)==lamp && Go(null,true)==lamp && Go(null,true,1.1)==null); // switched off unseen: gone 1 s after it is looked at
  Must(Go(lamp,true)==lamp);now+=5;var weak=Lamp(0,3,-20,3);Must(Go(weak,true)==weak); // a real change in view is followed
  // A torch over the game's light budget, or in a room the game keeps dark, is not lit by GI in view.
  held=new GiHeldLights();now=0;Must(Torch(true)!=null);now+=1.1;Must(Torch(true)==null && Torch(false)==null);
  float[] Torch(bool view){now+=1/60.0;held.Begin(-1,-1);var u=held.Step(3,null,one,view,now);held.End();return u;}
  // Entering a room or airlock forgets everything; a source that no longer exists is forgotten too.
  held=new GiHeldLights();now=0;Go(lamp,true);held.Begin(5,-1);Must(!held.Tracks(9));held.End();
  Go(lamp,true);held.Begin(-1,-1);held.End();Must(!held.Tracks(9));
 }

 static void Spheres(){
  // From 4 m range up a change sphere is exactly the one of 0.3.12 to 0.1.0.
  foreach(float range in new[]{4f,5,8,15,16,40})foreach(float reach in new[]{4f,8,16,32})Must(GiChangeTracker.Radius(range,reach)==range+reach+1);
  Must(GiChangeTracker.Radius(.5f,32)==5.5f && GiChangeTracker.Radius(-1,32)==1);
  // The bound that the limit rests on: under 1 % of the lit patch's own irradiance outside, at albedo 0.5.
  foreach(float range in new[]{.25f,.5f,1,2,3.9f}){double d=GiChangeTracker.Radius(range,32)-range;Must(.5*range*range/(range*range+d*d)<.01);}
  // ARTHER's 0.5 m status lamp blinks twice a second: the share of the 32 m around it in which Stability was off.
  double Share(double radius)=>Math.Pow(Math.Min(1,radius/32),3);
  Console.WriteLine($"status lamp: Stability suspended in {100*Share(33.5):0} % of the 32 m around it before, {100*Share(GiChangeTracker.Radius(.5f,32)):0.0} % now");
  var t=new GiChangeTracker();var dst=new float[32];var lampOn=GiLightMath.Pack(GiLightMath.Point,10,10,10,1.8f,45,0,.5f,0,-1,0,0,0,true);
  t.Update(1,new[]{(1,lampOn)},0,0,0,32);Must(t.Fill(dst,0,0,0)==1 && dst[3]==5.5f);
 }

 // 0.1.2: a drill lamp short of power (live: red 303, 430, 482, 620 of the same lamp, range 2) changes its power several
 // times a second. Each change used to suspend GI Stability for 0.6 s in 19 m around it, so it never worked there.
 static void Flicker(){
  float[] Lamp(float power,float x=10,float range=2)=>GiLightMath.Pack(GiLightMath.Point,x,10,10,power,0,0,range,0,-1,0,0,0,true);
  var dst=new float[32];
  double Suspended(double from,double to,Func<double,float[]> at,GiChangeTracker t=null){t??=new GiChangeTracker();int on=0,all=0;
   for(int f=0;f<(int)(to*60);f++){double now=f/60.0;var l=at(now);t.Update(now,l==null?new (int,float[])[0]:new[]{(1,l)},0,0,0,32);if(now>=from){all++;if(t.Fill(dst,0,0,0)>0)on++;}}return (double)on/all;}
  var power=new float[]{303,430,482,197,620,250,540,404};
  double lamp=Suspended(3,13,s=>Lamp(power[(int)(s*8)%8]));
  double blink=Suspended(3,13,s=>(int)(s*4)%2==0?Lamp(300):null);
  double twoColours=Suspended(3,13,s=>{var l=Lamp(300);if((int)(s*4)%2==0){l[5]=300;l[4]=0;}return l;});
  Console.WriteLine($"flicker: Stability suspended {100*lamp:0} % of the time by a lamp short of power, {100*blink:0} % by a blinking lamp, {100*twoColours:0} % by a two-colour lamp");
  Must(lamp==0);Must(blink==0);Must(twoColours==0);
  // Live 0.1.2-d2: 44 spheres were open at once around the lamp, although nothing jumped. The lamp of a drill without power
  // is a smooth pulse (800 to 0 in 0.4 s), plants glow slowly up and down, ARTHER's lamp (range 15) sways with it.
  double pulse=Suspended(3,13,s=>Lamp(400+400*(float)Math.Sin(8*s)));
  double plant=Suspended(3,13,s=>Lamp(200+60*(float)Math.Sin(1.5*s),10,10));
  double sway=Suspended(3,13,s=>{var l=GiLightMath.Pack(GiLightMath.Spot,10+.2f*(float)Math.Sin(2*s),10+.15f*(float)Math.Sin(3*s),10,180,177,185,15,1,-.3f+.05f*(float)Math.Sin(2*s),0,60,40,true);return l;});
  Console.WriteLine($"calm lights: Stability suspended {100*pulse:0} % by a pulsing lamp, {100*plant:0} % by a glowing plant, {100*sway:0} % by ARTHER's swaying lamp");
  Must(pulse==0);Must(plant==0);Must(sway==0);
  // Live: ARTHER's red and green lamps blink with a period of 2.1 to 2.2 s.
  double arther=Suspended(5,27,s=>s%2.15<1.07?Lamp(47.75f,10,.5f):null);
  Console.WriteLine($"ARTHER's status lamps: Stability suspended {100*arther:0} % of the time");Must(arther==0);
  // A lamp that is carried at walking speed or turned quickly is followed at once, as before.
  Must(Suspended(5.3,8,s=>Lamp(300,10+4*(float)Math.Max(0,s-5)))==1);
  Must(Suspended(5.3,6,s=>{var l=Lamp(300);double a=2*Math.Max(0,s-5);l[8]=(float)Math.Sin(a);l[9]=-(float)Math.Cos(a);l[10]=0;return l;})==1);
  // One change stays a change: switching and one dip open the sphere at once; a slow fade is followed by the average.
  Must(Suspended(5,5.5,s=>s<5?Lamp(300):null)==1);Must(Suspended(5,5.5,s=>s<5?null:Lamp(300))==1);
  Must(Suspended(5,5.5,s=>Lamp(s<5?300:150))==1);Must(Suspended(5.3,8,s=>Lamp(s<5?300:300-40*(float)(s-5)))==0);
  // A flickering lamp that moves, or changes its range, is a change; a calm lamp is a normal lamp again after 2 s.
  Must(Suspended(5,5.5,s=>Lamp(power[(int)(s*8)%8],s<5?10:14))==1);Must(Suspended(5,5.5,s=>Lamp(power[(int)(s*8)%8],10,s<5?2:6))==1);
  Must(Suspended(8,8.5,s=>Lamp(s<5?power[(int)(s*8)%8]:s<8?300:100))==1);
 }
}
