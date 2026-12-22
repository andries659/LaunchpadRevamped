using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Coven;
using LaunchpadRevamped.Roles.Coven;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Coven;

public class DollButton : BaseLaunchpadButton<PlayerControl>
{
    public override string Name => "launchpad.button.doll";
    public override float Cooldown => OptionGroupSingleton<VoodooMasterOptions>.Instance.VoodooCooldown;
    public override float EffectDuration => 0;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.HexButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is VoodooMasterRole;

    public override bool CanUse()
    {
        return base.CanUse()
               && VoodooMasterUtilities.Made(PlayerControl.LocalPlayer.PlayerId) < (int)OptionGroupSingleton<VoodooMasterOptions>.Instance.DollsPerRound;
    }

    public override PlayerControl? GetTarget()
    {
        return PlayerControl.LocalPlayer.GetClosestPlayer(true, AbilityUtils.KillRange());
    }

    public override bool IsTargetValid(PlayerControl? target)
    {
        return target != null && !VoodooMasterUtilities.IsDoll(PlayerControl.LocalPlayer.PlayerId, target.PlayerId);
    }

    public override void SetOutline(bool active)
    {
        Target?.cosmetics.SetOutline(active, new Il2CppSystem.Nullable<Color>(LaunchpadPalette.VoodooMasterColor));
    }

    protected override void OnClick()
    {
        if (Target == null)
        {
            return;
        }

        PlayerControl.LocalPlayer.RpcVoodooDoll(Target.PlayerId);
        ResetTarget();
    }
}
