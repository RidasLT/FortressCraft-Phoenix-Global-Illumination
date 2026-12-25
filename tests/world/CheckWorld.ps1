$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$world=Get-Content ../../src/gi/World.cs -Raw
$finder=Get-Content ../../src/exposure/PlantFinder.cs -Raw
$contract=Get-Content ../../src/shaders/PhoenixUltraGI/Editor/PhoenixShaderContract.cs -Raw
$stub=@"
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using C=InferSSD.PhoenixUltraGI.Shaders.PhoenixShaderContract;
namespace UnityEngine {
 public class GameObject { public bool Destroyed; public static implicit operator bool(GameObject o)=>o!=null && !o.Destroyed; }
 public struct Vector3 { public float x,y,z; public Vector3(float a,float b,float c){x=a;y=b;z=c;} }
 public static class Mathf { public static float Floor(float v)=>(float)Math.Floor(v); public static float Ceil(float v)=>(float)Math.Ceiling(v); }
}
public enum eSegmentEntity { Other, PlantEntity }
public class GameObjectWrapper { public List<GameObject> mGameObjectList; }
public class SegmentEntity { public long mnX,mnY,mnZ; public bool mbDelete; public GameObjectWrapper mWrapper; }
// The game's list of one kind of entity. Emptied: another thread clears it after that many entries were read.
public class Entities { public List<SegmentEntity> All=new List<SegmentEntity>(); public int Emptied=-1;
 public int Count=>All.Count; public SegmentEntity this[int i]=>i==Emptied?throw new ArgumentOutOfRangeException():All[i]; }
public class WorldScript { public static WorldScript instance; public WorldFrustrum mPlayerFrustrum; }
public struct Vector4 { public float x,y,z,w;public Vector4(float a,float b,float c,float d){x=a;y=b;z=c;w=d;} }
public static class CubeHelper {
 public static bool[] mabIsCubeTypeSolid={false,false,true},mabIsCubeTypeTransparent={},mabIsCubeTypeGlass={},mabIsCubeTypeHollow={},mabHasObject={};
}
public class Stage { public ushort RangeMinimum=4,RangeMaximum=6; }
public class Val { public ushort Value=8; }
public class Entry { public List<Stage> Stages=new(){new Stage()}; public List<Val> Values=new(){new Val()}; }
public static class TerrainData {
 public static Entry[] mEntries=new Entry[16];
 public static ushort GetDefaultValue(ushort t)=>0;
 public static int GetTopTexture(int t,ushort v)=>0;
 public static int GetBottomTexture(int t,ushort v)=>3;
 public static int GetSideTexture(int t,ushort v)=>t==4?0:v==8?2:v>=4 && v<=6?1:0;
}
public struct CubeData { public ushort mValue; }
public class Segment {
 public long baseX,baseY,baseZ; public bool mbInitialGenerationComplete=true,mbIsEmpty=true,mbDestroyed,IsRetiring;
 public CubeData[] maCubeData; public ushort[] maCubes;
 public static int Looked; Entities[] entities; public Entities[] mEntities { get { Looked++; return entities; } set { entities=value; } }
}
public class UnityBaseManager { public static UnityBaseManager instance; }
public static class LocalPlayerScript {
 // The game's rule around the world centre: x -15..15, y -1..2, z -14..16.
 const long O=4611686017890516992L;
 public static bool IsLocationInBase(long x,long y,long z)=>x-O>-16 && x-O<16 && z-O>-15 && z-O<17 && y-O>-2 && y-O<3;
}
public class WorldFrustrum {
 public int mnLoadDim=10,mnLoadDimSquare=100; public long mArrayOffsetX,mArrayOffsetY,mArrayOffsetZ,mOriginX,mOriginY,mOriginZ;
 public Segment[] maSegments=new Segment[1000];
}
"@
$run=@"
}
public class Replay {
 static int tests;
 static void Check(bool v){if(!v)throw new Exception("test "+(tests+1)); tests++;}
 public static int Run(){
  TerrainData.mEntries[2]=new Entry();TerrainData.mEntries[4]=new Entry();
  Check(Palette.Build(2044,4088,out var rect,out var flags,out _,out _,out _,out var map)==null);
  for(ushort val=0;val<11;val++){
   int tile=TerrainData.GetSideTexture(2,val);
   ushort slot=map.Resolve(2,new[]{new CubeData{mValue=val}},0);
   // 0.3.7: v counted from the bottom of the texture, rows of TerrainUVCoord from the top of the image.
   Check(flags[slot]==flags[2] && Math.Abs(rect[3*slot+1].x-(tile%14*146+9)/2044f)<1e-6 && Math.Abs(rect[3*slot+1].y-(4088-(tile/14*146+9)-128)/4088f)<1e-6 && Math.Abs(rect[3*slot+1].w-128/4088f)<1e-6);
  }
  Check(map.Varies(2) && !map.Varies(4) && map.Resolve(4,new[]{new CubeData{mValue=8}},0)==4);
  // 0.1.1: the game's three texture detail levels bind the atlas in two sizes with the same layout.
  Check(Palette.AtlasFits(2044,4088,2044,4088) && Palette.AtlasFits(2048,4096,2044,4088) && Palette.AtlasFits(1024,2048,2044,4088));
  Check(!Palette.AtlasFits(2048,2048,2044,4088) && !Palette.AtlasFits(4096,2048,2044,4088) && !Palette.AtlasFits(256,512,2044,4088) && !Palette.AtlasFits(2048,4096,0,0) && !Palette.AtlasFits(2048,4090,2044,4088));
  var f=new WorldFrustrum();
  for(int i=0;i<1000;i++)f.maSegments[i]=new Segment{baseX=i%10*16,baseY=i/100*16,baseZ=i/10%10*16};
  var s=f.maSegments[444];s.mbIsEmpty=false;
  s.maCubeData=new CubeData[4096];s.maCubes=new ushort[4096]; Array.Fill(s.maCubes,(ushort)1);
  s.maCubes[1]=2;s.maCubeData[1].mValue=8;
  var v=new Variants(16);v.table[2]=new (ushort,ushort)[]{(0,2),(8,15),(9,2)};v.reserved[15]=true;
  Check(v.Resolve(15,null,0)==0);
  // 0.1.3 coverage: at every camera position the window reaches at least 56 m to all sides, 4 m more than the light shows.
  int near=999;bool steps=true;for(long c=-300;c<300;c++){long a=VoxelWindow.Centred(c);steps&=a%16==0;near=(int)Math.Min(near,Math.Min(c-a,a+128-1-c+1));}
  Check(steps && near>=VoxelWindow.Reach && VoxelWindow.Reach==56 && VoxelWindow.FadeEnd+4<=VoxelWindow.Reach && VoxelWindow.FadeStart<VoxelWindow.FadeEnd);
  var w=new VoxelWindow(v);
  double time=0;
  void Commit(int x){
   time+=1;
   for(int i=0;i<8;i++)Check(w.Step(f,x,64,64,time)==(i==7));
  }
  ushort Read(){int i=C.GiLinear(65-(int)w.OriginX,64,64);return (ushort)(w.Packed[i/2]>>16);}
  Commit(64);Check(Read()==15);Check(!w.GeometryChanged && w.Changed);
  // 0.1.2: a still window without edits is not sent to the GPU again; an edit, also one far away, is.
  Commit(64);Check(!w.Changed && !w.GeometryChanged && Read()==15);
  var far=f.maSegments[111];far.mbIsEmpty=false;far.maCubes=new ushort[4096];Array.Fill(far.maCubes,(ushort)1);far.maCubes[7]=2;far.maCubeData=new CubeData[4096];
  Commit(64);Check(w.Changed && !w.GeometryChanged);Commit(64);Check(!w.Changed);far.mbIsEmpty=true;Commit(64);Check(w.Changed && !w.GeometryChanged);
  Check(!w.RefreshNear(f,64,64,64));
  s.maCubes[1]=1;Check(w.RefreshNear(f,64,64,64) && Read()==1);
  s.maCubes[1]=2;Check(w.RefreshNear(f,64,64,64) && Read()==15);
  Commit(80);Check(Read()==15);Check(!w.GeometryChanged && w.Changed);
  s.maCubeData[1].mValue=9;Commit(80);Check(Read()==2 && w.GeometryChanged);
  s.maCubes[1]=1;Commit(80);Check(Read()==1 && w.GeometryChanged);
  s.IsRetiring=true;Commit(64);Check(Read()==0 && w.GeometryChanged);
  Commit(64);Check(!w.GeometryChanged);
  // 0.1.3: a segment whose blocks are the same as in the last pass is not resolved again. Ores and other blocks whose look
  // depends on their value are in nearly every segment of a real world: only their own looks are compared (d2).
  s.IsRetiring=false;s.maCubes[1]=2;s.maCubeData[1].mValue=0;Commit(64);Commit(64);Check(!w.Changed && w.Resolved==0 && Read()==2);
  s.maCubeData[1].mValue=7;Commit(64);Check(!w.Changed && w.Resolved==0 && Read()==2);
  s.maCubeData[1].mValue=8;Commit(64);Check(w.Changed && Read()==15 && w.Resolved==1);
  Commit(64);Check(!w.Changed && w.Resolved==0 && Read()==15);
  var values=s.maCubeData;s.maCubeData=null;Commit(64);Check(w.Changed && w.Resolved==1 && Read()==2);
  s.maCubeData=values;Commit(64);Check(w.Changed && w.Resolved==1 && Read()==15);
  // The value changes far from the viewer and near it, in a segment full of such blocks.
  s.maCubes[4095]=s.maCubes[300]=2;Commit(64);Check(w.Resolved==1);s.maCubeData[4095].mValue=8;Commit(64);Check(w.Changed && w.Resolved==1);
  s.maCubeData[1].mValue=9;Check(w.RefreshNear(f,64,64,64) && Read()==2);Commit(64);Check(w.Resolved==1 && Read()==2);Commit(64);Check(!w.Changed && w.Resolved==0 && Read()==2);
  s.maCubeData[1].mValue=8;Commit(64);Check(Read()==15);
  s.maCubes[4095]=s.maCubes[300]=1;Commit(64);
  s.maCubes[1]=1;Commit(64);Commit(64);Check(!w.Changed && w.Resolved==0 && Read()==1);
  s.maCubes[4095]=2;Commit(64);Check(w.Changed && w.Resolved==1);s.maCubes[4095]=1;Commit(64);Check(w.Changed);
  s.maCubes=(ushort[])s.maCubes.Clone();Commit(64);Check(!w.Changed && w.Resolved==0);
  s.IsRetiring=true;Commit(64);Check(w.Changed && Read()==0);s.IsRetiring=false;Commit(64);Check(w.Changed && Read()==1);
  Commit(80);Check(w.Resolved==512 && Read()==1);Commit(64);Check(w.Resolved==512 && Read()==1);
  // A segment that is missing only between two passes: the near repair clears the cell, the next pass restores it.
  s.maCubes[1]=3;Commit(64);Check(Read()==3);s.IsRetiring=true;Check(w.RefreshNear(f,64,64,64) && Read()==0);s.IsRetiring=false;
  Commit(64);Check(w.Changed && Read()==3);Commit(64);Check(!w.Changed);
  s.maCubes[1]=1;Commit(64);
  // 0.1.2: the main base is a mesh without blocks. Its inside is unknown to GI (0), not open ground under the sky.
  const long O=4611686017890516992L;
  VoxelWindow seen=null;
  ushort Base(bool present,long x,long y,long z,bool near=false){
   UnityBaseManager.instance=present?new UnityBaseManager():null;
   var g=new WorldFrustrum{mArrayOffsetX=O-80,mArrayOffsetY=O-80,mArrayOffsetZ=O-80};
   for(int i=0;i<1000;i++)g.maSegments[i]=new Segment{baseX=O-80+i%10*16,baseY=O-80+i/100*16,baseZ=O-80+i/10%10*16};
   var b=new VoxelWindow(v);for(int i=0;i<8;i++)b.Step(g,O,O,O,1);
   if(near){UnityBaseManager.instance=new UnityBaseManager();b.RefreshNear(g,O,O,O);}
   seen=b;int j=C.GiLinear((int)(x-b.OriginX),(int)(y-b.OriginY),(int)(z-b.OriginZ));return (ushort)(b.Packed[j/2]>>(j&1)*16);
  }
  foreach(var (x,y,z) in new[]{(0,0,0),(-15,-1,-14),(15,2,16)}){Check(Base(true,O+x,O+y,O+z)==0);Check(Base(false,O+x,O+y,O+z)==1);}
  foreach(var (x,y,z) in new[]{(-16,0,0),(16,0,0),(0,-2,0),(0,3,0),(0,0,-15),(0,0,17)})Check(Base(true,O+x,O+y,O+z)==1);
  Check(Base(false,O,O,O,true)==0 && Base(false,O,O-2,O,true)==1);UnityBaseManager.instance=null;
  // 0.1.3-d2: the near repair asks for the base only close to it. At every edge it gives the same cells as the full pass.
  int covered=0;
  foreach(var (x,y,z) in new[]{(0,0,0),(21,0,0),(22,0,0),(23,0,0),(-21,0,0),(-22,0,0),(-23,0,0),(0,-7,0),(0,-8,0),(0,-9,0),(0,12,30),(0,13,30),(0,14,30),(0,0,-20),(0,0,-22),(0,0,-23),(14,3,40),(-14,9,40)}){
   var g=new WorldFrustrum{mArrayOffsetX=O-80,mArrayOffsetY=O-80,mArrayOffsetZ=O-80};
   for(int i=0;i<1000;i++)g.maSegments[i]=new Segment{baseX=O-80+i%10*16,baseY=O-80+i/100*16,baseZ=O-80+i/10%10*16};
   UnityBaseManager.instance=null;var a=new VoxelWindow(v);for(int i=0;i<8;i++)a.Step(g,O+x,O+y,O+z,1);
   UnityBaseManager.instance=new UnityBaseManager();var full=new VoxelWindow(v);for(int i=0;i<8;i++)full.Step(g,O+x,O+y,O+z,1);
   a.RefreshNear(g,O+x,O+y,O+z);bool same=true;
   for(int dy=-6;dy<=6;dy++)for(int dz=-6;dz<=6;dz++)for(int dx=-6;dx<=6;dx++){
    int q=C.GiLinear((int)(O+x+dx-a.OriginX),(int)(O+y+dy-a.OriginY),(int)(O+z+dz-a.OriginZ));
    uint one=a.Packed[q/2]>>(q&1)*16&65535,two=full.Packed[q/2]>>(q&1)*16&65535;same&=one==two;if(one==0)covered++;
   }
   Check(same);
  }
  Check(covered>1000);UnityBaseManager.instance=null;
  // 0.1.2-d4: the hall in front of the base door has a roof and walls without blocks. A thin unknown shell stops the
  // sun there. The air inside, the floor and the ground around keep their blocks, so lamps in the hall still give GI.
  foreach(var (x,y,z) in new[]{(0,7,17),(-7,7,30),(8,7,47),(8,0,17),(-8,-1,40),(8,6,47)}){Check(Base(true,O+x,O+y,O+z)==0);Check(Base(false,O+x,O+y,O+z)==1);}
  foreach(var (x,y,z) in new[]{(0,0,17),(7,6,30),(-7,-1,47),(0,-2,30),(8,-2,30),(9,0,30),(-9,7,30),(0,8,30),(8,0,-20),(0,7,16)})Check(Base(true,O+x,O+y,O+z)==1);
  // No sun ray reaches the hall floor (top of y -2) from any side above 27 degrees, also not above the base door.
  // The floor of the open ground beside the hall keeps its sun.
  Base(true,O,O,O);UnityBaseManager.instance=null;
  bool Sunlit(double x,double y,double z,double dx,double dy,double dz){
   for(double s=0.01;s<60;s+=0.01){
    int i=(int)Math.Floor(x+dx*s+(O-seen.OriginX)),j=(int)Math.Floor(y+dy*s+(O-seen.OriginY)),k=(int)Math.Floor(z+dz*s+(O-seen.OriginZ));
    if((uint)i>=128 || (uint)j>=128 || (uint)k>=128)return true;
    int q=C.GiLinear(i,j,k);if((ushort)(seen.Packed[q/2]>>(q&1)*16)!=1)return false;
   }
   return true;
  }
  int leaks=0;
  for(int elevation=27;elevation<90;elevation+=9)for(int side=0;side<360;side+=15){
   double c=Math.Cos(elevation*Math.PI/180),dx=c*Math.Sin(side*Math.PI/180),dy=Math.Sin(elevation*Math.PI/180),dz=c*Math.Cos(side*Math.PI/180);
   for(int x=-7;x<=7;x++)for(int z=17;z<=40;z++)if(Sunlit(x+.47,-1,z+.47,dx,dy,dz))leaks++;
  }
  if(leaks>0)throw new Exception("sun rays reach the hall floor: "+leaks);tests++;
  Check(Sunlit(20.5,-1,30.5,0,1,0) && Sunlit(-12.5,-1,25.5,-.6,.8,0));
  Plants();
  Check(C.CapabilityKernels.Length==C.KernelThreadGroups.Length && C.Kernel("PhxGiDirect")>=0 && C.Kernel("PhxGiGather")>=0 && C.Kernel("PhxGiBounce")<0 && C.Kernel("PhxGiInject")<0);
  return tests;
 }
 // 0.1.5 the search for plants near the player, src/exposure/PlantFinder.cs itself.
 static void Plants(){
  const long O=4611686017890516992L;var found=new List<GameObject>{new GameObject()};
  void Find(float x,float y,float z,float range)=>PhoenixGlobalIllumination.PlantFinder.Find(new Vector3(x,y,z),range,found);
  Find(0,0,0,12);Check(found.Count==0);WorldScript.instance=new WorldScript();Find(0,0,0,12);Check(found.Count==0);
  // The origin of the game's Unity coordinates is not a multiple of 16.
  var g=new WorldFrustrum{mArrayOffsetX=O-80,mArrayOffsetY=O-80,mArrayOffsetZ=O-80,mOriginX=O-5,mOriginY=O-3,mOriginZ=O-9};WorldScript.instance.mPlayerFrustrum=g;
  for(int i=0;i<1000;i++)g.maSegments[i]=new Segment{baseX=O-80+i%10*16,baseY=O-80+i/100*16,baseZ=O-80+i/10%10*16};
  Segment At(long x,long y,long z)=>g.maSegments[(int)((y+80)/16*100+(z+80)/16*10+(x+80)/16)];
  SegmentEntity Plant(long x,long y,long z,GameObject model){
   var s=At(x,y,z);var had=s.mEntities;if(had==null)s.mEntities=had=new Entities[2];if(had[1]==null)had[1]=new Entities();
   var e=new SegmentEntity{mnX=O+x,mnY=O+y,mnZ=O+z,mWrapper=model==null?null:new GameObjectWrapper{mGameObjectList=new List<GameObject>{model}}};had[1].All.Add(e);return e;}
  Find(5,3,9,12);Check(found.Count==0);
  var near=new List<GameObject>();var edge=new List<GameObject>();
  // The player stands in the cell 0, 0, 0 of the world centre: beside it, over the borders of the segments, and at the very edge.
  foreach(var (x,y,z) in new[]{(0,0,0),(1,0,0),(-1,0,0),(-1,-1,-1),(0,7,-7),(16,0,0),(0,-16,0),(-17,0,3)}){var m=new GameObject();near.Add(m);Plant(x,y,z,m);}
  foreach(var (x,y,z) in new[]{(22,0,0),(-22,22,-22),(0,0,22)}){var m=new GameObject();edge.Add(m);Plant(x,y,z,m);}
  foreach(var (x,y,z) in new[]{(23,0,0),(0,-23,0),(0,0,40)})Plant(x,y,z,new GameObject());
  bool Same(List<GameObject> a,List<GameObject> b)=>a.Count==b.Count && a.TrueForAll(b.Contains);
  var all=new List<GameObject>(near);all.AddRange(edge);
  Find(5.4f,3.9f,9.1f,22);Check(Same(found,all));Find(5.4f,3.9f,9.1f,21.2f);Check(Same(found,all));Find(5,3,9,17);Check(Same(found,near));Find(5,3,9,5);Check(found.Count==4);
  // Entries that are gone, being removed, without a model or with a destroyed one.
  At(0,0,0).mEntities[1].All.Insert(0,null);Plant(2,0,0,new GameObject()).mbDelete=true;Plant(3,0,0,null);Plant(4,0,0,new GameObject{Destroyed=true});
  Plant(5,0,0,new GameObject()).mWrapper.mGameObjectList.Clear();Plant(6,0,0,new GameObject()).mWrapper.mGameObjectList=null;
  Find(5,3,9,22);Check(Same(found,all));
  // Another thread empties the list of a segment that is being unloaded: the rest is still found, nothing is thrown.
  At(0,0,0).mEntities[1].Emptied=1;Find(5,3,9,22);Check(found.Count<all.Count && found.Contains(near[2]) && found.Contains(edge[0]) && !found.Contains(near[0]));
  At(0,0,0).mEntities[1].Emptied=-1;Find(5,3,9,22);Check(Same(found,all));
  // The largest range looks into at most 64 segments, wherever the player stands.
  int most=0;for(int x=0;x<16;x++)for(int y=0;y<16;y+=5)for(int z=0;z<16;z+=3){Segment.Looked=0;Find(5+x,3+y,9+z,22);most=Math.Max(most,Segment.Looked);}
  Check(most==64);
  // Close to the edge of the loaded world and outside it.
  Find(5+79,3+79,9+79,22);Find(5000,0,0,22);Check(found.Count==0);WorldScript.instance=null;
 }
}
}
"@
Add-Type -TypeDefinition ($stub+[Environment]::NewLine+$contract+[Environment]::NewLine+$world.Substring($world.IndexOf('namespace PhoenixUltraGI')).Split('        // The terrain atlas of the segment material')[0]+$run+[Environment]::NewLine+$finder.Substring($finder.IndexOf('namespace PhoenixGlobalIllumination')))
"PASS $([PhoenixUltraGI.Replay]::Run()) synthetic world checks"
