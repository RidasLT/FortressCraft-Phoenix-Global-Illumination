using System;
using PhoenixUltraGI;
using C = InferSSD.PhoenixUltraGI.Shaders.PhoenixShaderContract;
// 0.1.4 GI Light Falloff: the plan of ray steps for one frame.
partial class Check{
 static void Falloff(){
  var s=new GiFalloff.Step[GiFalloff.Steps];
  // 0 % is the single gather of 0.1.3, bit for bit: same length, same rays, same blend.
  foreach(int rays in C.GiRayLevels)foreach(float trace in new[]{4f,18f,32f}){
   Must(GiFalloff.Plan(0,trace,rays,s)==1 && s[0].Cells==trace && s[0].Rays==rays && s[0].Weight==1f);
   foreach(float a in new[]{.02f,.1295f,1f})Must(GiFalloff.Alpha(s,1,0,a)==a);
  }
  for(int pct=1;pct<=100;pct++)foreach(int rays in C.GiRayLevels)for(float trace=C.GiTraceCellsMin;trace<=C.GiTraceCellsMax;trace+=C.GiTraceCellsStep){
   int n=GiFalloff.Plan(pct,trace,rays,s);int sum=0;double w=0;
   Must(n>=1 && n<=GiFalloff.Steps);
   for(int i=0;i<n;i++){
    sum+=s[i].Rays;w+=s[i].Weight;
    if(s[i].Rays<1 || s[i].Rays>C.GiMaxRays || s[i].Cells>trace || s[i].Cells<Math.Min(trace,GiFalloff.Free) || i>0 && s[i].Cells<=s[i-1].Cells)throw new Exception($"step {i} of {pct} % trace {trace} rays {rays}");
   }
   // The whole budget of GI Quality and all of the light, no more and no less.
   Must(sum==rays && Math.Abs(w-1)<1e-6);
   // The gathers run one after the other. Together they are one blend: (1 - a) old + a x the weighted mean.
   foreach(double a in new[]{.02,.1295,.6,1.0}){
    double old=1;var part=new double[n];
    for(int i=0;i<n;i++){double x=GiFalloff.Alpha(s,n,i,(float)a);if(!(x>0 && x<=1))throw new Exception("alpha "+x);old*=1-x;for(int k=0;k<i;k++)part[k]*=1-x;part[i]=x;}
    if(Math.Abs(old-(1-a))>2e-6)throw new Exception($"blend {old} of {1-a}");
    for(int i=0;i<n;i++)if(Math.Abs(part[i]-a*s[i].Weight)>2e-6)throw new Exception("weight");
   }
   count++;
  }
  // The share of light that travels a distance: all of it near the source, and never more with a stronger setting.
  double Share(int pct,float cells,float trace=32){int n=GiFalloff.Plan(pct,trace,128,s);double w=0;for(int i=0;i<n;i++)if(s[i].Cells>cells)w+=s[i].Weight;return w;}
  for(float d=.5f;d<32;d+=.5f){
   for(int pct=0;pct<=100;pct++){
    Must(d>GiFalloff.Free || Share(pct,d)>1-1e-6);
    Must(pct==0 || Share(pct,d)<=Share(pct-1,d)+1e-6);
    // The steps follow the law within half a step.
    Must(pct==0 || Math.Abs(Share(pct,d)-GiFalloff.Law(pct,d))<=.5/GiFalloff.Steps+1e-5);
   }
  }
  Must(GiFalloff.Law(0,30)==1 && GiFalloff.Law(100,3)==1 && Math.Abs(GiFalloff.Law(100,9)-Math.Exp(-1))<1e-6 && Math.Abs(GiFalloff.Law(50,15)-Math.Exp(-1))<1e-6);
  // Hardly any falloff costs nothing extra, and a hall of 15 m still gets light at the strongest setting.
  Must(GiFalloff.Plan(1,32,128,s)==1 && s[0].Rays==128 && s[0].Weight==1 && GiFalloff.Plan(100,32,128,s)==4 && s[0].Rays==16 && s[1].Rays==16 && s[2].Rays==32 && s[3].Rays==64 && s[3].Cells>15);
  Must(GiFalloff.Plan(-5,32,8,s)==1 && GiFalloff.Plan(500,32,8,s)==4 && s[3].Rays==4);
 }
}
