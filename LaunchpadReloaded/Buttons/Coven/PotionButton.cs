using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Coven;
using LaunchpadRevamped.Roles.Coven;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Coven;

/// <summary>TOHO's Potion Master uses potions with the kill button. Launchpad's has a Potion button, and a second button switches potion.</summary>
public class PotionButton : BaseLaunchpadButton<PlayerControl>
{
    public override string Name => "launchpad.button.potion";
    public override float Cooldown => OptionGroupSingleton<PotionMasterOptions>.Instance.PotionCooldown;
    public override float EffectDuration => 0;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.PoisonButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is PotionMasterRole;

    public void RefreshName()
    {
        var key = PotionMasterUtilities.Mode == PotionMasterUtilities.Reveal ? "launchpad.potionMaster.reveal" : "launchpad.potionMaster.barrier";
        OverrideName(MiraLocaleManager.Get(key, key).ToUpperInvariant());
    }

    public override PlayerControl? GetTarget()
    {
        return PlayerControl.LocalPlayer.GetClosestPlayer(true, AbilityUtils.KillRange());
    }

    public override void SetOutline(bool active)
    {
        Target?.cosmetics.SetOutline(active, new Il2CppSystem.Nullable<Color>(LaunchpadPalette.PotionMasterColor));
    }

    protected override void OnClick()
    {
        if (Target == null)
        {
            return;
        }

        PlayerControl.LocalPlayer.RpcPotion(PotionMasterUtilities.Mode, Target.PlayerId);
        ResetTarget();
    }
}
