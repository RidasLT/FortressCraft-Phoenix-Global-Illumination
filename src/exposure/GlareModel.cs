using System;

namespace PhoenixGlobalIllumination
{
    // 0.1.5 Adaptive Light Glare, engine-free part. A glowing plant is so much brighter than white that the picture shows a
    // white patch with a halo. The reduction is a share, in stops, of what lies above Keep: 0 % leaves the game's own glow,
    // 100 % brings the brightest part down to Keep, where colour and structure show and the plant still shines.
    internal static class GlareModel
    {
        internal const int MinDistance=3, MaxDistance=20; // m. Below 3 m everything would change within half a second of walking.
        // Times white as the picture shows it, before the tone curve. A pod glows all over and its own lamp lights it as well.
        // On the mushrooms only small spots of a dark body glow. They have to outshine the wall that the plant's own lamp lights:
        // at twice white they still looked switched off, eight times white is what the owner chose in the game.
        internal const float KeepBody=.5f, KeepSpots=8;
        internal const float Near=.2f;     // the full reduction is reached at this part of the activation distance
        internal const float Seconds=.2f;  // time constant of every change
        internal const int Steps=64;       // levels per stop: 1 % of brightness, too little to be seen
        // 0 from the activation distance on, 1 near the plant, without an edge at either end.
        internal static float Nearness(float metres,float activation)
        {
            if(!(metres<activation))return 0;
            float t=Math.Min(1,(activation-metres)/(activation*(1-Near)));
            return t*t*(3-2*t);
        }
        // The brightness after exposure that is shown as so many times white. The game's Brightness and Gamma settings stand in
        // between as HDRP's gain and gamma: shown = (brightness x gain) ^ power. The game's defaults are 0.2 and 0.8.
        internal static float Behind(float shown,float gain,float power)=>MathF.Pow(shown,1/power)/gain;
        // Stops to take away. glow: the material's own value. multiplier: HDRP's exposure. keep: Keep, as a brightness after
        // exposure. The darker the place and the wider the eyes are open, the more there is above it.
        internal static float Stops(float glow,float multiplier,float keep,float reduction,float nearness)
        {
            float above=MathF.Log(glow*multiplier/keep,2);
            return above>0 && !float.IsInfinity(above)?reduction*nearness*above:0; // NaN is not above 0
        }
        internal static float Approach(float now,float target,float dt)
        {
            float next=now+(target-now)*(1-MathF.Exp(-Math.Max(0,dt)/Seconds));
            return Math.Abs(target-next)<.5f/Steps?target:next;
        }
        // A level holds until the value has really left it, so that a trembling exposure reading changes nothing.
        internal static int Level(float stops,int was)=>stops<=0?0:Math.Abs(stops*Steps-was)<.75f && was>0?was:(int)MathF.Round(stops*Steps);
        internal static float Kept(int level)=>level==0?1:MathF.Pow(2,-(float)level/Steps);
    }
}
