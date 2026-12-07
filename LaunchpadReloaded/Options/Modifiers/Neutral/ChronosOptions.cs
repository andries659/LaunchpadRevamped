using System;
using LaunchpadRevamped.Modifiers.Game.Neutral;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Modifiers;

public class ChronosOptions : AbstractOptionGroup<ChronosModifier>
{
    public override string GroupName => "launchpad.options.chronos";

    public override Func<bool> GroupVisible =>
        () => OptionGroupSingleton<NeutralModifierOptions>.Instance.ChronosChance > 0;

    [ModdedNumberOption("launchpad.options.chronos.cut", 10f, 90f, 10f, MiraNumberSuffixes.Percent)]
    public float Cut { get; set; } = 50f;

    [ModdedNumberOption("launchpad.options.chronos.extend", 5f, 60f, 5f, MiraNumberSuffixes.Seconds)]
    public float Extend { get; set; } = 15f;
}
