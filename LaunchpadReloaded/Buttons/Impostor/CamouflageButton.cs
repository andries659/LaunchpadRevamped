using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Impostor;
using LaunchpadRevamped.Roles.Impostor;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Impostor;

public class CamouflageButton : BaseLaunchpadButton
{
    public override string Name => "launchpad.button.camouflage";
    public override float Cooldown => OptionGroupSingleton<CamouflagerOptions>.Instance.CamouflageCooldown;
    public override float EffectDuration => OptionGroupSingleton<CamouflagerOptions>.Instance.CamouflageDuration;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.HackButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is CamouflagerRole;

    public override bool CanUse()
    {
        return base.CanUse() && !CamouflageUtilities.Active;
    }

    protected override void OnClick()
    {
        PlayerControl.LocalPlayer.RpcCamouflage(true);
    }

    public override void OnEffectEnd()
    {
        var local = PlayerControl.LocalPlayer;
        if (local && CamouflageUtilities.OwnerId == local.PlayerId)
        {
            local.RpcCamouflage(false);
        }
    }
}
