using System;
using LaunchpadRevamped.Modifiers.Game.Impostor;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Modifiers;

public class StealerOptions : AbstractOptionGroup<StealerModifier>
{
    public override string GroupName => "launchpad.options.stealer";

    public override Func<bool> GroupVisible =>
        () => OptionGroupSingleton<ImpostorModifierOptions>.Instance.StealerChance > 0;

    [ModdedNumberOption("launchpad.options.stealer.votesPerKill", 0.5f, 5f, 0.5f, MiraNumberSuffixes.None)]
    public float VotesPerKill { get; set; } = 1f;
}
