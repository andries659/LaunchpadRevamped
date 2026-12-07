using System;
using LaunchpadRevamped.Modifiers.Game.Impostor;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Modifiers;

public class LagOptions : AbstractOptionGroup<LagModifier>
{
    public override string GroupName => "launchpad.options.lag";

    public override Func<bool> GroupVisible =>
        () => OptionGroupSingleton<ImpostorModifierOptions>.Instance.LagChance > 0;

    [ModdedNumberOption("launchpad.options.lag.delay", 0.5f, 3f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float Delay { get; set; } = 1f;
}
