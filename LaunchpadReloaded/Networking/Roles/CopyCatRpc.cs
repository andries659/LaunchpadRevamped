using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Crewmate;
using LaunchpadRevamped.Utilities;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;
using System.Collections.Generic;

namespace LaunchpadRevamped.Networking.Roles;

public static class CopyCatRpc
{
    /// <summary>
    /// Sent by a CopyCat who copies a player. Runs on every client, which all check the target and keep the list of copies.
    /// The host changes the role.
    /// </summary>
    [MethodRpc((uint)LaunchpadRpc.CopyCatCopy)]
    public static void RpcCopyRole(this PlayerControl copycat, byte targetId)
    {
        if (copycat.Data.Role is not CopyCatRole)
        {
            copycat.KickForCheating();
            return;
        }

        var target = AbilityUtils.GetPlayer(targetId);
        if (copycat.Data.IsDead || !target || target == copycat || target!.Data.IsDead || target.Data.Disconnected)
        {
            return;
        }

        var role = CopyCatUtilities.Resolve(target.Data.Role);
        if (role == null)
        {
            return;
        }

        CopyCatUtilities.Copied.Add(copycat.PlayerId);

        if (copycat.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.GetParsed("launchpad.copyCat.copied", new Dictionary<string, string>
                {
                    ["{role}"] = CopyCatUtilities.RoleName(role.Value),
                }),
                LaunchpadPalette.CopyCatColor);
        }

        if (AmongUsClient.Instance.AmHost)
        {
            copycat.RpcSetRole(role.Value, true);
        }
    }
}
