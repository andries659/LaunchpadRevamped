using HarmonyLib;
using LaunchpadRevamped.Utilities;

namespace LaunchpadRevamped.Patches.Roles.Shared;

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.SetKillTimer))]
public static class KillCooldownOverridePatch
{
    public static void Prefix(PlayerControl __instance, ref float __0)
    {
        if (!__instance || !__instance.AmOwner || __0 <= 0f)
        {
            return;
        }

        if (KillCooldownOverride.TryGet(__instance.PlayerId, out var seconds))
        {
            __0 = seconds;
        }
    }
}
