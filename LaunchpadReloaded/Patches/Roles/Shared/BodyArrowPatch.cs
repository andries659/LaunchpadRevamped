using HarmonyLib;
using LaunchpadRevamped.Utilities;

namespace LaunchpadRevamped.Patches.Roles.Shared;

[HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
public static class BodyArrowPatch
{
    public static void Postfix()
    {
        BodyArrowUtilities.Update();
    }
}
