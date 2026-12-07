using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Impostor;
using LaunchpadRevamped.Roles.Impostor;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Impostor;

public class EscapeButton : BaseLaunchpadButton
{
    public override string Name => "launchpad.button.escape";

    // Like TOHO, there is only a short wait before marking. The longer cooldown comes between marking and teleporting back.
    public override float Cooldown => EscapistUtilities.Mark.HasValue ? OptionGroupSingleton<EscapistOptions>.Instance.EscapeCooldown : 1f;
    public override float EffectDuration => 0;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.HideButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is EscapistRole;

    public override bool CanUse()
    {
        return base.CanUse() && !PlayerControl.LocalPlayer.inVent;
    }

    public void RefreshName()
    {
        var key = EscapistUtilities.Mark.HasValue ? "launchpad.button.escapeReturn" : Name;
        OverrideName(MiraLocaleManager.Get(key, key).ToUpperInvariant());
    }

    protected override void OnClick()
    {
        var local = PlayerControl.LocalPlayer;
        if (EscapistUtilities.Mark is { } position)
        {
            EscapistUtilities.Mark = null;
            local.NetTransform.RpcSnapTo(position);
        }
        else
        {
            EscapistUtilities.Mark = local.GetTruePosition();
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.escapist.marked", "Position marked!"), LaunchpadPalette.EscapistColor);
        }

        RefreshName();
    }
}
