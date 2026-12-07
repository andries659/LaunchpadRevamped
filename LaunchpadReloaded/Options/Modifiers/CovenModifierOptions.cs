using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;
using UnityEngine;

namespace LaunchpadRevamped.Options.Modifiers;

public class CovenModifierOptions : AbstractOptionGroup
{
    public override string GroupName => "launchpad.options.covenModifiers";
    public override MenuCategory ParentMenu => MenuCategory.Modifiers;
    public override uint GroupPriority => 5;
    public override Color GroupColor => LaunchpadRevamped.Features.LaunchpadPalette.CovenColor;

    [ModdedNumberOption("launchpad.options.covenModifiers.bloodyChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float BloodyChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.covenModifiers.necroviewChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float NecroviewChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.covenModifiers.loyalChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float LoyalChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.covenModifiers.stubbornChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float StubbornChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.covenModifiers.saboteurChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float SaboteurChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.covenModifiers.eavesdropperChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float EavesdropperChance { get; set; } = 0f;

    [ModdedNumberOption("launchpad.options.covenModifiers.radarChance", 0f, 100f, 10f, suffixType: MiraNumberSuffixes.Percent)]
    public float RadarChance { get; set; } = 0f;
}
