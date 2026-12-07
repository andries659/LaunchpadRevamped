using System;
using LaunchpadRevamped.Modifiers.Game.Impostor;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Modifiers;

public class ClumsyOptions : AbstractOptionGroup<ClumsyModifier>
{
    public override string GroupName => "launchpad.options.clumsy";

    public override Func<bool> GroupVisible =>
        () => OptionGroupSingleton<ImpostorModifierOptions>.Instance.ClumsyChance > 0;

    [ModdedNumberOption("launchpad.options.clumsy.missChance", 0f, 100f, 5f, MiraNumberSuffixes.Percent)]
    public float MissChance { get; set; } = 50f;
}
