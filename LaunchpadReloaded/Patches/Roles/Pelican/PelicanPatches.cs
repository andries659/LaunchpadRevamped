using HarmonyLib;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Utilities;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Patches.Roles.Pelican;

/// <summary>A swallowed player cannot report a body. This runs on their own client, before the report is sent.</summary>
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CmdReportDeadBody))]
public static class PelicanReportPatch
{
    public static bool Prefix(PlayerControl __instance, [HarmonyArgument(0)] NetworkedPlayerInfo target)
    {
        if (!__instance.AmOwner || target == null || !PelicanUtilities.IsEaten(__instance.PlayerId))
        {
            return true;
        }

        MiraAPI.Utilities.Helpers.CreateAndShowNotification(
            MiraLocaleManager.Get("launchpad.pelican.noReport", "You are inside the Pelican and cannot report."), LaunchpadPalette.PelicanColor);
        return false;
    }
}
