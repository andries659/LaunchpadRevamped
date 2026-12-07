using System;
using LaunchpadRevamped.Modifiers.Game.Impostor;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Modifiers;

public class LastImpostorOptions : AbstractOptionGroup<LastImpostorModifier>
{
    public override string GroupName => "launchpad.options.lastImpostor";

    public override Func<bool> GroupVisible =>
        () => OptionGroupSingleton<ImpostorModifierOptions>.Instance.LastImpostorChance > 0;

    [ModdedNumberOption("launchpad.options.lastImpostor.reduction", 5f, 95f, 5f, MiraNumberSuffixes.Percent)]
    public float Reduction { get; set; } = 50f;
}
