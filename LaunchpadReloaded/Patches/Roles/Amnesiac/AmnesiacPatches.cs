using HarmonyLib;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Neutral;
using LaunchpadRevamped.Roles.Neutral;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Patches.Roles.Amnesiac;

/// <summary>
/// The Amnesiac's report button remembers a body's role instead of reporting it. This runs on the Amnesiac's own client, before the
/// report is sent. If the role cannot be remembered (a ghost role, another Amnesiac, or nothing known) the body is reported normally
/// unless the setting says otherwise.
/// </summary>
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CmdReportDeadBody))]
public static class AmnesiacReportPatch
{
    public static bool Prefix(PlayerControl __instance, [HarmonyArgument(0)] NetworkedPlayerInfo target)
    {
        if (!__instance.AmOwner || target == null || !__instance.Data || __instance.Data.IsDead || __instance.Data.Role is not AmnesiacRole)
        {
            return true;
        }

        if (!AmnesiacUtilities.TryResolve(target.PlayerId, out var role))
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.amnesiac.failed"), LaunchpadPalette.AmnesiacColor);
            return OptionGroupSingleton<AmnesiacOptions>.Instance.ReportWhenFailedRemember;
        }

        __instance.RpcRemember(target.PlayerId);
        return false;
    }
}
