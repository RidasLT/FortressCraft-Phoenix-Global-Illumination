using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;
using C = InferSSD.PhoenixUltraGI.Shaders.PhoenixShaderContract;

namespace PhoenixUltraGI
{
    // Stage 0.6-T3 scene data for Route C, read from the game's own block data on the main thread in
    // Update only. Nothing here is written back to the game, nothing calls GetSegment / GetCube
    // (both call Segment.PreventCleanup, which has side effects): segments are looked up in the
    // public frustrum array with the same index arithmetic and accepted only if their base matches.
    internal sealed class VoxelWindow
    {
        private const int N = C.GiVolumeSize, S = C.GiSegment, Per = N / S, Segments = Per * Per * Per;
        // 0.1.3 coverage. The window moves in 16 m steps. Rounded to the nearest step it leaves at least 56 m around the
        // camera (before: 48 m on one side, 64 m on the other), so GI reaches 52 m instead of 44 m with the same work and
        // memory and with the same 4 m reserve before the edge.
        internal const float FadeStart = 40f, FadeEnd = 52f;
        internal const int Reach = N / 2 - S / 2;
        internal static long Centred(long camera) => ((camera - N / 2 + S / 2) >> 4) << 4;
        private readonly ushort[] staging = new ushort[N * N * N];
        internal readonly uint[] Packed = new uint[N * N * N / 2];
        readonly Variants variants;
        internal VoxelWindow(Variants map) { variants=map; }
        internal bool GeometryChanged;
        // 0.1.3: the game marks no reliable change of a segment, so the blocks of the last pass are kept and compared.
        // A segment with the same blocks is not resolved again. Varied holds blocks whose look depends on their value:
        // ores, in nearly every segment of a real world. Their places and last looks are kept and compared too.
        private const byte Unknown = 1, Air = 2, Blocks = 3, Varied = 4;
        private readonly ushort[] raw = new ushort[N * N * N];
        private readonly byte[] kept = new byte[Segments];
        private readonly ushort[][] places = new ushort[Segments][], looks = new ushort[Segments][];
        private readonly int[] varied = new int[Segments];
        private readonly ushort[] place = new ushort[S * S * S], look = new ushort[S * S * S];
        private long keptX, keptY, keptZ;
        private bool basePresent, dirty, repaired;
        private int resolved;
        internal int Resolved; // segments resolved in the last complete pass
        internal bool Changed; // the last committed snapshot differs from the one before, or the window moved
        private long bx, by, bz;
        private int cursor = -1, missing, empty, copied;
        private double nextRefresh;
        // Committed snapshot: what the GPU types buffer holds after the last upload.
        internal long OriginX, OriginY, OriginZ;
        internal bool Committed;
        internal int Commits, Missing, Empty, Copied;

        // Advances the incremental copy. Returns true when a complete snapshot is packed and must be
        // uploaded now (the committed origin changes with it).
        internal bool Step(WorldFrustrum f, long camX, long camY, long camZ, double now)
        {
            if (cursor < 0)
            {
                long ox = Centred(camX), oy = Centred(camY), oz = Centred(camZ);
                bool moved = !Committed || ox != OriginX || oy != OriginY || oz != OriginZ;
                if (!moved && now < nextRefresh) return false;
                bx = ox; by = oy; bz = oz;
                cursor = 0;
                missing = empty = copied = resolved = 0;
                bool present = UnityBaseManager.instance != null;
                if (bx != keptX || by != keptY || bz != keptZ || present != basePresent) Array.Clear(kept, 0, kept.Length);
                keptX = bx; keptY = by; keptZ = bz; basePresent = present;
            }
            int end = Math.Min(Segments, cursor + C.GiSegmentsPerFrame);
            for (; cursor < end; cursor++) CopySegment(f, cursor);
            if (cursor < Segments) return false;
            // Compare the overlapping world cells near the viewer before replacing the snapshot.
            // A ring scroll by itself must not erase history. Changes in the GI support do.
            // 0.1.2: an unmoved window without any edit needs neither this nor a new upload (4 MB).
            GeometryChanged=false;
            Changed=!Committed || bx!=OriginX || by!=OriginY || bz!=OriginZ;
            // Only a resolved segment that differs or a near repair can make the two snapshots differ.
            // Packed holds the same cells, two per uint, low half first: in memory both arrays are equal (little endian).
            var before=MemoryMarshal.Cast<uint,ushort>(Packed.AsSpan());
            var fresh=new ReadOnlySpan<ushort>(staging);
            if((dirty || repaired) && !Changed)Changed=!fresh.SequenceEqual(before);
            if(Committed && Changed) {
                int dx=(int)(bx-OriginX),dy=(int)(by-OriginY),dz=(int)(bz-OriginZ);
                int cx=(int)(camX-bx),cy=(int)(camY-by),cz=(int)(camZ-bz);
                for(int z=Math.Max(0,cz-36);z<Math.Min(N,cz+37) && !GeometryChanged;z++)
                for(int y=Math.Max(0,cy-36);y<Math.Min(N,cy+37) && !GeometryChanged;y++) {
                    if((uint)(y+dy)>=N || (uint)(z+dz)>=N)continue;
                    int start=Math.Max(Math.Max(0,cx-36),-dx);
                    int limit=Math.Min(Math.Min(N,cx+37),N-dx);
                    int prior=C.GiLinear(0,y+dy,z+dz)+dx,cur=C.GiLinear(0,y,z);
                    if(limit>start && !fresh.Slice(cur+start,limit-start).SequenceEqual(before.Slice(prior+start,limit-start)))GeometryChanged=true;
                }
            }
            if (Changed) fresh.CopyTo(before);
            OriginX = bx; OriginY = by; OriginZ = bz;
            Committed = true;
            Commits++;
            Missing = missing; Empty = empty; Copied = copied; Resolved = resolved;
            dirty = repaired = false;
            cursor = -1;
            nextRefresh = now + C.GiTypesRefreshSeconds;
            return true;
        }

        // 0.1.2: the main base is one mesh that stands on the ground without blocks of its own, so its inside looked like
        // open ground under the sky and GI drew the sun, which the game switches off there, on the base floor. The cells
        // that the game itself counts as inside the base are unknown (0): no receiver, no occluder.
        const long Centre = 4611686017890516992L; // world coordinate of the base
        // The hall in front of its door has a roof and walls without blocks too. The game shelters x -7..7, y -1..6,
        // z 17..132 there. One layer of unknown cells around that space, also above the door,
        // stops the sun and leaves GI inside it.
        static bool Covered(long x, long y, long z)
        {
            if (LocalPlayerScript.IsLocationInBase(x, y, z)) return true;
            x -= Centre; y -= Centre; z -= Centre;
            return z >= 17 && z <= 132 && y >= -1 && y <= 7 && x >= -8 && x <= 8 && (y == 7 || x == -8 || x == 8 || z == 17 && y > 2);
        }
        // Cells that Covered can name lie in x -16..16, y -2..7, z -16..132.
        static int From(long low, long at) => (int)Math.Max(0, Centre + low - at);
        static bool Near(long camera, long low, long high) => camera + 6 >= Centre + low && camera - 6 <= Centre + high;
        static int To(long high, long at) => (int)Math.Min(S, Centre + high + 1 - at);

        private void CopySegment(WorldFrustrum f, int i)
        {
            int sx = i % Per, sy = i / Per % Per, sz = i / (Per * Per);
            var seg = Lookup(f, bx + sx * S, by + sy * S, bz + sz * S);
            var cubes = seg?.maCubes;
            var data=seg?.maCubeData;
            // Unknown (not loaded, not generated, retiring): cube type 0 (Null) = no occluder, no
            // receiver. Empty: air (1), as Segment.GetCube reports.
            ushort fill = seg == null || !seg.mbInitialGenerationComplete || seg.mbDestroyed || seg.IsRetiring ? (ushort)0 :
                seg.mbIsEmpty ? (ushort)1 : cubes == null || cubes.Length < S * S * S ? (ushort)0 : ushort.MaxValue;
            if (fill == 0) missing++; else if (fill == 1) empty++; else copied++;
            byte state = fill == 0 ? Unknown : fill == 1 ? Air : Blocks;
            int at = i * (S * S * S);
            if (state != Blocks ? kept[i] == state : (kept[i] == Blocks || kept[i] == Varied && SameLooks(i, at, data)) &&
                new ReadOnlySpan<ushort>(cubes, 0, S * S * S).SequenceEqual(new ReadOnlySpan<ushort>(raw, at, S * S * S))) return;
            resolved++;
            // The game may write the segment meanwhile: the kept copy is the one that is resolved.
            if (state == Blocks) Array.Copy(cubes, 0, raw, at, S * S * S);
            long wx = bx + sx * S, wy = by + sy * S, wz = bz + sz * S;
            bool cover = basePresent && From(-2, wy) < To(7, wy) && From(-16, wz) < To(132, wz) && From(-16, wx) < To(16, wx);
            int found = 0;
            for (int y = 0; y < S; y++)
                for (int z = 0; z < S; z++)
                {
                    int row = C.GiLinear(sx * S, sy * S + y, sz * S + z);
                    int src = (y << 8) + (z << 4);
                    for (int x = 0; x < S; x++)
                    {
                        ushort v = fill;
                        if (state != Unknown && state != Air)
                        {
                            ushort t = raw[at + src + x];
                            v = variants.Resolve(t, data, src + x);
                            if (variants.Varies(t)) { state = Varied; place[found] = (ushort)(src + x); look[found++] = v; }
                        }
                        if (cover && Covered(wx + x, wy + y, wz + z)) v = 0;
                        if (staging[row + x] != v) { staging[row + x] = v; dirty = true; }
                    }
                }
            kept[i] = state;
            varied[i] = found;
            if (found == 0) return;
            if (places[i] == null || places[i].Length < found) { places[i] = new ushort[Math.Min(S * S * S, found + 64)]; looks[i] = new ushort[places[i].Length]; }
            Array.Copy(place, places[i], found);
            Array.Copy(look, looks[i], found);
        }

        // Every block that depends on its value still looks as in the kept pass. The blocks themselves are compared separately.
        private bool SameLooks(int i, int at, CubeData[] data)
        {
            var p = places[i]; var l = looks[i];
            for (int k = 0; k < varied[i]; k++)
                if (variants.Resolve(raw[at + p[k]], data, p[k]) != l[k]) return false;
            return true;
        }

        // Repair the near cube after each incremental commit as well as between commits.
        // Update only our own packed snapshot, never the game's segment arrays.
        internal bool RefreshNear(WorldFrustrum f,long cx,long cy,long cz)
        {
            if(!Committed)return false;
            bool changed=false, hull=UnityBaseManager.instance != null && Near(cx,-16,16) && Near(cy,-2,7) && Near(cz,-16,132);
            Segment seg=null; long at=long.MinValue;
            for(long y=cy-6;y<=cy+6;y++) for(long z=cz-6;z<=cz+6;z++)
            for(long x=cx-6;x<=cx+6;x++) {
                int i=(int)(x-OriginX),j=(int)(y-OriginY),k=(int)(z-OriginZ);
                if((uint)i>=N || (uint)j>=N || (uint)k>=N)continue;
                long key=((long)(i>>4)<<20) | ((long)(j>>4)<<10) | (long)(k>>4); // the window origin is a multiple of 16
                if(key!=at){seg=Lookup(f,x & ~15L,y & ~15L,z & ~15L);at=key;}
                ushort value=0;
                if(seg!=null && seg.mbInitialGenerationComplete && !seg.mbDestroyed && !seg.IsRetiring) {
                    int src=((j&15)<<8)+((k&15)<<4)+(i&15);
                    var cubes=seg.maCubes;
                    if(seg.mbIsEmpty)value=1;
                    else if(cubes!=null && cubes.Length>=4096)value=variants.Resolve(cubes[src],seg.maCubeData,src);
                }
                if(hull && Covered(x,y,z))value=0;
                int index=C.GiLinear(i,j,k),shift=(index&1)*16;
                uint old=Packed[index>>1];
                if(((old>>shift)&65535u)==value)continue;
                Packed[index>>1]=(old & ~(65535u<<shift)) | ((uint)value<<shift);
                changed=repaired=true;
            }
            return changed;
        }

        // Same arithmetic as WorldFrustrum.GetSegment / GetSegmentLocal without PreventCleanup.
        internal static Segment Lookup(WorldFrustrum f, long x, long y, long z)
        {
            var arr = f?.maSegments;
            int dim = f == null ? 0 : f.mnLoadDim;
            if (arr == null || dim <= 0) return null;
            long lx = x - f.mArrayOffsetX, ly = y - f.mArrayOffsetY, lz = z - f.mArrayOffsetZ;
            long span = (long)dim * S;
            if (lx < 0 || ly < 0 || lz < 0 || lx >= span || ly >= span || lz >= span) return null;
            long index = (ly >> 4) * f.mnLoadDimSquare + (lz >> 4) * dim + (lx >> 4);
            if (index < 0 || index >= arr.Length) return null;
            var s = arr[index];
            return s != null && s.baseX == x && s.baseY == y && s.baseZ == z ? s : null;
        }
    }

    // Per cube type palette inputs: atlas tile rects (uv) for top/side/bottom and occlusion flags.
    // Preserve original type IDs. Only unpublished null entries serve as internal
    // palette slots. Never pass a remapped ID back to TerrainData.
    internal sealed class Variants
    {
        internal readonly (ushort from,ushort slot)[][] table;
        internal readonly bool[] reserved;
        internal Variants(int n) { table=new (ushort,ushort)[n][]; reserved=new bool[n]; }
        internal bool Varies(ushort t) => t<table.Length && table[t]!=null;
        internal ushort Resolve(ushort t,CubeData[] data,int index)
        {
            if(t>=table.Length || reserved[t])return 0;
            var rows=table[t];
            if(rows==null || data==null || index>=data.Length)return t;
            ushort v=data[index].mValue;
            for(int i=rows.Length-1;i>=0;i--)if(v>=rows[i].from)return rows[i].slot;
            return t;
        }
    }
    internal static class Palette
    {
        internal static string Build(int atlasW, int atlasH, out Vector4[] rects, out uint[] flags, out int types,
            out int occluders, out int receivers, out Variants variants)
        {
            variants=null; rects = null; flags = null; types = occluders = receivers = 0;
            var entries = TerrainData.mEntries;
            if (entries == null || entries.Length < 2) return "terrain data unavailable";
            types = Math.Min(entries.Length, C.GiMaxCubeTypes);
            rects = new Vector4[types * C.GiPaletteFaces];
            flags = new uint[types];
            for (int t = 0; t < types; t++)
            {
                var e = entries[t];
                if (e == null) continue;
                bool solid = At(CubeHelper.mabIsCubeTypeSolid, t), transparent = At(CubeHelper.mabIsCubeTypeTransparent, t);
                bool glass = At(CubeHelper.mabIsCubeTypeGlass, t), hollow = At(CubeHelper.mabIsCubeTypeHollow, t);
                bool obj = At(CubeHelper.mabHasObject, t);
                bool occluder = solid && !transparent && !glass;
                bool receiver = occluder && !obj && !hollow;
                flags[t] = (occluder ? (uint)C.GiFlagOccluder : 0u) | (receiver ? (uint)C.GiFlagReceiver : 0u);
                if (occluder) occluders++;
                if (receiver) receivers++;
                ushort v = TerrainData.GetDefaultValue((ushort)t);
                Rect(rects, t * 3 + 0, atlasW, atlasH, TerrainData.GetTopTexture(t, v));
                Rect(rects, t * 3 + 1, atlasW, atlasH, TerrainData.GetSideTexture(t, v));
                Rect(rects, t * 3 + 2, atlasW, atlasH, TerrainData.GetBottomTexture(t, v));
            }
            variants=new Variants(types);
            int free=types-1;
            for(int t=2;t<types;t++){
                if(entries[t]==null || (flags[t]&C.GiFlagReceiver)==0)continue;
                var e=entries[t];
                if((e.Stages?.Count??0)+(e.Values?.Count??0)==0)continue;
                var starts=new SortedSet<int>{0};
                if(e.Stages!=null)foreach(var r in e.Stages){starts.Add(r.RangeMinimum);starts.Add(r.RangeMaximum+1);}
                if(e.Values!=null)foreach(var r in e.Values){starts.Add(r.Value);starts.Add(r.Value+1);}
                var rows=new List<(ushort,ushort)>();
                var slots=new Dictionary<(int,int,int),ushort>();
                (int,int,int) Tiles(ushort value)=>(TerrainData.GetTopTexture(t,value),TerrainData.GetSideTexture(t,value),TerrainData.GetBottomTexture(t,value));
                slots[Tiles(TerrainData.GetDefaultValue((ushort)t))]=(ushort)t;
                foreach(int v in starts){
                    if(v>65535)break;
                    var key=Tiles((ushort)v);
                    if(!slots.TryGetValue(key,out ushort slot)){
                        while(free>1 && entries[free]!=null)free--;
                        if(free<=1)return "no unused terrain palette slots";
                        slot=(ushort)free--; slots[key]=slot; variants.reserved[slot]=true;
                        flags[slot]=flags[t];
                        Rect(rects,3*slot,atlasW,atlasH,key.Item1);
                        Rect(rects,3*slot+1,atlasW,atlasH,key.Item2);
                        Rect(rects,3*slot+2,atlasW,atlasH,key.Item3);
                    }
                    rows.Add(((ushort)v,slot));
                }
                // 0.1.3: values that never change a texture (deep stone, canvas) make no variant.
                if(rows.Exists(r=>r.Item2!=t))variants.table[t]=rows.ToArray();
            }
            return receivers == 0 ? "no receiving block types" : null;
        }

        private static bool At(bool[] a, int i) => a != null && i < a.Length && a[i];

        private static void Rect(Vector4[] rects, int i, int w, int h, int sprite)
        {
            // 0.3.7: TerrainUVCoord rows count from the top of the atlas image; Unity uv from the bottom.
            // Without the flip every tile averaged the mirrored row (0.3.4-0.3.6 blue albedo).
            var r = C.GiAtlasUv(w, h, sprite);
            rects[i] = r == null ? new Vector4(0, 0, 0, 0) : new Vector4(r[0], r[1], r[2], r[3]);
        }

        // 0.1.1: the texture may have another size than the layout. The game binds TB_diffuse as 2044 x 4088 at
        // Terrain Texture Detail High and as a compressed 2048 x 4096 copy at Medium (its default) and Low, and
        // draws both with uv normalised by the layout size (SegmentMeshCreator.currentMaterialWidth / Height). Tile
        // rectangles are normalised too, so only the proportions must agree. 0.1.0 and the combined 0.3.x builds
        // asked for the exact size and never started at Medium or Low.
        internal static bool AtlasFits(int width, int height, int layoutWidth, int layoutHeight) =>
            layoutWidth >= C.GiAtlasTile && layoutHeight >= C.GiAtlasTile && width >= layoutWidth / 4 &&
            (long)width * layoutHeight == (long)height * layoutWidth;

        // The terrain atlas of the segment material and the layout size of its tiles.
        internal static Texture Atlas(out string why, out int w, out int h)
        {
            why = null;
            w = h = 0;
            var creator = SegmentMeshCreator.instance;
            var mat = creator == null ? null : creator.segmentMaterial;
            if (mat == null) { why = "segment material unavailable"; return null; }
            int lw = w = creator.currentMaterialWidth, lh = h = creator.currentMaterialHeight;
            if (w < C.GiAtlasTile || h < C.GiAtlasTile) { why = "atlas size unknown"; return null; }
            bool Fits(Texture t) => t != null && t.dimension == TextureDimension.Tex2D && AtlasFits(t.width, t.height, lw, lh);
            // The live 0.3.4 session confirmed this diffuse map and hardware sRGB decode.
            // Dimensions alone also match packed material/normal textures.
            string seen="";
            foreach(string property in mat.GetTexturePropertyNames())
            {
                var t=mat.GetTexture(property);
                if (t!=null && t.name=="TB_diffuse") seen=" (found "+t.width+"x"+t.height+" "+t.graphicsFormat+", layout "+w+"x"+h+")";
                if (Fits(t) && t.name=="TB_diffuse" &&
                    UnityEngine.Experimental.Rendering.GraphicsFormatUtility.IsSRGBFormat(t.graphicsFormat)) return t;
            }
            why = "Expected TB_diffuse sRGB terrain atlas is missing"+seen;
            return null;
        }
    }
}

