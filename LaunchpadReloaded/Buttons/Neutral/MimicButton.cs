using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Neutral;
using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Neutral;

/// <summary>Pick a player from the menu and look like them for a while. A normal shapeshift, so every client shows it the same way.</summary>
public class MimicButton : BaseLaunchpadButton
{
    public override string Name => "launchpad.button.glitchMimic";
    public override float Cooldown => OptionGroupSingleton<GlitchOptions>.Instance.MimicCooldown;
    public override float EffectDuration => OptionGroupSingleton<GlitchOptions>.Instance.MimicDuration;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.SwapButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is GlitchRole;

    private bool _mimicking;

    protected override void OnClick()
    {
        SetTimerPaused(true);

        var playerMenu = CustomPlayerMenu.Create();
        playerMenu.Begin(plr => !plr.AmOwner && !plr.Data.IsDead && !plr.Data.Disconnected, plr =>
        {
            SetTimerPaused(false);

            if (plr == null)
            {
                EffectActive = false;
                SetTimer(0);
                return;
            }

            _mimicking = true;
            PlayerControl.LocalPlayer.RpcShapeshift(plr, false);
            playerMenu.Close();
        });
    }

    public override void OnEffectEnd()
    {
        var local = PlayerControl.LocalPlayer;
        if (_mimicking && local)
        {
            _mimicking = false;
            local.RpcShapeshift(local, false);
        }
    }
}
