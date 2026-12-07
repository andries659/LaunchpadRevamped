using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Impostor;
using LaunchpadRevamped.Utilities;
using MiraAPI.Networking;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;

namespace LaunchpadRevamped.Networking.Roles;

public static class TrapsterRpc
{
    /// <summary>
    /// Sent by a player who tries to report a trapped body. Every client checks that the body really is trapped. The reporter's
    /// own client does the dying, and every client adds the reporter's body to the trapped list if the setting says so.
    /// </summary>
    [MethodRpc((uint)LaunchpadRpc.TrapsterSpring)]
    public static void RpcSpringTrap(this PlayerControl reporter, byte bodyId, bool trapReporterBody)
    {
        var body = AbilityUtils.GetPlayer(bodyId);
        var isTrapped = TrapsterUtilities.Trapped.Contains(bodyId) || (body && body!.Data && body.Data.Role is TrapsterRole);
        if (!isTrapped || reporter.Data.IsDead || reporter.Data.Role is TrapsterRole)
        {
            return;
        }

        if (trapReporterBody)
        {
            TrapsterUtilities.Trapped.Add(reporter.PlayerId);
        }

        if (reporter.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.trapster.sprung", "The body was booby-trapped!"), LaunchpadPalette.TrapsterColor);
            reporter.RpcCustomMurder(reporter, resetKillTimer: false, createDeadBody: true, teleportMurderer: false, showKillAnim: false);
        }
    }
}
