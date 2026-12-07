using System;
using LaunchpadRevamped.Modifiers.Game.Neutral;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Modifiers;

public class UnderclockedOptions : AbstractOptionGroup<UnderclockedModifier>
{
    public override string GroupName => "launchpad.options.underclocked";

    public override Func<bool> GroupVisible =>
        () => OptionGroupSingleton<NeutralModifierOptions>.Instance.UnderclockedChance > 0;

    [ModdedNumberOption("launchpad.options.underclocked.increase", 5f, 100f, 5f, MiraNumberSuffixes.Percent)]
    public float Increase { get; set; } = 25f;
}
