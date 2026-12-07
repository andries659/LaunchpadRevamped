using System;
using LaunchpadRevamped.Modifiers.Game.Impostor;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Modifiers;

public class QuotaOptions : AbstractOptionGroup<QuotaModifier>
{
    public override string GroupName => "launchpad.options.quota";

    public override Func<bool> GroupVisible =>
        () => OptionGroupSingleton<ImpostorModifierOptions>.Instance.QuotaChance > 0;

    [ModdedNumberOption("launchpad.options.quota.kills", 1f, 5f, 1f, MiraNumberSuffixes.None)]
    public float Kills { get; set; } = 3f;
}
