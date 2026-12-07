using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Crewmate;

public class JailerOptions : AbstractOptionGroup<JailerRole>
{
    public override string GroupName => "launchpad.options.jailer";

    [ModdedNumberOption("launchpad.options.jailer.jailCooldown", 0, 999, 1, MiraNumberSuffixes.Seconds)]
    public float JailCooldown { get; set; } = 15;

    [ModdedNumberOption("launchpad.options.jailer.maxExecutions", 1, 14, 1)]
    public float MaxExecutions { get; set; } = 3;

    [ModdedToggleOption("launchpad.options.jailer.benignCanBeExecuted")]
    public bool BenignCanBeExecuted { get; set; } = true;

    [ModdedToggleOption("launchpad.options.jailer.evilCanBeExecuted")]
    public bool EvilCanBeExecuted { get; set; } = true;

    [ModdedToggleOption("launchpad.options.jailer.killingCanBeExecuted")]
    public bool KillingCanBeExecuted { get; set; } = true;

    [ModdedToggleOption("launchpad.options.jailer.covenCanBeExecuted")]
    public bool CovenCanBeExecuted { get; set; } = true;

    [ModdedToggleOption("launchpad.options.jailer.crewKillingCanBeExecuted")]
    public bool CrewKillingCanBeExecuted { get; set; } = false;

    [ModdedToggleOption("launchpad.options.jailer.notifyJailed")]
    public bool NotifyJailed { get; set; } = true;
}
