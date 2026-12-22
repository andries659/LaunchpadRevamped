using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Neutral;
using LaunchpadRevamped.Roles.Neutral;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using UnityEngine;
using Helpers = LaunchpadRevamped.Utilities.Helpers;

namespace LaunchpadRevamped.Buttons.Neutral;

/// <summary>
/// TOHO's Vulture eats a body by pressing the report button. Launchpad's Vulture uses a button next to the body instead (like the
/// Reaper), and the normal report button keeps working. Limited per round.
/// </summary>
public class EatButton : BaseLaunchpadButton<DeadBody>
{
    public override string Name => "launchpad.button.eat";
    public override float Cooldown => OptionGroupSingleton<VultureOptions>.Instance.EatCooldown;
    public override float EffectDuration => 0;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.SoulButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is VultureRole;

    public override bool CanUse()
    {
        return base.CanUse() && VultureUtilities.EatenThisRound < (int)OptionGroupSingleton<VultureOptions>.Instance.MaxEatenPerRound;
    }

    public override DeadBody? GetTarget()
    {
        return PlayerControl.LocalPlayer.GetNearestObjectOfType<DeadBody>(Distance, Helpers.BodyFilter2D, "DeadBody", IsTargetValid);
    }

    public override bool IsTargetValid(DeadBody? target)
    {
        return target != null && target.GetCacheComponent() is { hidden: false };
    }

    public override void SetOutline(bool active)
    {
        if (Target == null)
        {
            return;
        }

        foreach (var renderer in Target.bodyRenderers)
        {
            renderer.UpdateOutline(active ? LaunchpadPalette.VultureColor : null);
        }
    }

    protected override void OnClick()
    {
        if (Target == null)
        {
            return;
        }

        VultureUtilities.EatenThisRound++;
        PlayerControl.LocalPlayer.RpcEatBody(Target.ParentId);
        ResetTarget();
    }
}
