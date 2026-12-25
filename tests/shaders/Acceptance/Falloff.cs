using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PhoenixUltraGI;
using PhoenixUltraGI.Reference;
using C = InferSSD.PhoenixUltraGI.Shaders.PhoenixShaderContract;

// ---- 21. 0.1.4 GI Light Falloff: the shipped kernels driven by the production plan (src/gi/Falloff.cs) ----------------
// The lamp is the game's torch: 1.15 / 5.64 / 3.11 cd, range 16 m. Bins of 4 m from the lamp. "Exact" is the CPU reference
// with the law itself on every flight, so the stair of the plan is compared with something that has no steps.
static partial class Acceptance
{
    sealed class FadeScene { public Scene S; public Transport T; public string What; public int[][] Bins; public V3 Eye, Target; }

    static FadeScene Fade(string name, float rho)
    {
        var f = new FadeScene { S = new Scene("fade_" + name) };
        ushort r = f.S.AddType(new V3(rho, rho, rho), 3); f.S.Fill(0, 0, 0, 127, 127, 127, r);
        float[] Torch(float x, float y, float z) => GiLightMath.Pack(GiLightMath.Point, x, y, z, 1.15f, 5.64f, 3.11f, 16f, 0, -1, 0, 0, 0, true);
        Func<I3, double> d; int bins;
        if (name == "room") { f.S.Fill(56, 50, 56, 63, 65, 63, 1); f.S.Lights.Add(Torch(57.3f, 51.2f, 59.5f)); d = c => c.Y - 50; bins = 4; f.What = "room 8 x 16 x 8 m, lamp near the floor, by height"; f.Eye = new V3(63.4f, 53f, 63.4f); f.Target = new V3(57f, 57.5f, 57f); }
        else if (name == "tunnel") { f.S.Fill(30, 50, 60, 79, 53, 63, 1); f.S.Lights.Add(Torch(30.3f, 51.5f, 62f)); d = c => c.X - 30; bins = 5; f.What = "tunnel 4 x 4 x 50 m, by distance"; f.Eye = new V3(48f, 52f, 62f); f.Target = new V3(30f, 51.8f, 62f); }
        else { f.S.Fill(44, 50, 44, 83, 61, 83, 1); f.S.Lights.Add(Torch(64f, 51.2f, 64f)); d = c => Math.Sqrt((c.X - 63.5) * (c.X - 63.5) + (c.Z - 63.5) * (c.Z - 63.5)); bins = 5; f.What = "hall 40 x 12 x 40 m, by horizontal distance"; f.Eye = new V3(82f, 53f, 82f); f.Target = new V3(62f, 54f, 62f); }
        f.T = new Transport(f.S);
        f.Bins = Enumerable.Range(0, bins).Select(b => f.T.Faces.Where(q => { double v = d(q.air); return v >= 4 * b && v < 4 * b + 4; }).Select(q => f.T.FaceIndex(q.air, q.k)).ToArray()).ToArray();
        return f;
    }

    // One GPU run as Gi.cs dispatches it. plain = without any plan, the way every other scene runs.
    static GpuResult Faded(FadeScene f, int percent, int rays, float trace, int frames, bool plain = false, Filters filters = null)
    {
        var s = new GiFalloff.Step[GiFalloff.Steps]; int n = GiFalloff.Plan(percent, trace, rays, s);
        string List(Func<int, float> v) => plain ? null : string.Join(",", Enumerable.Range(0, n).Select(i => v(i).ToString("R", System.Globalization.CultureInfo.InvariantCulture)));
        Environment.SetEnvironmentVariable("PHX_PASSES", plain ? null : n.ToString());
        Environment.SetEnvironmentVariable("PHX_PASS_T", List(i => s[i].Cells));
        Environment.SetEnvironmentVariable("PHX_PASS_RAYS", List(i => s[i].Rays));
        Environment.SetEnvironmentVariable("PHX_PASS_ALPHA", List(i => GiFalloff.Alpha(s, n, i, Alpha)));
        var g = GpuHarness.Run(exe, dxbc, work, f.S, rays, trace, Alpha, frames, out string info, null, filters);
        foreach (string v in new[] { "PHX_PASSES", "PHX_PASS_T", "PHX_PASS_RAYS", "PHX_PASS_ALPHA" }) Environment.SetEnvironmentVariable(v, null);
        if (g == null) Check(false, "GPU run " + f.S.Name, info);
        return g;
    }

    static V3[] BinMeans(FadeScene f, params uint[][] fields) => f.Bins.Select(b => { V3 o = default; foreach (var e in fields) foreach (int i in b) o += Rgb9e5.Unpack(e[i]); return o * (1f / (b.Length * fields.Length)); }).ToArray();

    // Mean flicker of single faces (temporal deviation / mean) per bin over 200 frames after settling.
    static double[] Flicker(FadeScene f, int percent, int rays, Filters filters)
    {
        const int Each = 80, Settle = 240, Span = 200; var rnd = new Random(5);
        filters.Probes = f.Bins.SelectMany(b => Enumerable.Range(0, Each).Select(_ => b[rnd.Next(b.Length)])).ToArray();
        var g = Faded(f, percent, rays, 32f, Settle + Span, false, filters); if (g == null) return null;
        int n = filters.Probes.Length;
        return f.Bins.Select((_, b) => Enumerable.Range(b * Each, Each).Average(i => { var v = Enumerable.Range(Settle, Span).Select(q => (double)Rgb9e5.Unpack(g.Probes[q * n + i]).Luma).ToArray(); double m = v.Average(); return m <= 0 ? 0 : Math.Sqrt(v.Average(x => (x - m) * (x - m))) / m; })).ToArray();
    }

    // Runs of 0.1.3 and of a setting by turns. p = the share of all 1716 ways to split the 14 pictures into two sevens that
    // separate them at least as well as the true split (permutation test). own, cross: mean relative difference of two pictures.
    static (double p, double own, double cross, bool direct) Same(FadeScene f, int percent)
    {
        const int Each = 7; var at = f.Bins.SelectMany(b => b).ToArray(); var run = new double[2 * Each][]; uint[] ed = null; bool direct = true;
        for (int i = 0; i < 2 * Each; i++) // even: 0.1.3
        {
            var g = Faded(f, percent, 128, 32f, 300, i % 2 == 0); if (g == null) return default;
            run[i] = at.Select(q => (double)Rgb9e5.Unpack(g.Ei[q]).Luma).ToArray(); ed ??= g.Ed; direct &= g.Ed.AsSpan().SequenceEqual(ed);
        }
        double m2 = run[0].Sum(v => v * v); var d = new double[2 * Each, 2 * Each];
        for (int a = 0; a < 2 * Each; a++) for (int b = 0; b < a; b++) { double s = 0; for (int q = 0; q < at.Length; q++) { double u = run[a][q] - run[b][q]; s += u * u; } d[a, b] = d[b, a] = Math.Sqrt(s / m2); }
        double Cross(int set) { double s = 0; for (int a = 0; a < 2 * Each; a++) for (int b = 0; b < a; b++) if (((set >> a) & 1) != ((set >> b) & 1)) s += d[a, b]; return s / (Each * Each); }
        int all = 0, more = 0, truth = Enumerable.Range(0, Each).Sum(i => 1 << (2 * i)); double seen = Cross(truth);
        for (int set = 1; set < 1 << (2 * Each); set += 2) if (System.Numerics.BitOperations.PopCount((uint)set) == Each) { all++; if (Cross(set) >= seen * (1 - 1e-12)) more++; }
        double own = 0; for (int a = 0; a < 2 * Each; a += 2) for (int b = 0; b < a; b += 2) own += d[a, b] / (Each * (Each - 1) / 2);
        return ((double)more / all, own, seen, direct);
    }

    static void LightFalloff()
    {
        Line("--- 21. GI Light Falloff: bounce light by distance from the lamp, 128 rays, trace distance 32");
        foreach (var (name, rho) in new[] { ("room", 0.17f), ("room", 0.45f), ("tunnel", 0.17f), ("tunnel", 0.45f), ("hall", 0.3f) })
        {
            var f = Fade(name, rho); int bins = f.Bins.Length; string at = $"{name}, albedo {F(rho)}";
            Line($"  {f.What}, albedo {F(rho)}");
            var one = Faded(f, 0, 128, 32f, 1, true); var oneZero = Faded(f, 0, 128, 32f, 1); if (one == null || oneZero == null) return;
            Check(one.Ei.AsSpan().SequenceEqual(oneZero.Ei) && one.Ed.AsSpan().SequenceEqual(oneZero.Ed) && one.Ei.Any(v => v != 0), at + ": first frame at 0 % is the 0.1.3 result, bit for bit");
            // Later frames read faces that the same gather is writing, so equal runs differ a little, and by a different amount every
            // time. One pair says nothing: 7 runs of 0.1.3 and 7 at 0 %, by turns, must look like 14 runs of the same thing.
            var plain = Faded(f, 0, 128, 32f, 300, true); if (plain == null) return;
            var same = Same(f, 0); if (same.p == 0) return;
            Check(same.p > 1.5 / 1716 && same.cross < 1e-3 && same.direct, at + ": after 300 frames 0 % cannot be told from 0.1.3, 7 runs each", $"p = {F(same.p)}; 0.1.3 among themselves {F(100 * same.own)} %, against 0 % {F(100 * same.cross)} %");
            if (name == "tunnel" && rho == 0.45f) { var other = Same(f, 3); Check(other.p > 0 && other.p < 1.5 / 1716, at + ": the same comparison notices 3 %, the weakest setting with two steps", $"p = {F(other.p)}; against 3 % {F(100 * other.cross)} %"); }
            V3[] Mean(int pct) { var g = new List<uint[]>(); for (int k = 0; k < 3; k++) { var r = Faded(f, pct, 128, 32f, 300 + 37 * k); if (r == null) return null; g.Add(r.Ei); if (k == 0 && !r.Ed.AsSpan().SequenceEqual(plain.Ed)) Check(false, at + ": the direct light changed", pct + " %"); if (k == 0) { ms = r.DirectMs + r.GatherMs; lastEi = r.Ei; } } return BinMeans(f, g.ToArray()); }
            var ed = BinMeans(f, plain.Ed); var e0 = Mean(0); if (e0 == null) return; double ms0 = ms;
            Line("  setting | GI kept per 4 m, % of 0 % (visible change in EV) | the exact law | GPU ms");
            Line($"  0 % | GI is {string.Join(" ", Enumerable.Range(0, bins).Select(b => F(100 * e0[b].Luma / (e0[b].Luma + ed[b].Luma))))} % of the visible light | - | {F(ms0)}");
            var before = Enumerable.Repeat(1.0, bins).ToArray(); double exposure = 0;
            if (name == "room" || name == "tunnel") { Array.Copy(plain.Ei, f.T.Ei, f.T.Ei.Length); exposure = 0.3 / Render(f.T, f.S, $"falloff_{name}_{rho * 100:F0}_0", f.Eye, f.Target).final; Render(f.T, f.S, $"falloff_{name}_{rho * 100:F0}_0", f.Eye, f.Target, (float)exposure); }
            foreach (int pct in new[] { 10, 25, 50, 75, 100 })
            {
                var e = Mean(pct); if (e == null) return;
                var kept = Enumerable.Range(0, bins).Select(b => (double)e[b].Luma / e0[b].Luma).ToArray();
                var ev = Enumerable.Range(0, bins).Select(b => Math.Log2((ed[b].Luma + e[b].Luma) / (ed[b].Luma + e0[b].Luma))).ToArray();
                double[] exact = null;
                if (pct == 25 || pct == 50 || pct == 100)
                {
                    exact = Exact(f, pct, e0);
                    double worst = Enumerable.Range(0, bins).Max(b => Math.Abs(kept[b] - exact[b]));
                    Check(worst < 0.08, $"{at}, {pct} %: the steps give the exact law within 8 points of the 0.1.3 light", $"worst {F(100 * worst)}");
                }
                Line($"  {pct} % | {string.Join(" ", Enumerable.Range(0, bins).Select(b => $"{100 * kept[b]:F0} ({ev[b]:F2})"))} | {(exact == null ? "-" : string.Join(" ", exact.Select(x => (100 * x).ToString("F0"))))} | {F(ms)}");
                Check(Enumerable.Range(0, bins).All(b => kept[b] <= before[b] + 0.02), $"{at}, {pct} %: no distance gains light against the weaker setting");
                Check(ev[0] > (pct <= 50 ? -0.2 : -0.3), $"{at}, {pct} %: near the lamp the picture stays", $"{ev[0]:F2} EV over the first 4 m");
                if (name != "hall") Check(Enumerable.Range(1, bins - 1).All(b => kept[b] < kept[b - 1] + 0.03) && kept[bins - 1] < kept[0] * (pct >= 50 ? 0.7 : 0.95), $"{at}, {pct} %: the farther, the more it fades", $"first {100 * kept[0]:F0} %, last {100 * kept[bins - 1]:F0} %");
                // As in section 15, light below 1e-3 of the brightest surface is invisible and at the limit of RGB9E5: listed, not judged.
                double peak = Enumerable.Range(0, bins).SelectMany(b => f.Bins[b]).Max(i => Rgb9e5.Unpack(plain.Ed[i]).Luma + Rgb9e5.Unpack(plain.Ei[i]).Luma);
                var hues = Enumerable.Range(0, bins).Select(b => Math.Max(Math.Abs(e[b].X / e[b].Y / (e0[b].X / e0[b].Y) - 1), Math.Abs(e[b].Z / e[b].Y / (e0[b].Z / e0[b].Y) - 1))).ToArray();
                var seen = Enumerable.Range(0, bins).Where(b => e[b].Luma > 1e-3 * peak).ToArray();
                Check(seen.All(b => hues[b] < 0.05), $"{at}, {pct} %: the colour of the light stays within 5 % where it is above 1/1000 of the brightest surface", string.Join(" ", Enumerable.Range(0, bins).Select(b => (seen.Contains(b) ? "" : "(") + F(100 * hues[b]) + (seen.Contains(b) ? "" : ")"))) + $" %, light {string.Join(" ", e.Select(v => F(v.Luma / peak)))} of the peak");
                before = kept;
                if (exposure > 0 && pct >= 50 && pct != 75) { Array.Copy(lastEi, f.T.Ei, f.T.Ei.Length); Render(f.T, f.S, $"falloff_{name}_{rho * 100:F0}_{pct}", f.Eye, f.Target, (float)exposure); }
            }
        }
        // Few rays, a short trace distance, and flicker.
        var q = Fade("room", 0.3f); var wide = BinMeans(q, Faded(q, 50, 128, 32f, 300).Ei);
        foreach (int rays in new[] { 8, 12, 24, 48, 64 })
        {
            var few = BinMeans(q, Enumerable.Range(0, 4).Select(k => Faded(q, 50, rays, 32f, 300 + 37 * k).Ei).ToArray());
            double worst = Enumerable.Range(0, wide.Length).Max(b => Math.Abs(few[b].Luma / wide[b].Luma - 1));
            Check(worst < 0.1, $"{rays} rays: the same amount of light as 128 rays within 10 %", F(100 * worst) + " %");
        }
        var cut0 = BinMeans(q, Faded(q, 0, 128, 4f, 300).Ei); var cut = BinMeans(q, Faded(q, 100, 128, 4f, 300).Ei);
        Check(Enumerable.Range(0, cut.Length).All(b => cut[b].Luma <= cut0[b].Luma * 1.02f), "trace distance 4: falloff never adds light", string.Join(" ", Enumerable.Range(0, cut.Length).Select(b => F(100 * cut[b].Luma / cut0[b].Luma))));
        Line("  flicker of single faces, % (deviation in time / mean), by distance");
        foreach (var (label, f) in new[] { ("raw", new Func<Filters>(() => new Filters())), ("defaults: Softness 50, Stability 50", () => new Filters { Sigma = C.GiSoftSigma(50), StableAlpha = C.GiStableAlpha(1 / 60.0, 50) }) })
        foreach (string scene in new[] { "room", "tunnel" })
        {
            var s = Fade(scene, 0.3f);
            var a = Flicker(s, 0, 128, f()); var h = Flicker(s, 0, 64, f()); var m = Flicker(s, 50, 128, f()); var x = Flicker(s, 100, 128, f()); if (a == null || h == null || m == null || x == null) return;
            string L(double[] v) => string.Join(" ", v.Select(z => (100 * z).ToString("F1")));
            Line($"  {scene}, {label}: 0 % {L(a)} | 0 % with 64 rays {L(h)} | 50 % {L(m)} | 100 % {L(x)}");
            if (label != "raw") Check(m[0] < 0.015 && x[0] < 0.015 && m[1] < 0.03 && x[1] < 0.03, $"{scene}: steady within 8 m of the lamp with the default filters", $"50 %: {L(m)}, 100 %: {L(x)}");
        }
    }
    static double ms; static uint[] lastEi;

    // The law on every flight, on the CPU: share of the 0 % light per bin.
    static double[] Exact(FadeScene f, int percent, V3[] e0)
    {
        var t = new Transport(f.S) { Rays = 64, Alpha = Alpha, Fade = d => GiFalloff.Law(percent, d) };
        foreach (var (a, k) in t.Faces) t.Ed[t.FaceIndex(a, k)] = Rgb9e5.Pack(t.DirectFace(a, k));
        var sum = new double[f.Bins.Length]; const int Settle = 60, Take = 12;
        for (int i = 0; i < Settle + Take * 5; i++)
        {
            t.Step();
            if (i >= Settle && i % 5 == 0) { var m = BinMeans(f, t.Ei); for (int b = 0; b < sum.Length; b++) sum[b] += m[b].Luma / Take; }
        }
        return sum.Select((v, b) => v / e0[b].Luma).ToArray();
    }
}
