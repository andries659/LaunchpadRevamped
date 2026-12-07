using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Crewmate;
using LaunchpadRevamped.Roles.Crewmate;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using UnityEngine;
using Helpers = LaunchpadRevamped.Utilities.Helpers;

namespace LaunchpadRevamped.Buttons.Crewmate;

/// <summary>
/// TOHO's Bastion plants a bomb by entering a vent. Launchpad's Bastion does it with a button next to a vent, like the
/// Sealer's seal button. Whoever else enters that vent dies.
/// </summary>
public class BombVentButton : BaseLaunchpadButton<Vent>
{
    public override string Name => "launchpad.button.bombVent";
    public override float Cooldown => OptionGroupSingleton<BastionOptions>.Instance.BombCooldown;
    public override float EffectDuration => 0;
    public override int MaxUses => (int)OptionGroupSingleton<BastionOptions>.Instance.MaxBombs;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.BombButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;
    public override float Distance => 1f;

    public override bool Enabled(RoleBehaviour? role) => role is BastionRole;

    public override Vent? GetTarget()
    {
        return PlayerControl.LocalPlayer.GetNearestObjectOfType<Vent>(Distance, Helpers.BodyFilter2D);
    }

    public override bool IsTargetValid(Vent? target)
    {
        return target != null && target.enabled && !BastionUtilities.BombedVents.ContainsKey(target.Id);
    }

    public override void SetOutline(bool active)
    {
        Target?.myRend.UpdateOutline(active ? LaunchpadPalette.BastionColor : null);
    }

    /// <summary>Gives uses back or adds new ones (tasks completed).</summary>
    public void AddUses(int amount)
    {
        UsesLeft += amount;
        Button?.SetUsesRemaining(UsesLeft);
    }

    protected override void OnClick()
    {
        if (Target == null)
        {
            return;
        }

        PlayerControl.LocalPlayer.RpcBombVent(Target.Id);
        ResetTarget();
    }
}
