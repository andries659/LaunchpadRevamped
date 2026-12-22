using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Neutral;
using LaunchpadRevamped.Roles.Neutral;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;

namespace LaunchpadRevamped.Networking.Roles;

public static class GlitchRpc
{
    /// <summary>Sent by a Glitch who hacks a player. Every client checks the sender and starts the hack's clock.</summary>
    [MethodRpc((uint)LaunchpadRpc.GlitchHack)]
    public static void RpcGlitchHack(this PlayerControl glitch, byte targetId)
    {
        if (glitch.Data.Role is not GlitchRole)
        {
            glitch.KickForCheating();
            return;
        }

        var target = AbilityUtils.GetPlayer(targetId);
        if (glitch.Data.IsDead || !target || target == glitch || target!.Data.IsDead || target.Data.Disconnected)
        {
            return;
        }

        GlitchUtilities.Hack(targetId, OptionGroupSingleton<GlitchOptions>.Instance.HackDuration);

        if (target.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.glitch.hacked", "The Glitch hacked you! You cannot report, kill or use vents."), LaunchpadPalette.GlitchColor);
        }

        if (glitch.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                LocaleFormat.Parsed("launchpad.glitch.hackedTarget", ("{name}", target.Data.PlayerName)), LaunchpadPalette.GlitchColor);
        }
    }
}
