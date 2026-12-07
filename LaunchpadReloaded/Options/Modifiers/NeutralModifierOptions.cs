using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;
using UnityEngine;

namespace LaunchpadRevamped.Options.Modifiers;

public class NeutralModifierOptions : AbstractOptionGroup
{
    public override string GroupName => "launchpad.options.neutralModifiers";
    public override MenuCategory ParentMenu => MenuCategory.Modifiers;
    public override uint GroupPriority => 4;
    public override Color GroupColor => Color.gray;

    [ModdedNumberOption("launchpad.options.neutralModifiers.luckyChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float LuckyChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.neutralModifiers.extraLifeChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float ExtraLifeChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.neutralModifiers.evaderChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float EvaderChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.neutralModifiers.overclockedChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float OverclockedChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.neutralModifiers.underclockedChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float UnderclockedChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.neutralModifiers.seerChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float SeerChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.neutralModifiers.watcherChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float WatcherChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.neutralModifiers.subversionChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float SubversionChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.neutralModifiers.chronosChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float ChronosChance { get; set; } = 0f;
}
