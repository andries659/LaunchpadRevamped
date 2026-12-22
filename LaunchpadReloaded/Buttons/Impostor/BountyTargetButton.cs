using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Impostor;
using LaunchpadRevamped.Roles.Impostor;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Impostor;

/// <summary>
/// Not a real ability. It shows the current target's name (TOHO shows it as text) and draws an arrow to them, and it keeps the
/// target timer running. It is greyed out and cannot be pressed.
/// </summary>
public class BountyTargetButton : BaseLaunchpadButton
{
    public override string Name => "launchpad.button.bountyTarget";
    public override float Cooldown => 0;
    public override float EffectDuration => 0;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.InvestigateButton;
    public override bool TimerAffectedByPlayer => false;
    public override bool AffectedByHack => false;

    public override bool Enabled(RoleBehaviour? role) => role is BountyHunterRole;

    public override bool CanUse() => false;

    protected override void OnClick()
    {
        // Nothing to do: this button only shows information and is never usable.
    }

    private ArrowBehaviour? _arrow;
    private byte _shownTarget = BountyHunterUtilities.None;

    protected override void FixedUpdate(PlayerControl playerControl)
    {
        BountyHunterUtilities.Tick(Time.fixedDeltaTime);

        var target = BountyHunterUtilities.TargetPlayer;
        var targetId = target ? target!.PlayerId : BountyHunterUtilities.None;
        if (targetId != _shownTarget)
        {
            _shownTarget = targetId;
            var prefix = MiraLocaleManager.Get("launchpad.bountyHunter.target", "Target");
            OverrideName(target ? $"{prefix}: {target!.Data.PlayerName}".ToUpperInvariant() : MiraLocaleManager.Get(Name, "Bounty").ToUpperInvariant());
        }

        var showArrow = target && !MeetingHud.Instance && OptionGroupSingleton<BountyHunterOptions>.Instance.ShowTargetArrow;
        if (!showArrow)
        {
            if (_arrow)
            {
                _arrow!.gameObject.SetActive(false);
            }

            return;
        }

        if (!_arrow)
        {
            _arrow = MiraAPI.Utilities.Helpers.CreateArrow(playerControl.transform, LaunchpadPalette.BountyHunterColor);
        }

        _arrow!.gameObject.SetActive(true);
        _arrow.target = target!.transform.position;
    }
}
