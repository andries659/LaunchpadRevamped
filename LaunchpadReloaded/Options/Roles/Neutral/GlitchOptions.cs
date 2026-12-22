using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Neutral;

public class GlitchOptions : AbstractOptionGroup<GlitchRole>
{
    public override string GroupName => "launchpad.options.glitch";

    [ModdedNumberOption("launchpad.options.glitch.killCooldown", 0, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float KillCooldown { get; set; } = 30;

    [ModdedNumberOption("launchpad.options.glitch.hackCooldown", 0, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float HackCooldown { get; set; } = 30;

    [ModdedNumberOption("launchpad.options.glitch.hackDuration", 1, 180, 1, MiraNumberSuffixes.Seconds)]
    public float HackDuration { get; set; } = 20;

    [ModdedNumberOption("launchpad.options.glitch.mimicCooldown", 0, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float MimicCooldown { get; set; } = 30;

    [ModdedNumberOption("launchpad.options.glitch.mimicDuration", 1, 180, 1, MiraNumberSuffixes.Seconds)]
    public float MimicDuration { get; set; } = 10;

    [ModdedToggleOption("launchpad.options.glitch.canUseVent")]
    public bool CanUseVent { get; set; } = true;
}
