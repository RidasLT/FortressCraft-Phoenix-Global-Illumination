using UnityEngine;

namespace PhoenixGlobalIllumination
{
    // One prefix for the menu, exposure and settings lines in Player.log. The GI engine uses [PhoenixGI.Engine].
    internal static class ModLog
    {
        internal static void Write(string s) => Debug.Log("[PhoenixGI] " + s);
    }
}
