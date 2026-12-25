using System;
using System.Collections.Generic;
using UnityEngine;

namespace PhoenixGlobalIllumination
{
    // 0.1.5 the plants with a model near the player. It looks into the loaded segments within reach (at most 64 for 20 m), never
    // through all objects, and calls nothing that could load, keep or change one.
    internal static class PlantFinder
    {
        internal static void Find(Vector3 eye,float range,List<GameObject> into)
        {
            into.Clear();
            var f=WorldScript.instance==null?null:WorldScript.instance.mPlayerFrustrum;
            if(f==null)return;
            long x=(long)Mathf.Floor(eye.x)+f.mOriginX,y=(long)Mathf.Floor(eye.y)+f.mOriginY,z=(long)Mathf.Floor(eye.z)+f.mOriginZ;
            long r=(long)Mathf.Ceil(range);
            for(long sy=(y-r)&~15L;sy<=y+r;sy+=16)for(long sz=(z-r)&~15L;sz<=z+r;sz+=16)for(long sx=(x-r)&~15L;sx<=x+r;sx+=16)
            {
                var list=PhoenixUltraGI.VoxelWindow.Lookup(f,sx,sy,sz)?.mEntities?[(int)eSegmentEntity.PlantEntity];
                if(list==null)continue;
                for(int i=0;i<list.Count;i++)
                {
                    // Other threads of the game add and remove entries: a removed one is null, and a segment that is just being
                    // unloaded empties its list.
                    SegmentEntity e;
                    try{e=list[i];}catch(ArgumentOutOfRangeException){break;}
                    if(e==null || e.mbDelete || Math.Abs(e.mnX-x)>r || Math.Abs(e.mnY-y)>r || Math.Abs(e.mnZ-z)>r)continue;
                    var models=e.mWrapper?.mGameObjectList;
                    if(models!=null && models.Count>0 && models[0])into.Add(models[0]);
                }
            }
        }
    }
}
