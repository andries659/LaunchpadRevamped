using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Crewmate;
using LaunchpadRevamped.Roles.Crewmate;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Keybinds;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using UnityEngine;
using System.Collections.Generic;

namespace LaunchpadRevamped.Buttons.Crewmate;

public class EmpathSenseButton : BaseLaunchpadButton
{
    public override string Name => "launchpad.button.empathSense";
    public override float Cooldown => OptionGroupSingleton<EmpathOptions>.Instance.SenseCooldown;
    public override float EffectDuration => 0;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.GazeButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override BaseKeybind Keybind => MiraGlobalKeybinds.SecondaryAbility;

    public override bool Enabled(RoleBehaviour? role) => role is EmpathRole;

    public override bool CanUse()
    {
        return base.CanUse() && EmpathUtilities.HasSelection;
    }

    protected override void OnClick()
    {
        var sensed = EmpathUtilities.SelectedPlayer;
        if (!sensed || !sensed!.Data || sensed.Data.IsDead || sensed.Data.Disconnected)
        {
            EmpathUtilities.ClearSelection();
            EmpathUtilities.Notify(MiraLocaleManager.Get("launchpad.empath.unavailable", "Your chosen player is no longer available."));
            return;
        }

        EmpathUtilities.Notify(MiraLocaleManager.GetParsed("launchpad.empath.result", new Dictionary<string, string>
        {
            ["{name}"] = sensed.Data.PlayerName,
            ["{reading}"] = EmpathUtilities.Reading(sensed),
        }));
    }
}
