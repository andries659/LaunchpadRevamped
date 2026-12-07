using System.Linq;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Crewmate;
using LaunchpadRevamped.Utilities;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;

namespace LaunchpadRevamped.Networking.Roles;

public static class BastionRpc
{
    /// <summary>Sent by a Bastion who plants a bomb. Runs on every client so all of them know which vents are bombed.</summary>
    [MethodRpc((uint)LaunchpadRpc.BastionBomb)]
    public static void RpcBombVent(this PlayerControl bastion, int ventId)
    {
        if (bastion.Data.Role is not BastionRole)
        {
            bastion.KickForCheating();
            return;
        }

        if (bastion.Data.IsDead || !ShipStatus.Instance || ShipStatus.Instance.AllVents.All(vent => vent.Id != ventId))
        {
            return;
        }

        BastionUtilities.BombedVents[ventId] = bastion.PlayerId;
        if (bastion.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.bastion.planted", "Bomb planted!"), LaunchpadPalette.BastionColor);
        }
    }

    /// <summary>
    /// Sent by the host when someone sets off a bomb. It only takes effect if that bomb really exists, and it removes it on
    /// every client. The kill itself is done by the host.
    /// </summary>
    [MethodRpc((uint)LaunchpadRpc.BastionDetonate)]
    public static void RpcDetonate(this PlayerControl bastion, byte victimId, int ventId)
    {
        if (!BastionUtilities.BombedVents.TryGetValue(ventId, out var owner) || owner != bastion.PlayerId)
        {
            return;
        }

        BastionUtilities.BombedVents.Remove(ventId);

        if (bastion.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.bastion.triggered", "Someone triggered one of your bombs!"), LaunchpadPalette.BastionColor);
        }

        var victim = AbilityUtils.GetPlayer(victimId);
        if (victim && victim!.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.bastion.bombed", "You entered a bombed vent!"), LaunchpadPalette.BastionColor);
        }
    }
}
