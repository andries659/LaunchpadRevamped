using System.Collections.Generic;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Impostor;
using LaunchpadRevamped.Roles.Impostor;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Impostor;

public class KidnapButton : BaseLaunchpadButton<PlayerControl>
{
    public override string Name => "launchpad.button.kidnap";
    public override float Cooldown => OptionGroupSingleton<KidnapperOptions>.Instance.KidnapCooldown;
    public override float EffectDuration => 0;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.SealButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is KidnapperRole;

    public override PlayerControl? GetTarget()
    {
        return PlayerControl.LocalPlayer.GetClosestPlayer(true, AbilityUtils.KillRange());
    }

    public override bool IsTargetValid(PlayerControl? target)
    {
        return target != null && !target.Data.Role.IsImpostor;
    }

    public override void SetOutline(bool active)
    {
        Target?.cosmetics.SetOutline(active, new Il2CppSystem.Nullable<Color>(LaunchpadPalette.KidnapperColor));
    }

    protected override void OnClick()
    {
        if (Target == null)
        {
            return;
        }

        KidnapperUtilities.Marked = Target.PlayerId;
        MiraAPI.Utilities.Helpers.CreateAndShowNotification(
            MiraLocaleManager.GetParsed(
                "launchpad.kidnapper.marked",
                new Dictionary<string, string>
                {
                    { "{name}", Target.Data.PlayerName }
                }),
            LaunchpadPalette.KidnapperColor);
        ResetTarget();
    }
}
