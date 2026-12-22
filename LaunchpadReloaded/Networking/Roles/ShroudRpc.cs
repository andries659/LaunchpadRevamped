using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Neutral;
using LaunchpadRevamped.Utilities;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;

namespace LaunchpadRevamped.Networking.Roles;

public static class ShroudRpc
{
    /// <summary>Sent by a Shroud who shrouds a player. Every client checks the sender and records it.</summary>
    [MethodRpc((uint)LaunchpadRpc.ShroudMark)]
    public static void RpcShroud(this PlayerControl shroud, byte targetId)
    {
        if (shroud.Data.Role is not ShroudRole)
        {
            shroud.KickForCheating();
            return;
        }

        var target = AbilityUtils.GetPlayer(targetId);
        if (shroud.Data.IsDead || !target || target == shroud || target!.Data.IsDead || target.Data.Disconnected
            || target.Data.Role is ShroudRole || ShroudUtilities.Shrouded.ContainsKey(targetId))
        {
            return;
        }

        ShroudUtilities.Shrouded[targetId] = shroud.PlayerId;
        if (shroud.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                LocaleFormat.Parsed("launchpad.shroud.shrouded", ("{name}", target.Data.PlayerName)), LaunchpadPalette.ShroudColor);
        }
    }

    /// <summary>Sent by the host when a shroud is used up or no longer matters. Runs on every client.</summary>
    [MethodRpc((uint)LaunchpadRpc.ShroudClear)]
    public static void RpcShroudClear(this PlayerControl sender, byte shroudedId)
    {
        ShroudUtilities.Shrouded.Remove(shroudedId);
    }
}
