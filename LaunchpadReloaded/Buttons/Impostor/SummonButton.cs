using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Impostor;
using LaunchpadRevamped.Roles.Impostor;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Networking;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Impostor;

/// <summary>Pulls the marked player to the Kidnapper and kills them. Each use is spent only when there is a marked player.</summary>
public class SummonButton : BaseLaunchpadButton
{
    public override string Name => "launchpad.button.summon";
    public override float Cooldown => 1f;
    public override float EffectDuration => 0;
    public override int MaxUses => (int)OptionGroupSingleton<KidnapperOptions>.Instance.KidnapUses;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.CallButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is KidnapperRole;

    public override bool CanUse()
    {
        return base.CanUse() && KidnapperUtilities.MarkedPlayer != null && !PlayerControl.LocalPlayer.inVent;
    }

    protected override void OnClick()
    {
        var local = PlayerControl.LocalPlayer;
        var victim = KidnapperUtilities.MarkedPlayer;
        KidnapperUtilities.Marked = KidnapperUtilities.None;

        if (victim == null)
        {
            // The marked player died or left, so nothing was used.
            if (LimitedUses)
            {
                UsesLeft++;
                Button?.SetUsesRemaining(UsesLeft);
            }

            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.kidnapper.noTarget", "Your marked player is no longer available."), LaunchpadPalette.KidnapperColor);
            return;
        }

        victim.NetTransform.RpcSnapTo(local.GetTruePosition());
        local.RpcCustomMurder(victim, resetKillTimer: false, teleportMurderer: false);
    }
}
