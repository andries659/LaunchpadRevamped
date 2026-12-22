using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Impostor;
using LaunchpadRevamped.Utilities;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Impostor;

/// <summary>Not a real ability. It shows how charged the Chronomancer is, keeps the charge running, and cannot be pressed.</summary>
public class ChargeButton : BaseLaunchpadButton
{
    public override string Name => "launchpad.button.charge";
    public override float Cooldown => 0;
    public override float EffectDuration => 0;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.FreezeButton;
    public override bool TimerAffectedByPlayer => false;
    public override bool AffectedByHack => false;

    public override bool Enabled(RoleBehaviour? role) => role is ChronomancerRole;

    public override bool CanUse() => false;

    protected override void OnClick()
    {
        // Nothing to do: this button only shows information and is never usable.
    }

    private int _shownPercent = -1;
    private bool _shownMassacre;

    protected override void FixedUpdate(PlayerControl playerControl)
    {
        ChronomancerUtilities.Tick(Time.fixedDeltaTime);

        var percent = ChronomancerUtilities.Percent;
        var massacre = ChronomancerUtilities.Massacre;
        if (percent == _shownPercent && massacre == _shownMassacre)
        {
            return;
        }

        _shownPercent = percent;
        _shownMassacre = massacre;
        var label = massacre
            ? MiraLocaleManager.Get("launchpad.chronomancer.massacreLabel", "Massacre")
            : MiraLocaleManager.Get(Name, "Charge");
        OverrideName($"{label} {percent}%".ToUpperInvariant());
    }
}
