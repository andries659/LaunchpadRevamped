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

public class JailButton : BaseLaunchpadButton<PlayerControl>
{
    public override string Name => "launchpad.button.jail";
    public override float Cooldown => OptionGroupSingleton<JailerOptions>.Instance.JailCooldown;
    public override float EffectDuration => 0;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.SealButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is JailerRole;

    public override PlayerControl? GetTarget()
    {
        return PlayerControl.LocalPlayer.GetClosestPlayer(true, AbilityUtils.KillRange());
    }

    public override void SetOutline(bool active)
    {
        Target?.cosmetics.SetOutline(active, new Il2CppSystem.Nullable<Color>(LaunchpadPalette.JailerColor));
    }

    protected override void OnClick()
    {
        if (Target == null)
        {
            return;
        }

        if (JailerUtilities.HasTarget(PlayerControl.LocalPlayer.PlayerId))
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.jailer.alreadyJailed", "You already jailed someone this round."), LaunchpadPalette.JailerColor);
            return;
        }

        PlayerControl.LocalPlayer.RpcJail(Target.PlayerId);
        ResetTarget();
    }
}
