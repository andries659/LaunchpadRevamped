using LaunchpadRevamped.Roles.Impostor;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Impostor;

public class TrapsterOptions : AbstractOptionGroup<TrapsterRole>
{
    public override string GroupName => "launchpad.options.trapster";

    [ModdedNumberOption("launchpad.options.trapster.killCooldown", 2.5f, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float KillCooldown { get; set; } = 30;

    [ModdedToggleOption("launchpad.options.trapster.trapConsecutiveBodies")]
    public bool TrapConsecutiveBodies { get; set; } = true;

    [ModdedToggleOption("launchpad.options.trapster.trapTrapsterBody")]
    public bool TrapTrapsterBody { get; set; } = true;

    [ModdedToggleOption("launchpad.options.trapster.trapConsecutiveTrapsterBodies")]
    public bool TrapConsecutiveTrapsterBodies { get; set; } = true;
}
