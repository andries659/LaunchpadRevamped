using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Neutral;

public class PelicanOptions : AbstractOptionGroup<PelicanRole>
{
    public override string GroupName => "launchpad.options.pelican";

    [ModdedNumberOption("launchpad.options.pelican.killCooldown", 0, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float KillCooldown { get; set; } = 30;

    [ModdedToggleOption("launchpad.options.pelican.canUseVent")]
    public bool CanUseVent { get; set; } = true;
}
