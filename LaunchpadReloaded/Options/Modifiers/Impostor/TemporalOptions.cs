using System;
using LaunchpadRevamped.Modifiers.Game.Impostor;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Modifiers;

public class TemporalOptions : AbstractOptionGroup<TemporalModifier>
{
    public override string GroupName => "launchpad.options.temporal";

    public override Func<bool> GroupVisible =>
        () => OptionGroupSingleton<ImpostorModifierOptions>.Instance.TemporalChance > 0;

    [ModdedNumberOption("launchpad.options.temporal.increase", 1f, 10f, 1f, MiraNumberSuffixes.Seconds)]
    public float Increase { get; set; } = 5f;
}
