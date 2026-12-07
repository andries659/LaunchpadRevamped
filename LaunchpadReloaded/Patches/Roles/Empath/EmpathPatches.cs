using HarmonyLib;
using LaunchpadRevamped.Options.Roles.Crewmate;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;

namespace LaunchpadRevamped.Patches.Roles.Empath;

/// <summary>
/// Burdened killers (they killed an Empath) get a longer kill cooldown. Like the other kill cooldown changes, tiny values
/// are left alone because they are "ready now" resets.
/// </summary>
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.SetKillTimer))]
public static class EmpathKillTimerPatch
{
    public static void Prefix(PlayerControl __instance, ref float __0)
    {
        if (__0 <= 0.5f || !__instance || !EmpathUtilities.IsBurdened(__instance.PlayerId))
        {
            return;
        }

        __0 *= OptionGroupSingleton<EmpathOptions>.Instance.BurdenMultiplier;
    }
}
