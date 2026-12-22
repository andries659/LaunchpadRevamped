using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Neutral;

public class BeholderOptions : AbstractOptionGroup<BeholderRole>
{
    public override string GroupName => "launchpad.options.beholder";

    [ModdedNumberOption("launchpad.options.beholder.killCooldown", 1, 60, 1, MiraNumberSuffixes.Seconds)]
    public float KillCooldown { get; set; } = 20;

    [ModdedNumberOption("launchpad.options.beholder.rayCooldown", 1, 60, 1, MiraNumberSuffixes.Seconds)]
    public float RayCooldown { get; set; } = 20;

    [ModdedToggleOption("launchpad.options.beholder.blindRay")]
    public bool EnableBlindRay { get; set; } = true;

    [ModdedToggleOption("launchpad.options.beholder.freezeRay")]
    public bool EnableFreezeRay { get; set; } = true;

    [ModdedToggleOption("launchpad.options.beholder.deathRay")]
    public bool EnableDeathRay { get; set; } = true;

    [ModdedToggleOption("launchpad.options.beholder.consumeRay")]
    public bool EnableConsumeRay { get; set; } = true;
}
