using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Coven;
using LaunchpadRevamped.Utilities;
using MiraAPI.Hud;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Coven;

public class PotionSwitchButton : BaseLaunchpadButton
{
    public override string Name => "launchpad.button.potionSwitch";
    public override float Cooldown => 0.5f;
    public override float EffectDuration => 0;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.SwapButton;
    public override bool TimerAffectedByPlayer => false;
    public override bool AffectedByHack => false;

    public override bool Enabled(RoleBehaviour? role) => role is PotionMasterRole;

    protected override void OnClick()
    {
        PotionMasterUtilities.Mode = PotionMasterUtilities.Mode == PotionMasterUtilities.Reveal
            ? PotionMasterUtilities.Barrier
            : PotionMasterUtilities.Reveal;

        CustomButtonSingleton<PotionButton>.Instance.RefreshName();
        var key = PotionMasterUtilities.Mode == PotionMasterUtilities.Reveal ? "launchpad.potionMaster.reveal" : "launchpad.potionMaster.barrier";
        MiraAPI.Utilities.Helpers.CreateAndShowNotification(
            LocaleFormat.Parsed("launchpad.potionMaster.switched", ("{potion}", MiraLocaleManager.Get(key))), LaunchpadPalette.PotionMasterColor);
    }
}
