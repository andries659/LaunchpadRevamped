using HarmonyLib;
using LaunchpadRevamped.Utilities;

namespace LaunchpadRevamped.Patches.Roles.Shroud;

[HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
public static class ShroudTickPatch
{
    public static void Postfix()
    {
        ShroudUtilities.HostTick();
    }
}
