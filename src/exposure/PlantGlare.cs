using System;
using System.Collections.Generic;
using UnityEngine;

namespace PhoenixGlobalIllumination
{
    // 0.1.5 Adaptive Light Glare, Unity part. It lowers one thing only: the glow of a plant's own material, by a property block on
    // that one renderer, while the player is near. The plant's light, the shared material, bloom and exposure are never written.
    // The block is set in LateUpdate and not per camera: the GPU Resident Drawer reads changed renderers once per frame after
    // LateUpdate, and from that same frame on a renderer with a block is drawn in the ordinary way.
    internal sealed class PlantGlare
    {
        // One glowing material of one renderer. Part is its place in the renderer, or -1 where it is the only one.
        sealed class Glow
        {
            internal Renderer Body;
            internal Shader Shader;
            internal int Part,Name,Level;
            internal bool Single,Owned,Foreign;
            internal Vector4 Native,Applied;
            internal float Peak,Now;
        }
        sealed class Plant
        {
            internal GameObject Model;
            internal int Id,Seen;
            internal readonly List<Glow> Glows=new List<Glow>();
        }
        // The game's glow pods have the first, HDRP's own Lit the second.
        static readonly int amount=Shader.PropertyToID("_GlowAmount"), emissive=Shader.PropertyToID("_EmissiveColor");
        readonly Action<string> log;
        readonly List<Plant> plants=new List<Plant>();
        readonly HashSet<int> known=new HashSet<int>();
        readonly List<Renderer> bodies=new List<Renderer>();
        readonly List<Material> materials=new List<Material>();
        MaterialPropertyBlock block;
        int round;
        Plant closest;
        internal int Count=>plants.Count;
        internal int Lowered{get;private set;}      // renderers with a changed glow
        internal float Most{get;private set;}       // the largest reduction, in stops
        internal float Nearest{get;private set;}=-1; // m to the nearest glowing plant, -1 for none
        internal PlantGlare(Action<string> log){this.log=log;}

        // The plants that are near now. One that is no longer listed returns to its own glow and is then forgotten.
        internal void Found(List<GameObject> models)
        {
            round++;
            foreach(var m in models)
            {
                int id=m.GetInstanceID();
                if(known.Add(id))plants.Add(Examine(m,id));
                else foreach(var p in plants)if(p.Id==id){p.Seen=round;break;}
            }
        }
        Plant Examine(GameObject model,int id)
        {
            var plant=new Plant{Model=model,Id=id,Seen=round};
            model.GetComponentsInChildren(true,bodies);
            foreach(var body in bodies)
            {
                // Something that already has its own block is controlled by the game or another mod.
                if(!(body is MeshRenderer || body is SkinnedMeshRenderer) || body.HasPropertyBlock())continue;
                body.GetSharedMaterials(materials);
                for(int i=0;i<materials.Count;i++)
                {
                    var m=materials[i];
                    if(!m)continue;
                    bool single=m.HasProperty(amount);
                    if(!single && !m.HasProperty(emissive))continue;
                    var value=single?new Vector4(m.GetFloat(amount),0,0,0):m.GetVector(emissive);
                    float peak=Math.Max(value.x,Math.Max(value.y,value.z));
                    if(!(peak>0) || float.IsInfinity(peak))continue; // does not glow
                    plant.Glows.Add(new Glow{Body=body,Shader=m.shader,Part=materials.Count>1?i:-1,Name=single?amount:emissive,Single=single,Native=value,Peak=peak});
                }
            }
            bodies.Clear();materials.Clear();
            return plant;
        }
        // Once per frame while the feature is ON.
        internal void Frame(Vector3 eye,float multiplier,float gain,float power,float reduction,float activation,float dt)
        {
            float body=GlareModel.Behind(GlareModel.KeepBody,gain,power), spots=GlareModel.Behind(GlareModel.KeepSpots,gain,power);
            Lowered=0;Most=0;Nearest=-1;closest=null;
            for(int i=plants.Count-1;i>=0;i--)
            {
                var p=plants[i];
                float near=float.PositiveInfinity;
                bool rest=true;
                if(p.Model)
                {
                    foreach(var g in p.Glows)if(g.Body)near=Math.Min(near,g.Body.bounds.SqrDistance(eye));
                    near=MathF.Sqrt(near);
                    float share=p.Seen==round?GlareModel.Nearness(near,activation):0;
                    foreach(var g in p.Glows)
                    {
                        if(!g.Body)continue;
                        g.Now=GlareModel.Approach(g.Now,GlareModel.Stops(g.Peak,multiplier,g.Single?body:spots,reduction,share),dt);
                        Write(g,GlareModel.Level(g.Now,g.Level));
                        if(g.Now>0)rest=false;
                        if(g.Level>0)Lowered++;
                        Most=Math.Max(Most,(float)g.Level/GlareModel.Steps);
                    }
                    if(p.Glows.Count>0 && (Nearest<0 || near<Nearest)){Nearest=near;closest=p;}
                }
                if(!p.Model || p.Seen!=round && rest)Forget(i);
            }
        }
        // For a live session: what glows on the nearest plant, its own value and the part of it that is shown now.
        internal string Describe()
        {
            if(closest==null || !closest.Model)return "none";
            var b=new System.Text.StringBuilder(closest.Model.name);
            foreach(var g in closest.Glows)
                if(g.Body)b.Append(FormattableString.Invariant($" | {g.Body.name} {(g.Single?"glow":"emissive")} {g.Peak:0.##} x {(g.Foreign?1:GlareModel.Kept(g.Level)):0.#####}{(g.Foreign?" foreign":"")}"));
            return b.ToString();
        }
        void Forget(int i)
        {
            var p=plants[i];
            foreach(var g in p.Glows)Restore(g);
            known.Remove(p.Id);plants.RemoveAt(i);
        }
        // Everything back to the game's own glow, at once.
        internal void Release()
        {
            for(int i=plants.Count-1;i>=0;i--)
                try{Forget(i);}
                catch(Exception e){log("plant glow not restored "+e.Message);}
            plants.Clear();known.Clear();
            Lowered=0;Most=0;Nearest=-1;closest=null;
        }

        void Read(Glow g)
        {
            if(block==null)block=new MaterialPropertyBlock();
            if(g.Part<0)g.Body.GetPropertyBlock(block);else g.Body.GetPropertyBlock(block,g.Part);
        }
        void Put(Glow g,MaterialPropertyBlock b)
        {
            if(g.Part<0)g.Body.SetPropertyBlock(b);else g.Body.SetPropertyBlock(b,g.Part);
        }
        Vector4 Value(Glow g)=>g.Single?new Vector4(block.GetFloat(g.Name),0,0,0):block.GetVector(g.Name);
        void Fill(Glow g,Vector4 v){if(g.Single)block.SetFloat(g.Name,v.x);else block.SetVector(g.Name,v);}
        void Write(Glow g,int level)
        {
            if(level==g.Level || g.Foreign)return;
            Read(g);
            // A block that is not the one from here belongs to the game or another mod: it stays as it is.
            if(g.Owned?Value(g)!=g.Applied:!block.isEmpty){Yield(g);return;}
            float kept=GlareModel.Kept(level);
            g.Applied=g.Single?new Vector4(g.Native.x*kept,0,0,0):new Vector4(g.Native.x*kept,g.Native.y*kept,g.Native.z*kept,g.Native.w);
            Fill(g,g.Applied);Put(g,block);
            g.Owned=true;g.Level=level;
        }
        void Yield(Glow g)
        {
            g.Foreign=true;g.Owned=false;g.Level=0;g.Now=0;
            log("plant glow is set by something else, left alone");
        }
        void Restore(Glow g)
        {
            if(!g.Owned)return;
            g.Owned=false;g.Level=0;g.Now=0;
            if(!g.Body)return;
            Read(g);
            if(Value(g)!=g.Applied){Yield(g);return;}
            // Values that others have added to the block meanwhile stay; only the glow returns.
            if(Shared(g)){Fill(g,g.Native);Put(g,block);}
            else Put(g,null);
        }
        bool Shared(Glow g)
        {
            if(!g.Shader)return false;
            for(int i=g.Shader.GetPropertyCount()-1;i>=0;i--)
            {
                int name=g.Shader.GetPropertyNameId(i);
                if(name!=g.Name && block.HasProperty(name))return true;
            }
            return false;
        }
    }
}
