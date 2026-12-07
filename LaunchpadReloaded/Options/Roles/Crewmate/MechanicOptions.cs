using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Crewmate;

public class MechanicOptions : AbstractOptionGroup<MechanicRole>
{
    public override string GroupName => "launchpad.options.mechanic";

    [ModdedNumberOption("launchpad.options.mechanic.skillLimit", 0, 100, 1)]
    public float SkillLimit { get; set; } = 10;

    [ModdedToggleOption("launchpad.options.mechanic.fixesDoors")]
    public bool FixesDoors { get; set; } = true;

    [ModdedToggleOption("launchpad.options.mechanic.fixesReactors")]
    public bool FixesReactors { get; set; } = true;

    [ModdedToggleOption("launchpad.options.mechanic.fixesOxygen")]
    public bool FixesOxygen { get; set; } = true;

    [ModdedToggleOption("launchpad.options.mechanic.fixesComms")]
    public bool FixesComms { get; set; } = true;

    [ModdedToggleOption("launchpad.options.mechanic.fixesElectrical")]
    public bool FixesElectrical { get; set; } = true;

    [ModdedNumberOption("launchpad.options.mechanic.useGainPerTask", 0f, 5f, 0.1f)]
    public float UseGainPerTask { get; set; } = 1f;

    [ModdedNumberOption("launchpad.options.mechanic.reactorCost", 0f, 5f, 0.1f)]
    public float ReactorOrOxygenCost { get; set; } = 4f;

    [ModdedNumberOption("launchpad.options.mechanic.lightsCommsCost", 0f, 5f, 0.1f)]
    public float LightsOrCommsCost { get; set; } = 1f;
}
