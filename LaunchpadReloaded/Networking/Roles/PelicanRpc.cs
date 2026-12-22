using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Neutral;
using LaunchpadRevamped.Utilities;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;
using System.Collections.Generic;

namespace LaunchpadRevamped.Networking.Roles;

public static class PelicanRpc
{
    /// <summary>
    /// Sent by a Pelican who swallows a player. Every client checks the sender and records it, and the host moves the player out of the
    /// map. Players in vents or on a moving platform cannot be swallowed.
    /// </summary>
    [MethodRpc((uint)LaunchpadRpc.PelicanEat)]
    public static void RpcPelicanEat(this PlayerControl pelican, byte targetId)
    {
        if (pelican.Data.Role is not PelicanRole)
        {
            pelican.KickForCheating();
            return;
        }

        var target = AbilityUtils.GetPlayer(targetId);
        if (pelican.Data.IsDead || !target || target == pelican || target!.Data.IsDead || target.Data.Disconnected
            || target.inVent || target.inMovingPlat || PelicanUtilities.IsEaten(targetId))
        {
            if (pelican.AmOwner)
            {
                MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                    MiraLocaleManager.Get("launchpad.pelican.cannotEat", "That player cannot be swallowed right now."), LaunchpadPalette.PelicanColor);
            }

            return;
        }

        if (!PelicanUtilities.Eaten.TryGetValue(pelican.PlayerId, out var swallowed))
        {
            swallowed = new HashSet<byte>();
            PelicanUtilities.Eaten[pelican.PlayerId] = swallowed;
        }

        swallowed.Add(targetId);

        if (AmongUsClient.Instance.AmHost)
        {
            target.NetTransform.RpcSnapTo(PelicanUtilities.BlackRoom());
        }

        if (pelican.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                LocaleFormat.Parsed("launchpad.pelican.ate", ("{name}", target.Data.PlayerName)), LaunchpadPalette.PelicanColor);
        }

        if (target.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.pelican.swallowed", "You were swallowed by the Pelican!"), LaunchpadPalette.PelicanColor);
        }
    }

    /// <summary>Sent by the host when a Pelican's swallowed players have been dealt with. Clears the list on every client.</summary>
    [MethodRpc((uint)LaunchpadRpc.PelicanRelease)]
    public static void RpcPelicanRelease(this PlayerControl sender, byte pelicanId)
    {
        PelicanUtilities.Eaten.Remove(pelicanId);
    }
}
