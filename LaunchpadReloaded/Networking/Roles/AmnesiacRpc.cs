using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Neutral;
using LaunchpadRevamped.Utilities;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;

namespace LaunchpadRevamped.Networking.Roles;

public static class AmnesiacRpc
{
    /// <summary>
    /// Sent by an Amnesiac who remembers a body. Every client checks that the sender really is an Amnesiac and that the body's role
    /// can be remembered, and the host changes the role.
    /// </summary>
    [MethodRpc((uint)LaunchpadRpc.AmnesiacRemember)]
    public static void RpcRemember(this PlayerControl amnesiac, byte bodyId)
    {
        if (amnesiac.Data.Role is not AmnesiacRole)
        {
            amnesiac.KickForCheating();
            return;
        }

        if (amnesiac.Data.IsDead || !AmnesiacUtilities.TryResolve(bodyId, out var role))
        {
            return;
        }

        if (amnesiac.AmOwner)
        {
            var name = RoleManager.Instance.GetRole(role) is { } behaviour ? AbilityUtils.RoleDisplayName(behaviour) : role.ToString();
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                LocaleFormat.Parsed("launchpad.amnesiac.remembered", ("{role}", name)), LaunchpadPalette.AmnesiacColor);
        }

        if (AmongUsClient.Instance.AmHost)
        {
            amnesiac.RpcSetRole(role, true);
        }
    }
}
