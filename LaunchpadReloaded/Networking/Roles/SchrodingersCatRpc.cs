using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Neutral;
using LaunchpadRevamped.Utilities;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;

namespace LaunchpadRevamped.Networking.Roles;

public static class SchrodingersCatRpc
{
    /// <summary>Sent by the host when someone tries to kill a Cat that has no team yet. Every client records the new team.</summary>
    [MethodRpc((uint)LaunchpadRpc.CatBind)]
    public static void RpcCatBind(this PlayerControl cat, byte killerId)
    {
        var killer = AbilityUtils.GetPlayer(killerId);
        if (cat.Data.Role is not SchrodingersCatRole || SchrodingersCatUtilities.IsBound(cat.PlayerId) || !killer || killer == cat)
        {
            return;
        }

        SchrodingersCatUtilities.Bind(cat.PlayerId, killerId);

        if (cat.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                LocaleFormat.Parsed("launchpad.cat.bound", ("{name}", killer!.Data.PlayerName)), LaunchpadPalette.SchrodingersCatColor);
        }

        if (killer!.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.cat.found", "You found a Cat! It is on your team now."), LaunchpadPalette.SchrodingersCatColor);

            // Like any blocked attack, the killer's cooldown starts again.
            if (killer.Data && ModifierHelpers.HasVanillaKillButton(killer.Data.Role))
            {
                KillCooldownOverride.Set(killer, ModifierHelpers.BaseKillCooldown);
            }
        }
    }
}
