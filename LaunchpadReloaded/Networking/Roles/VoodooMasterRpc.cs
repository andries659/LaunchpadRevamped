using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Coven;
using LaunchpadRevamped.Roles.Coven;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;

namespace LaunchpadRevamped.Networking.Roles;

public static class VoodooMasterRpc
{
    /// <summary>
    /// Sent by a Voodoo Master who puts a doll on a player. Every client checks the sender, the target, the setting for dolling Coven
    /// members and how many dolls were made this round, then records the doll.
    /// </summary>
    [MethodRpc((uint)LaunchpadRpc.VoodooDoll)]
    public static void RpcVoodooDoll(this PlayerControl master, byte targetId)
    {
        if (master.Data.Role is not VoodooMasterRole)
        {
            master.KickForCheating();
            return;
        }

        var options = OptionGroupSingleton<VoodooMasterOptions>.Instance;
        var target = AbilityUtils.GetPlayer(targetId);
        if (master.Data.IsDead || !target || target == master || target!.Data.IsDead || target.Data.Disconnected
            || VoodooMasterUtilities.IsDoll(master.PlayerId, targetId))
        {
            return;
        }

        if (VoodooMasterUtilities.Made(master.PlayerId) >= (int)options.DollsPerRound)
        {
            if (master.AmOwner)
            {
                MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                    MiraLocaleManager.Get("launchpad.voodooMaster.noDolls"), LaunchpadPalette.VoodooMasterColor);
            }

            return;
        }

        if (CovenUtils.IsCoven(target) && !options.CanDollCoven)
        {
            if (master.AmOwner)
            {
                MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                    MiraLocaleManager.Get("launchpad.voodooMaster.noDollCoven"), LaunchpadPalette.VoodooMasterColor);
            }

            return;
        }

        VoodooMasterUtilities.AddDoll(master.PlayerId, targetId);
        if (master.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                LocaleFormat.Parsed("launchpad.voodooMaster.dolled", ("{name}", target.Data.PlayerName)), LaunchpadPalette.VoodooMasterColor);
        }
    }

    /// <summary>Sent by the host when a doll has taken a hit meant for the Voodoo Master. Removes it on every client.</summary>
    [MethodRpc((uint)LaunchpadRpc.VoodooConsume)]
    public static void RpcVoodooConsume(this PlayerControl master, byte dollId)
    {
        VoodooMasterUtilities.RemoveDoll(master.PlayerId, dollId);
        if (master.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.voodooMaster.saved"), LaunchpadPalette.VoodooMasterColor);
        }
    }
}
