using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;
using UnityEngine;

namespace LaunchpadRevamped.Options.Modifiers;

public class ImpostorModifierOptions : AbstractOptionGroup
{
    public override string GroupName => "launchpad.options.impostorModifiers";
    public override MenuCategory ParentMenu => MenuCategory.Modifiers;
    public override uint GroupPriority => 3;
    public override Color GroupColor => Palette.ImpostorRoleHeaderRed;

    [ModdedNumberOption("launchpad.options.impostorModifiers.surgeChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float SurgeChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.impostorModifiers.mareChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float MareChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.impostorModifiers.temporalChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float TemporalChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.impostorModifiers.swiftChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float SwiftChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.impostorModifiers.clumsyChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float ClumsyChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.impostorModifiers.stealerChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float StealerChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.impostorModifiers.quotaChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float QuotaChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.impostorModifiers.lagChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float LagChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.impostorModifiers.circumventChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float CircumventChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.impostorModifiers.lastImpostorChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float LastImpostorChance { get; set; } = 0f;
}
