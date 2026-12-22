using LaunchpadRevamped.Features;
using LaunchpadRevamped.GameOver;
using LaunchpadRevamped.Options.Roles.Neutral;
using LaunchpadRevamped.Roles.Neutral;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameEnd;
using MiraAPI.GameOptions;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;

namespace LaunchpadRevamped.Networking.Roles;

public static class VultureRpc
{
    /// <summary>
    /// Sent by a Vulture who eats a body. Every client checks the sender, hides the body (so nobody can report it) and counts it.
    /// Only the host ends the game when the Vulture has eaten enough.
    /// </summary>
    [MethodRpc((uint)LaunchpadRpc.VultureEat)]
    public static void RpcEatBody(this PlayerControl vulture, byte bodyId)
    {
        if (vulture.Data.Role is not VultureRole)
        {
            vulture.KickForCheating();
            return;
        }

        var body = MiraAPI.Utilities.Helpers.GetBodyById(bodyId);
        if (vulture.Data.IsDead || body == null || !body || body.GetCacheComponent().hidden)
        {
            return;
        }

        body.GetCacheComponent().SetVisibility(false);
        var eaten = VultureUtilities.AddEaten(vulture.PlayerId);

        if (vulture.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                LocaleFormat.Parsed("launchpad.vulture.ate", ("{eaten}", eaten.ToString()),
                    ("{total}", OptionGroupSingleton<VultureOptions>.Instance.BodiesToWin.ToString())), LaunchpadPalette.VultureColor);
        }

        if (AmongUsClient.Instance.AmHost && eaten >= OptionGroupSingleton<VultureOptions>.Instance.BodiesToWin)
        {
            CustomGameOver.Trigger<VultureGameOver>([vulture.Data]);
        }
    }
}
