using LaunchpadRevamped.Features;
using LaunchpadRevamped.Modifiers;
using LaunchpadRevamped.Roles.Coven;
using LaunchpadRevamped.Utilities;
using MiraAPI.Modifiers;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;

namespace LaunchpadRevamped.Networking.Roles;

public static class WitchDoctorRpc
{
    /// <summary>
    /// Sent by a Witch Doctor who enchants a player. Every client checks the sender and the target. The host adds the Enchanted
    /// modifier, which MiraAPI then spreads to everyone.
    /// </summary>
    [MethodRpc((uint)LaunchpadRpc.WitchEnchant)]
    public static void RpcWitchEnchant(this PlayerControl witch, byte targetId)
    {
        if (witch.Data.Role is not WitchDoctorRole)
        {
            witch.KickForCheating();
            return;
        }

        var target = AbilityUtils.GetPlayer(targetId);
        if (witch.Data.IsDead || !target || target == witch || target!.Data.IsDead || target.Data.Disconnected || CovenUtils.IsCoven(target))
        {
            return;
        }

        if (AmongUsClient.Instance.AmHost)
        {
            target.RpcAddModifier<EnchantedModifier>();
        }

        if (witch.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                LocaleFormat.Parsed("launchpad.witchDoctor.enchanted", ("{name}", target.Data.PlayerName)), LaunchpadPalette.WitchDoctorColor);
        }

        if (target.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.witchDoctor.youAreEnchanted"), LaunchpadPalette.WitchDoctorColor);
        }
    }
}
