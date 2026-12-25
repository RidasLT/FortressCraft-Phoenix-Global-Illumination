using System;

namespace PhoenixUltraGI
{
    // 0.1.4 GI Light Falloff, without any Unity dependency (offline tests compile this file unchanged).
    // Law: bounce light keeps its full strength over the first Free metres from the surface that reflects it, then
    // fades by exp(-(d - Free) / Length). 100 % = Length 6 m (half every 4.2 m), 50 % = 12 m, 0 % = no fading, the
    // 0.1.3 result. It acts on every flight from one surface to the next, so light loses strength along the way it
    // really travels, around corners too. The native light itself is not changed: its inverse square and its range
    // are already in E_d. Never the camera distance, so nothing changes when the player moves.
    // Not GI Intensity (the same factor everywhere) and not Trace Distance (a hard end of the ray).
    // How: the shipped PhxGiGather counts a hit up to its ray length. Steps gathers with different ray lengths, each
    // with an equal share of the light, add up to a stair that follows the law. No new shader. The rays of GI Quality
    // are divided among them, most to the longest, because only it brings the light from far away.
    // Study with numbers: docs/research/GI_0_1_4_LIGHT_FALLOFF.md.
    internal static class GiFalloff
    {
        internal const int Max = 100, Default = 0, Steps = 4;
        internal const float Free = 3f, Shortest = 6f; // cells = metres

        internal struct Step { internal float Cells, Weight; internal int Rays; }

        internal static float Length(int percent) => Shortest * Max / Math.Min(Max, percent);

        // The share of bounce light that is left after a flight of this many cells.
        internal static float Law(int percent, float cells) =>
            percent <= 0 || cells <= Free ? 1f : (float)Math.Exp(-(cells - Free) / Length(percent));

        // The gathers of one frame, shortest first. Steps that reach the trace distance are one gather, so 0 % and a
        // very weak setting are exactly the single gather of 0.1.3.
        internal static int Plan(int percent, float trace, int rays, Step[] to)
        {
            int n = 0, given = 0;
            for (int i = 0; i < Steps; i++)
            {
                float cells = percent <= 0 ? trace : Math.Min(trace, Free - Length(percent) * (float)Math.Log(1.0 - (i + 0.5) / Steps));
                int share = i == Steps - 1 ? rays - given : Math.Max(1, rays / (i == 2 ? 4 : 8));
                given += share;
                if (n > 0 && to[n - 1].Cells >= cells) { to[n - 1].Rays += share; to[n - 1].Weight += 1f / Steps; }
                else to[n++] = new Step { Cells = cells, Rays = share, Weight = 1f / Steps };
            }
            return n;
        }

        // Blend of gather i of n, each on top of the one before: together (1 - alpha) old + alpha x the weighted mean.
        internal static float Alpha(Step[] steps, int n, int i, float alpha)
        {
            float later = 0f;
            for (int k = i + 1; k < n; k++) later += steps[k].Weight;
            return Math.Min(1f, alpha * steps[i].Weight / (1f - alpha * later));
        }
    }
}
