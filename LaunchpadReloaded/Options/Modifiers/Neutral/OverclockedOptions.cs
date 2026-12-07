using System;
using LaunchpadRevamped.Modifiers.Game.Neutral;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Modifiers;

public class OverclockedOptions : AbstractOptionGroup<OverclockedModifier>
{
    public override string GroupName => "launchpad.options.overclocked";

    public override Func<bool> GroupVisible =>
        () => OptionGroupSingleton<NeutralModifierOptions>.Instance.OverclockedChance > 0;

    [ModdedNumberOption("launchpad.options.overclocked.reduction", 5f, 75f, 5f, MiraNumberSuffixes.Percent)]
    public float Reduction { get; set; } = 25f;
}
