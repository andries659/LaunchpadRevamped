using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Crewmate;
using LaunchpadRevamped.Utilities;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;
using System.Collections.Generic;

namespace LaunchpadRevamped.Networking.Roles;

public static class JailerRpc
{
    /// <summary>Sent by a Jailer who jails a player. Runs on every client. A Jailer can only have one jail at a time.</summary>
    [MethodRpc((uint)LaunchpadRpc.JailerJail)]
    public static void RpcJail(this PlayerControl jailer, byte targetId)
    {
        if (jailer.Data.Role is not JailerRole)
        {
            jailer.KickForCheating();
            return;
        }

        var target = AbilityUtils.GetPlayer(targetId);
        if (jailer.Data.IsDead || JailerUtilities.HasTarget(jailer.PlayerId) || !target || target == jailer
            || target!.Data.IsDead || target.Data.Disconnected)
        {
            return;
        }

        JailerUtilities.Targets[jailer.PlayerId] = targetId;
        if (jailer.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.jailer.success", "Player jailed!"), LaunchpadPalette.JailerColor);
        }
    }

    /// <summary>Sent by the host after a meeting. Clears the jail for everyone and sets how many executions are left.</summary>
    [MethodRpc((uint)LaunchpadRpc.JailerReset)]
    public static void RpcJailerReset(this PlayerControl jailer, int usesLeft)
    {
        JailerUtilities.Targets.Remove(jailer.PlayerId);
        JailerUtilities.SetUses(jailer.PlayerId, usesLeft);

        if (jailer.AmOwner && jailer.Data.Role is JailerRole && !jailer.Data.IsDead)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.GetParsed("launchpad.jailer.usesLeft", new Dictionary<string, string>
            {
                ["{uses}"] = usesLeft.ToString(),
            }), LaunchpadPalette.JailerColor);
        }
    }
}
