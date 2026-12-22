using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Coven;
using LaunchpadRevamped.Roles.Coven;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Coven;

/// <summary>TOHO's Witch Doctor enchants with the kill button. Launchpad's has a button of its own, with a limited number of uses.</summary>
public class EnchantButton : BaseLaunchpadButton<PlayerControl>
{
    public override string Name => "launchpad.button.enchant";
    public override float Cooldown => OptionGroupSingleton<WitchDoctorOptions>.Instance.EnchantCooldown;
    public override float EffectDuration => 0;
    public override int MaxUses => (int)OptionGroupSingleton<WitchDoctorOptions>.Instance.Recruits;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.PoisonButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is WitchDoctorRole;

    // The closest player who is not already part of the Coven (an enchanted player counts as Coven).
    public override PlayerControl? GetTarget()
    {
        return CovenUtils.ClosestTarget(Distance);
    }

    public override void SetOutline(bool active)
    {
        Target?.cosmetics.SetOutline(active, new Il2CppSystem.Nullable<Color>(LaunchpadPalette.WitchDoctorColor));
    }

    protected override void OnClick()
    {
        if (Target == null)
        {
            return;
        }

        PlayerControl.LocalPlayer.RpcWitchEnchant(Target.PlayerId);
        ResetTarget();
    }
}
