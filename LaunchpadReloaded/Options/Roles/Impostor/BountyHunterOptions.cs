using LaunchpadRevamped.Roles.Impostor;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Impostor;

public class BountyHunterOptions : AbstractOptionGroup<BountyHunterRole>
{
    public override string GroupName => "launchpad.options.bountyHunter";

    [ModdedNumberOption("launchpad.options.bountyHunter.targetChangeTime", 10, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float TargetChangeTime { get; set; } = 60;

    [ModdedNumberOption("launchpad.options.bountyHunter.successCooldown", 0, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float SuccessKillCooldown { get; set; } = 2.5f;

    [ModdedNumberOption("launchpad.options.bountyHunter.failureCooldown", 0, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float FailureKillCooldown { get; set; } = 50;

    [ModdedToggleOption("launchpad.options.bountyHunter.showArrow")]
    public bool ShowTargetArrow { get; set; } = true;
}
