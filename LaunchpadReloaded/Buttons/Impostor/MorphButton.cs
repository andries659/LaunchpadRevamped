using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Impostor;
using LaunchpadRevamped.Roles.Impostor;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Impostor;

/// <summary>
/// Ported from TOHO (Morphling). Pick a player from the menu and look like them for a while. The kill button only works while
/// morphed. The disguise is a normal shapeshift, so every client shows it the same way.
/// </summary>
public class MorphButton : BaseLaunchpadButton
{
    public override string Name => "launchpad.button.morph";
    public override float Cooldown => OptionGroupSingleton<MorphlingOptions>.Instance.MorphCooldown;
    public override float EffectDuration => OptionGroupSingleton<MorphlingOptions>.Instance.MorphDuration;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.SwapButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is MorphlingRole;

    private bool _morphed;

    protected override void FixedUpdate(PlayerControl playerControl)
    {
        if (!EffectActive)
        {
            HudManager.Instance.KillButton.SetDisabled();
        }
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
                EffectActive = false;
                SetTimer(0);
                return;
            }

            _morphed = true;
            PlayerControl.LocalPlayer.RpcShapeshift(plr, false);
            playerMenu.Close();
        });
    }

    public override void OnEffectEnd()
    {
        var local = PlayerControl.LocalPlayer;
        if (_morphed && local)
        {
            _morphed = false;
            local.RpcShapeshift(local, false);
        }
    }
}
