using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Crewmate;
using LaunchpadRevamped.Roles.Crewmate;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Crewmate;

public class RecruitButton : BaseLaunchpadButton<PlayerControl>
{
    public override string Name => "launchpad.button.recruit";
    public override float Cooldown => OptionGroupSingleton<ChiefOfPoliceOptions>.Instance.RecruitCooldown;
    public override float EffectDuration => 0;
    public override int MaxUses => 1;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.CallButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is ChiefOfPoliceRole;

    public override PlayerControl? GetTarget()
    {
        return PlayerControl.LocalPlayer.GetClosestPlayer(true, AbilityUtils.KillRange());
    }

    public override void SetOutline(bool active)
    {
        Target?.cosmetics.SetOutline(active, new Il2CppSystem.Nullable<Color>(LaunchpadPalette.ChiefOfPoliceColor));
    }

    /// <summary>Gives a use back, for a recruit that did not happen.</summary>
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

        PlayerControl.LocalPlayer.RpcChiefRecruit(Target.PlayerId);
        ResetTarget();
    }
}
