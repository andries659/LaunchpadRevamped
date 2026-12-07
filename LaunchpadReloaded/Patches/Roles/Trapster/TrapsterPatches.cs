using HarmonyLib;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Impostor;
using LaunchpadRevamped.Roles.Impostor;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;

namespace LaunchpadRevamped.Patches.Roles.Trapster;

/// <summary>
/// Reporting a booby-trapped body (or a Trapster's own body, by setting) kills the reporter and no meeting starts. This runs on the
/// reporter's own client, before the report is sent. A Trapster can always report.
/// </summary>
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CmdReportDeadBody))]
public static class TrapsterReportPatch
{
    public static bool Prefix(PlayerControl __instance, [HarmonyArgument(0)] NetworkedPlayerInfo target)
    {
        if (!__instance.AmOwner || target == null || !__instance.Data || __instance.Data.IsDead || __instance.Data.Role is TrapsterRole)
        {
            return true;
        }

        var options = OptionGroupSingleton<TrapsterOptions>.Instance;
        var trapsterBody = options.TrapTrapsterBody && target.Role is TrapsterRole;
        if (!trapsterBody && !TrapsterUtilities.Trapped.Contains(target.PlayerId))
        {
            return true;
        }

        __instance.RpcSpringTrap(target.PlayerId, trapsterBody ? options.TrapConsecutiveTrapsterBodies : options.TrapConsecutiveBodies);
        return false;
    }
}
