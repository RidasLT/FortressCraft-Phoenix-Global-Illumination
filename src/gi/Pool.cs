using System;
using System.Collections.Generic;

namespace PhoenixUltraGI
{
    // 0.1.1 view-independent light set, without any Unity dependency (offline tests use this file unchanged).
    //
    // The game draws torches, room lights, plants and machine lights through PointLightPool (source inspection,
    // Phoenix 1.00d). A pooled light exists only while its range sphere touches a cone around the look direction,
    // atan(tan(vertical fov / 2) x 2.6), and a torch more than 24 m above or below the player only while the player
    // looks towards it: height x (1 - cos) <= 24. Outside, the light is switched off in the same frame. When it
    // comes back a torch fades in over 5 s and a machine light grows from 0.05 m at 6 m/s.
    // That is correct for native direct light, which cannot be seen there. Bounce light can: the lit wall is off
    // screen, the surface it lights is not. Up to 0.1.0 GI read the pool as it was, so bounce light depended on
    // the look direction (a shaft seen from above and from below), and faded and grew again after every turn.
    //
    // Here a light that the pool drops only because of the look direction keeps its last full state. In view the
    // pool decides: a light it does not draw there (switched off, over the light budget, in another room) is not used.
    internal static class GiPoolRules
    {
        // Slightly inside the game's own limits, so that "in view" always means "the pool offers it".
        internal const float Cone = 2.2f, HeightShare = 0.9f;

        // offset: camera to light; look: unit view direction; maxHeight: infinite for everything but torches.
        internal static bool InView(float ox, float oy, float oz, float lx, float ly, float lz, float range, float verticalFovDeg, float maxHeight)
        {
            double d2 = (double)ox * ox + (double)oy * oy + (double)oz * oz, d = Math.Sqrt(d2);
            double forward = (double)ox * lx + (double)oy * ly + (double)oz * lz;
            if (d > range * 0.9)
            {
                double half = Math.Atan(Math.Tan(verticalFovDeg * Math.PI / 360.0) * Cone);
                double side = Math.Sqrt(Math.Max(0.0, d2 - forward * forward));
                if (forward * Math.Sin(half) - side * Math.Cos(half) < -range * 0.9) return false;
            }
            double height = Math.Abs(oy), limit = maxHeight * HeightShare;
            if (height <= limit) return true;
            double cos = d > 1e-6 ? Math.Min(1.0, Math.Max(0.0, forward / d)) : 0.0;
            return height * (1.0 - cos) <= limit;
        }
    }

    // One entry per pooled source, by the id of its own (parked) light: the pool's light objects change owners.
    internal sealed class GiHeldLights
    {
        internal const double Grace = 1.0;   // s for the pool and the 0.5 s light scan to show a light that came into view
        internal const double Regrow = 3.0;  // s in which a returning light may still be growing
        sealed class Entry { public float[] Held; public double View = double.NaN; public bool Native, Refused, Seen; }
        readonly Dictionary<int, Entry> entries = new Dictionary<int, Entry>();
        readonly List<int> gone = new List<int>();
        int room = int.MinValue, airlock = int.MinValue;
        internal int Holding { get; private set; }

        // Rooms switch lights for another reason than the look direction: nothing is kept over a change.
        internal void Begin(int currentRoom, int currentAirlock)
        {
            if (room != currentRoom || airlock != currentAirlock) entries.Clear();
            room = currentRoom; airlock = currentAirlock; Holding = 0;
            foreach (var e in entries.Values) e.Seen = false;
        }

        // native: what the pool draws now, or null. known: the source's own full state if it can be read, or null.
        // Both are GiLightMath.Pack arrays with world positions. Returns the state GI uses, or null for none.
        internal float[] Step(int id, float[] native, float[] known, bool inView, double now)
        {
            if (!entries.TryGetValue(id, out var e)) entries[id] = e = new Entry();
            e.Seen = true;
            bool was = e.Native;
            e.Native = native != null;
            if (!inView) e.View = double.NaN;
            else if (double.IsNaN(e.View)) e.View = now;
            if (native != null)
            {
                e.Refused = false;
                if (known != null) return e.Held = known;
                bool growing = e.Held != null && inView && now - e.View < Regrow && native[7] < 0.98f * e.Held[7];
                if (!growing) e.Held = native;
                return e.Held;
            }
            // Dropped in full view, or not back in time: the pool means it.
            if (inView && (was || now - e.View > Grace)) { e.Refused = true; e.Held = null; }
            var use = e.Refused ? null : known ?? e.Held;
            if (use != null) Holding++;
            return use;
        }

        internal bool Tracks(int id) => entries.ContainsKey(id);
        // Sources that were not reported this frame no longer exist.
        internal void End()
        {
            gone.Clear();
            foreach (var kv in entries) if (!kv.Value.Seen) gone.Add(kv.Key);
            foreach (int id in gone) entries.Remove(id);
        }
    }
}
