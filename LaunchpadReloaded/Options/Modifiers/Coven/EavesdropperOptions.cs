using System;
using LaunchpadRevamped.Modifiers.Game.Coven;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Modifiers;

public class EavesdropperOptions : AbstractOptionGroup<EavesdropperModifier>
{
    public override string GroupName => "launchpad.options.eavesdropper";

    public override Func<bool> GroupVisible =>
        () => OptionGroupSingleton<CovenModifierOptions>.Instance.EavesdropperChance > 0;

    [ModdedNumberOption("launchpad.options.eavesdropper.revealChance", 0f, 100f, 10f, MiraNumberSuffixes.Percent)]
    public float RevealChance { get; set; } = 50f;
}
