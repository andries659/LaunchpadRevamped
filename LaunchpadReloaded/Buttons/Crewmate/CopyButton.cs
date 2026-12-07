using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Crewmate;
using LaunchpadRevamped.Roles.Crewmate;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Crewmate;

public class CopyButton : BaseLaunchpadButton<PlayerControl>
{
    public override string Name => "launchpad.button.copy";
    public override float Cooldown => OptionGroupSingleton<CopyCatOptions>.Instance.CopyCooldown;
    public override float EffectDuration => 0;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.SwapButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is CopyCatRole;

    public override PlayerControl? GetTarget()
    {
        return PlayerControl.LocalPlayer.GetClosestPlayer(true, AbilityUtils.KillRange());
    }

    public override void SetOutline(bool active)
    {
        Target?.cosmetics.SetOutline(active, new Il2CppSystem.Nullable<Color>(LaunchpadPalette.CopyCatColor));
    }

    protected override void OnClick()
    {
        if (Target == null)
        {
            return;
        }

        if (CopyCatUtilities.Resolve(Target.Data.Role) == null)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.copyCat.cannotCopy", "That role cannot be copied."), LaunchpadPalette.CopyCatColor);
            return;
        }

        PlayerControl.LocalPlayer.RpcCopyRole(Target.PlayerId);
        ResetTarget();
    }
}
