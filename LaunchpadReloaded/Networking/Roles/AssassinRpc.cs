using LaunchpadRevamped.Features;
using LaunchpadRevamped.Utilities;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;

namespace LaunchpadRevamped.Networking.Roles;

public static class AssassinRpc
{
    /// <summary>Sent by the host after the Assassin's first kill. Only tells the Assassin which side they ended up on.</summary>
    [MethodRpc((uint)LaunchpadRpc.AssassinResult)]
    public static void RpcAssassinResult(this PlayerControl assassin, byte outcome)
    {
        if (!assassin.AmOwner || outcome > (byte)AssassinUtilities.Outcome.Neutral)
        {
            return;
        }

        var key = (AssassinUtilities.Outcome)outcome switch
        {
            AssassinUtilities.Outcome.Impostor => "launchpad.assassin.impostor",
            AssassinUtilities.Outcome.Sheriff => "launchpad.assassin.sheriff",
            _ => "launchpad.assassin.neutral",
        };
        MiraAPI.Utilities.Helpers.CreateAndShowNotification(MiraLocaleManager.Get(key), LaunchpadPalette.AssassinColor);
    }
}
