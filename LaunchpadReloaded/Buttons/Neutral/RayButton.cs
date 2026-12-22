using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Neutral;
using LaunchpadRevamped.Roles.Neutral;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Neutral;

/// <summary>Pick any living player from the menu and fire a random ray at them. Once per round.</summary>
public class RayButton : BaseLaunchpadButton
{
    public override string Name => "launchpad.button.ray";
    public override float Cooldown => OptionGroupSingleton<BeholderOptions>.Instance.RayCooldown;
    public override float EffectDuration => 0;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.GazeButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is BeholderRole;

    public override bool CanUse()
    {
        return base.CanUse() && !BeholderUtilities.Used.Contains(PlayerControl.LocalPlayer.PlayerId)
               && BeholderUtilities.EnabledRays().Length > 0;
    }

    protected override void OnClick()
    {
        SetTimerPaused(true);

        var playerMenu = CustomPlayerMenu.Create();
        playerMenu.Begin(plr => !plr.AmOwner && !plr.Data.IsDead && !plr.Data.Disconnected, plr =>
        {
            SetTimerPaused(false);

            if (plr == null)
            {
                SetTimer(0);
                return;
            }

            PlayerControl.LocalPlayer.RpcBeholderUse(plr.PlayerId);
            playerMenu.Close();
        });
    }
}
