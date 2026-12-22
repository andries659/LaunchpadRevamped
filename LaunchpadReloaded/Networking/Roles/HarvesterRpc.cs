using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Coven;
using LaunchpadRevamped.Utilities;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;
using System.Collections.Generic;

namespace LaunchpadRevamped.Networking.Roles;

public static class HarvesterRpc
{
    /// <summary>
    /// Sent by a Harvester who picks a player for the modifier swap. Every client checks the sender and records the pick. Two picks make
    /// a swap, which the host does when the next meeting starts.
    /// </summary>
    [MethodRpc((uint)LaunchpadRpc.HarvesterSelect)]
    public static void RpcHarvesterSelect(this PlayerControl harvester, byte targetId)
    {
        if (harvester.Data.Role is not HarvesterRole)
        {
            harvester.KickForCheating();
            return;
        }

        var target = AbilityUtils.GetPlayer(targetId);
        if (harvester.Data.IsDead || !target || target!.Data.IsDead || target.Data.Disconnected)
        {
            return;
        }

        if (!HarvesterUtilities.Picks.TryGetValue(harvester.PlayerId, out var list))
        {
            list = new List<byte>();
            HarvesterUtilities.Picks[harvester.PlayerId] = list;
        }

        if (list.Count >= 2 || list.Contains(targetId))
        {
            if (harvester.AmOwner)
            {
                MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                    MiraLocaleManager.Get("launchpad.harvester.full"), LaunchpadPalette.HarvesterColor);
            }

            return;
        }

        list.Add(targetId);
        if (harvester.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                LocaleFormat.Parsed("launchpad.harvester.added", ("{name}", target.Data.PlayerName)), LaunchpadPalette.HarvesterColor);
        }
    }
}
