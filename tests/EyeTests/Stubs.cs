// Test doubles only. No Unity DLL is loaded.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Rendering;
namespace UnityEngine
{
    public class Object { public bool Gone; public string name=""; public static implicit operator bool(Object o)=>o is not null && !o.Gone; public virtual int GetInstanceID()=>7; }
    public enum LightType{Directional} public enum LightmapBakeType{Realtime,Baked}
    public class Light:Object
    {
        public class Output{public LightmapBakeType lightmapBakeType;} public Output bakingOutput=new();
        public LightType type; public bool isActiveAndEnabled; public Color color;
        public bool TryGetComponent(out Rendering.HighDefinition.HDAdditionalLightData d){d=null;return false;}
    }
    public class Camera:Object{}
    public static class RenderSettings{public static Light sun;}
    public static class Time{public static int frameCount=1;public static float deltaTime=1/60f;public static double realtimeSinceStartupAsDouble=>Now;public static double Now=1;}
    public static class Mathf
    {
        public static int RoundToInt(float v)=>(int)MathF.Round(v);
        public static int Clamp(int v,int a,int b)=>Math.Clamp(v,a,b);
        // Unity: sRGB below 1, a plain 2.2 power above
        public static float LinearToGammaSpace(float v)=>v<=0?0:v<=.0031308f?12.92f*v:v<1?1.055f*MathF.Pow(v,.4166667f)-.055f:v==1?1:MathF.Pow(v,.45454545f);
        public static float GammaToLinearSpace(float v)=>v<=.04045f?v/12.92f:v<1?MathF.Pow((v+.055f)/1.055f,2.4f):v==1?1:MathF.Pow(v,2.2f);
    }
    public struct Color{public float r,g,b;public float this[int i]{get=>i==0?r:i==1?g:b;set{if(i==0)r=value;else if(i==1)g=value;else b=value;}}}
    public struct Vector2{public float x,y;public Vector2(float a,float b){x=a;y=b;}}
    public struct Vector3{public float x,y,z;public Vector3(float a,float b,float c){x=a;y=b;z=c;}}
    public struct Vector4
    {
        public float x,y,z,w;public Vector4(float a,float b,float c,float d){x=a;y=b;z=c;w=d;}
        // Unity: nearly equal
        public static bool operator==(Vector4 a,Vector4 b){float i=a.x-b.x,j=a.y-b.y,k=a.z-b.z,l=a.w-b.w;return i*i+j*j+k*k+l*l<9.99999944E-11f;} public static bool operator!=(Vector4 a,Vector4 b)=>!(a==b);
        public override bool Equals(object o)=>o is Vector4 v && x.Equals(v.x) && y.Equals(v.y) && z.Equals(v.z) && w.Equals(v.w); public override int GetHashCode()=>x.GetHashCode();
    }
    // 0.1.5 plants: models, renderers, materials and property blocks, one block per renderer and one per material place, as in Unity.
    public class Shader:Object
    {
        static readonly List<string> names=new(); public static int PropertyToID(string n){int i=names.IndexOf(n);if(i<0){i=names.Count;names.Add(n);}return i;}
        readonly int[] ids; public Shader(params string[] n){ids=n.Select(PropertyToID).ToArray();} public int GetPropertyCount()=>ids.Length; public int GetPropertyNameId(int i)=>ids[i]; internal bool Has(int id)=>Array.IndexOf(ids,id)>=0;
    }
    public class Material:Object
    {
        public readonly Shader shader; public readonly Dictionary<int,Vector4> Values=new(); public Material(Shader s){shader=s;}
        public Material With(string n,float x,float y=0,float z=0,float w=0){Values[Shader.PropertyToID(n)]=new Vector4(x,y,z,w);return this;}
        public bool HasProperty(int id)=>shader.Has(id); public float GetFloat(int id)=>Values.TryGetValue(id,out var v)?v.x:0; public Vector4 GetVector(int id)=>Values.TryGetValue(id,out var v)?v:default;
    }
    public class MaterialPropertyBlock
    {
        internal readonly Dictionary<int,Vector4> v=new(); public bool isEmpty=>v.Count==0; public void Clear()=>v.Clear(); public bool HasProperty(int id)=>v.ContainsKey(id);
        public float GetFloat(int id)=>v.TryGetValue(id,out var x)?x.x:0; public Vector4 GetVector(int id)=>v.TryGetValue(id,out var x)?x:default;
        public void SetFloat(int id,float x)=>v[id]=new Vector4(x,0,0,0); public void SetVector(int id,Vector4 x)=>v[id]=x;
        internal void From(MaterialPropertyBlock o){v.Clear();if(o!=null)foreach(var q in o.v)v[q.Key]=q.Value;}
    }
    public struct Bounds{public Vector3 min,max;public float SqrDistance(Vector3 p){float d(float v,float a,float b)=>Math.Max(0,Math.Max(a-v,v-b));float x=d(p.x,min.x,max.x),y=d(p.y,min.y,max.y),z=d(p.z,min.z,max.z);return x*x+y*y+z*z;}}
    public class Renderer:Object
    {
        public static int Writes; public Bounds bounds; public Material[] Parts; readonly Dictionary<int,MaterialPropertyBlock> blocks=new();
        public void GetSharedMaterials(List<Material> l){l.Clear();l.AddRange(Parts);} public bool HasPropertyBlock()=>blocks.Count>0;
        void Live(){if(Gone)throw new Exception("destroyed renderer used");}
        void Set(MaterialPropertyBlock b,int i){Live();Writes++;if(b==null || b.isEmpty){blocks.Remove(i);return;}if(!blocks.TryGetValue(i,out var x))blocks[i]=x=new();x.From(b);}
        void Get(MaterialPropertyBlock b,int i){Live();b.From(blocks.TryGetValue(i,out var x)?x:null);}
        public void SetPropertyBlock(MaterialPropertyBlock b)=>Set(b,-1); public void SetPropertyBlock(MaterialPropertyBlock b,int i)=>Set(b,i);
        public void GetPropertyBlock(MaterialPropertyBlock b)=>Get(b,-1); public void GetPropertyBlock(MaterialPropertyBlock b,int i)=>Get(b,i);
        // What the shader sees: the block of the material place, else the block of the renderer, else the material.
        public Vector4 Seen(string n,int part=0){int id=Shader.PropertyToID(n);var b=blocks.TryGetValue(part,out var x)?x:blocks.TryGetValue(-1,out var y)?y:null;return b!=null && b.HasProperty(id)?b.GetVector(id):Parts[part].GetVector(id);}
    }
    public class MeshRenderer:Renderer{} public class SkinnedMeshRenderer:Renderer{} public class LineRenderer:Renderer{}
    public class GameObject:Object
    {
        static int ids=100; readonly int id=++ids; public override int GetInstanceID()=>id; public Renderer[] Bodies; public GameObject(params Renderer[] b){Bodies=b;}
        public void GetComponentsInChildren<T>(bool inactive,List<T> l){l.Clear();foreach(var b in Bodies)if(b is T t)l.Add(t);}
        public void Destroy(){Gone=true;foreach(var b in Bodies)b.Gone=true;}
    }
    public struct FrameTiming{public double gpuFrameTime,cpuMainThreadFrameTime,cpuMainThreadPresentWaitTime,cpuRenderThreadFrameTime;}
    public static class FrameTimingManager{public static bool IsFeatureEnabled()=>false;public static void CaptureFrameTimings(){}public static uint GetLatestTimings(uint n,FrameTiming[] t)=>0;}
    public struct Keyframe{public float time,value,inTangent,outTangent;public Keyframe(float t,float v,float i,float o){time=t;value=v;inTangent=i;outTangent=o;}}
    public class AnimationCurve
    {
        readonly Keyframe[] k; public static int Created;
        public AnimationCurve(params Keyframe[] keys){k=keys;Created++;}
        public static AnimationCurve Constant(float a,float b,float v)=>new(new Keyframe(a,v,0,0),new Keyframe(b,v,0,0));
        public int length=>k.Length; public Keyframe this[int i]=>k[i];
        public float Evaluate(float t) // Unity's unweighted cubic Hermite segments
        {
            if(t<=k[0].time)return k[0].value; if(t>=k[^1].time)return k[^1].value;
            int i=1;while(k[i].time<t)i++;var a=k[i-1];var b=k[i];float d=b.time-a.time,s=(t-a.time)/d,s2=s*s,s3=s2*s;
            return (2*s3-3*s2+1)*a.value+(s3-2*s2+s)*d*a.outTangent+(-2*s3+3*s2)*b.value+(s3-s2)*d*b.inTangent;
        }
    }
}
namespace UnityEngine.Rendering
{
    public interface IOverride{bool overrideState{get;set;}}
    public class VolumeParameter<T>:IOverride{public T value;public bool overrideState{get;set;}public VolumeParameter(){}public VolumeParameter(T v){value=v;}}
    public class VolumeComponent:UnityEngine.Object{public bool AnyPropertiesIsOverridden()=>GetType().GetFields().Select(f=>f.GetValue(this)).OfType<IOverride>().Any(p=>p.overrideState);}
    public class TextureCurve // com.unity.render-pipelines.core 17.2 TextureCurve.cs, without the texture
    {
        public static int Made,Moved,Released; UnityEngine.Keyframe[] keys; readonly float zero;
        public TextureCurve(UnityEngine.Keyframe[] k,float zeroValue,bool loop,in UnityEngine.Vector2 bounds){keys=k;zero=zeroValue;Made++;}
        public int MoveKey(int i,in UnityEngine.Keyframe k){if(keys[i].time!=k.time)throw new Exception("key order");keys[i]=k;Moved++;return i;}
        public void Release()=>Released++;
        public float Evaluate(float t)=>keys.Length==0?zero:new UnityEngine.AnimationCurve(keys).Evaluate(t);
    }
    public static class CoreUtils{public static bool ArePostProcessesEnabled(Camera c)=>true;}
}
namespace UnityEngine.Rendering.HighDefinition
{
    public class HDAdditionalLightData:UnityEngine.Object{}
    public enum FrameSettingsField{ExposureControl,Postprocess,ColorGrading}
    public class ColorAdjustments:VolumeComponent{public VolumeParameter<float> saturation=new(0),contrast=new(0),hueShift=new(0),postExposure=new(0);}
    public class ShadowsMidtonesHighlights:VolumeComponent
    {
        public VolumeParameter<UnityEngine.Vector4> shadows=new(new UnityEngine.Vector4(1,1,1,0)); public VolumeParameter<float> shadowsStart=new(0),shadowsEnd=new(.3f);
        public bool IsActive()=>!shadows.value.Equals(new UnityEngine.Vector4(1,1,1,0));
        public object[] All()=>new object[]{shadows.value,shadowsStart.value,shadowsEnd.value};
    }
    public class ColorCurves:VolumeComponent // defaults of HDRP 17.2 ColorCurves.cs
    {
        static VolumeParameter<TextureCurve> Line()=>new(new TextureCurve(new[]{new UnityEngine.Keyframe(0,0,1,1),new UnityEngine.Keyframe(1,1,1,1)},0,false,new UnityEngine.Vector2(0,1)));
        static VolumeParameter<TextureCurve> Half()=>new(new TextureCurve(new UnityEngine.Keyframe[0],.5f,false,new UnityEngine.Vector2(0,1)));
        public VolumeParameter<TextureCurve> master=Line(),red=Line(),green=Line(),blue=Line(),hueVsHue=Half(),hueVsSat=Half(),satVsSat=Half(),lumVsSat=Half();
        public object[] All()=>new object[]{master.value,red.value,green.value,blue.value,hueVsHue.value,hueVsSat.value,satVsSat.value,lumVsSat.value,AnyPropertiesIsOverridden()};
    }
    public enum ExposureMode{Fixed=0,Automatic=1,AutomaticHistogram=4,CurveMapping=2,UsePhysicalCamera=3}
    public enum AdaptationMode{Fixed,Progressive}
    public class Exposure:VolumeComponent // the values the game ships for the in-world volume
    {
        public VolumeParameter<ExposureMode> mode=new(ExposureMode.Automatic);
        public VolumeParameter<AdaptationMode> adaptationMode=new(AdaptationMode.Progressive);
        public VolumeParameter<bool> histogramUseCurveRemapping=new(false);
        public VolumeParameter<float> compensation=new(0),limitMin=new(-5),limitMax=new(0),adaptationSpeedLightToDark=new(.1f),adaptationSpeedDarkToLight=new(5);
        public VolumeParameter<UnityEngine.AnimationCurve> curveMap=new(UnityEngine.AnimationCurve.Constant(0,1,1)),limitMinCurveMap=new(UnityEngine.AnimationCurve.Constant(0,1,2)),limitMaxCurveMap=new(UnityEngine.AnimationCurve.Constant(0,1,3));
        public VolumeParameter<UnityEngine.Vector2> histogramPercentages=new(new UnityEngine.Vector2(40,90));
        public object[] All()=>new object[]{mode.value,adaptationMode.value,histogramUseCurveRemapping.value,compensation.value,limitMin.value,limitMax.value,
            adaptationSpeedLightToDark.value,adaptationSpeedDarkToLight.value,curveMap.value,limitMinCurveMap.value,limitMaxCurveMap.value,histogramPercentages.value.x,histogramPercentages.value.y};
    }
    public class LiftGammaGain:VolumeComponent{public VolumeParameter<UnityEngine.Vector4> lift=new(new UnityEngine.Vector4(1,1,1,0)),gamma=new(new UnityEngine.Vector4(1,1,1,0)),gain=new(new UnityEngine.Vector4(1,1,1,0));}
    public class Settings{public bool on=true;public bool IsEnabled(FrameSettingsField f)=>on;}
    public class HDCamera
    {
        public static HDCamera current=new(); public static HDCamera GetOrCreate(UnityEngine.Camera c)=>current;
        public UnityEngine.Camera camera=new(); public HDCamera volumeStack=>this; public Settings frameSettings=new(); public Exposure exposure=new(); public ColorCurves curves=new(); public ColorAdjustments colors=new(); public ShadowsMidtonesHighlights zones=new(); public LiftGammaGain grading=new();
        public T GetComponent<T>() where T:class=>exposure as T ?? curves as T ?? colors as T ?? zones as T ?? grading as T;
    }
}
namespace PhoenixGlobalIllumination{public static class ModLog{public static List<string> Lines=new();public static void Write(string s)=>Lines.Add(s);}}
namespace PhoenixGlobalIllumination
{
    using UnityEngine.Rendering.HighDefinition;
    internal sealed class ExposureHistory // the reflection part of src/ExposureHistory.cs
    {
        public static bool Flag; public static Action<int,float> Sink; public static List<int> Asked=new();
        internal ExposureHistory(Action<int,float> s){Sink=s;} internal bool Reset(HDCamera c)=>Flag; internal void Request(HDCamera c,int f)=>Asked.Add(f);
    }
    internal static class PlantFinder // the part of src/exposure/PlantFinder.cs that reads the game's world
    {
        public static List<UnityEngine.GameObject> World=new(); public static int Asked; public static bool Fail;
        internal static void Find(UnityEngine.Vector3 eye,float range,List<UnityEngine.GameObject> into)
        {
            Asked++;into.Clear();if(Fail)throw new InvalidOperationException("test");
            foreach(var g in World)if(g && g.Bodies.Any(b=>b.bounds.SqrDistance(eye)<=range*range))into.Add(g);
        }
    }
    internal sealed class SceneMeter // the reflection part of src/SceneMeter.cs
    {
        public static bool Missing; public static Action<float> Sink; public static int Asked;
        internal bool Broken=>Missing; internal SceneMeter(Action<float> s){Sink=s;} internal void Request()=>Asked++;
    }
}
