using System.Diagnostics;

namespace PhoenixGlobalIllumination
{
    // 0.1.5 main-thread time of one frame step of this mod, for the recording of a Live Tuning session.
    internal sealed class StepCost
    {
        long begun, sum;
        int frames;
        internal void Begin() => begun = Stopwatch.GetTimestamp();
        internal void End() { sum += Stopwatch.GetTimestamp() - begun; frames++; }
        // Microseconds per frame since the last call. 0 when no frame has ended.
        internal double Take()
        {
            double us = frames == 0 ? 0 : 1e6 * sum / Stopwatch.Frequency / frames;
            sum = 0; frames = 0;
            return us;
        }
    }
}
