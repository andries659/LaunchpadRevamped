using HarmonyLib;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Impostor;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Patches.Roles.Camouflager;

/// <summary>With "Disable Reports While Camouflaged" on, nobody can report a body while the camouflage is on.</summary>
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CmdReportDeadBody))]
public static class CamouflagerReportPatch
{
    public static bool Prefix(PlayerControl __instance, [HarmonyArgument(0)] NetworkedPlayerInfo target)
    {
        if (!__instance.AmOwner || target == null || !CamouflageUtilities.Active
            || !OptionGroupSingleton<CamouflagerOptions>.Instance.DisableReportWhenActive)
        {
            return true;
        }

        MiraAPI.Utilities.Helpers.CreateAndShowNotification(
            MiraLocaleManager.Get("launchpad.camouflager.noReport", "You cannot report while everyone is camouflaged."), LaunchpadPalette.CamouflagerColor);
        return false;
    }
}
