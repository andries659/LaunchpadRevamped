using System;
using LaunchpadRevamped.Modifiers.Game.Neutral;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Modifiers;

public class EvaderOptions : AbstractOptionGroup<EvaderModifier>
{
    public override string GroupName => "launchpad.options.evader";

    public override Func<bool> GroupVisible =>
        () => OptionGroupSingleton<NeutralModifierOptions>.Instance.EvaderChance > 0;

    [ModdedNumberOption("launchpad.options.evader.escapeChance", 0f, 100f, 5f, MiraNumberSuffixes.Percent)]
    public float EscapeChance { get; set; } = 30f;
}
