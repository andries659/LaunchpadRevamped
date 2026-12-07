using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Crewmate;

public class PsychicOptions : AbstractOptionGroup<PsychicRole>
{
    public override string GroupName => "launchpad.options.psychic";

    [ModdedNumberOption("launchpad.options.psychic.visionCount", 1, 15, 1)]
    public float VisionCount { get; set; } = 3;

    [ModdedToggleOption("launchpad.options.psychic.fresh")]
    public bool Fresh { get; set; } = false;

    [ModdedToggleOption("launchpad.options.psychic.crewKillingRed")]
    public bool CrewKillingRed { get; set; } = true;

    [ModdedToggleOption("launchpad.options.psychic.benignRed")]
    public bool BenignRed { get; set; } = false;

    [ModdedToggleOption("launchpad.options.psychic.evilRed")]
    public bool EvilRed { get; set; } = true;

    [ModdedToggleOption("launchpad.options.psychic.killingRed")]
    public bool KillingRed { get; set; } = false;

    [ModdedToggleOption("launchpad.options.psychic.covenRed")]
    public bool CovenRed { get; set; } = false;
}
