using LaunchpadRevamped.Roles.Impostor;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Impostor;

public class ChronomancerOptions : AbstractOptionGroup<ChronomancerRole>
{
    public override string GroupName => "launchpad.options.chronomancer";

    [ModdedNumberOption("launchpad.options.chronomancer.chargeTime", 1, 180, 1, MiraNumberSuffixes.Seconds)]
    public float ChargeTime { get; set; } = 60;

    [ModdedNumberOption("launchpad.options.chronomancer.decreaseTime", 0.1f, 1f, 0.05f, MiraNumberSuffixes.Seconds)]
    public float DecreaseTime { get; set; } = 0.15f;

    [ModdedNumberOption("launchpad.options.chronomancer.visionMultiplier", 0.25f, 1f, 0.25f)]
    public float VisionMultiplier { get; set; } = 0.5f;
}
