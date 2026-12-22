using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Coven;
using LaunchpadRevamped.Utilities;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;
using UnityEngine;

namespace LaunchpadRevamped.Networking.Roles;

public static class PotionMasterRpc
{
    private static void Notify(string text)
    {
        MiraAPI.Utilities.Helpers.CreateAndShowNotification(text, LaunchpadPalette.PotionMasterColor);
    }

    /// <summary>
    /// Sent by a Potion Master who uses the selected potion on a player. Every client checks the sender, the target and how many potions
    /// are left, then records it the same way. Reveal shows the player's role to the Potion Master, Barrier marks them as protected.
    /// </summary>
    [MethodRpc((uint)LaunchpadRpc.PotionUse)]
    public static void RpcPotion(this PlayerControl master, byte mode, byte targetId)
    {
        if (master.Data.Role is not PotionMasterRole)
        {
            master.KickForCheating();
            return;
        }

        var target = AbilityUtils.GetPlayer(targetId);
        if (master.Data.IsDead || !target || target == master || target!.Data.IsDead || target.Data.Disconnected
            || mode > PotionMasterUtilities.Barrier)
        {
            return;
        }

        var masterId = master.PlayerId;
        if (mode == PotionMasterUtilities.Reveal)
        {
            if (CovenUtils.IsCoven(target))
            {
                if (master.AmOwner)
                {
                    Notify(MiraLocaleManager.Get("launchpad.potionMaster.revealCoven"));
                }

                return;
            }

            if (PotionMasterUtilities.Has(PotionMasterUtilities.Reveals, masterId, targetId))
            {
                return;
            }
        }
        else if (PotionMasterUtilities.Has(PotionMasterUtilities.Barriers, masterId, targetId))
        {
            return;
        }

        if (PotionMasterUtilities.Left(masterId, mode) <= 0)
        {
            if (master.AmOwner)
            {
                Notify(MiraLocaleManager.Get("launchpad.potionMaster.none"));
            }

            return;
        }

        PotionMasterUtilities.Use(masterId, mode, targetId);

        if (mode == PotionMasterUtilities.Reveal)
        {
            // Only the Potion Master sees the role.
            RoleTagUtilities.Add(target, PotionMasterUtilities.TagName("Reveal", masterId), AbilityUtils.RoleDisplayName(target.Data.Role),
                LaunchpadPalette.PotionMasterColor, _ => PlayerControl.LocalPlayer && PlayerControl.LocalPlayer.PlayerId == masterId);
            if (master.AmOwner)
            {
                Notify(LocaleFormat.Parsed("launchpad.potionMaster.revealed", ("{name}", target.Data.PlayerName), ("{role}", AbilityUtils.RoleDisplayName(target.Data.Role))));
            }
        }
        else
        {
            // The Potion Master and the Coven see who is protected.
            RoleTagUtilities.Add(target, PotionMasterUtilities.TagName("Barrier", masterId), "✚", LaunchpadPalette.PotionMasterColor, _ =>
            {
                var local = PlayerControl.LocalPlayer;
                return local && local.Data && (local.Data.IsDead || local.PlayerId == masterId || CovenUtils.IsCoven(local));
            });
            if (master.AmOwner)
            {
                Notify(LocaleFormat.Parsed("launchpad.potionMaster.protected", ("{name}", target.Data.PlayerName)));
            }
        }
    }

    /// <summary>Sent by the host to an attacker whose attack on a protected player was blocked: their kill cooldown starts again.</summary>
    [MethodRpc((uint)LaunchpadRpc.PotionBlocked)]
    public static void RpcPotionBlocked(this PlayerControl killer)
    {
        if (!killer.AmOwner)
        {
            return;
        }

        Notify(MiraLocaleManager.Get("launchpad.potionMaster.blocked"));
        if (killer.Data && ModifierHelpers.HasVanillaKillButton(killer.Data.Role))
        {
            KillCooldownOverride.Set(killer, ModifierHelpers.BaseKillCooldown);
        }
    }
}
