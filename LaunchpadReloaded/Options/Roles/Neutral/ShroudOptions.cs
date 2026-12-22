using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Neutral;

public class ShroudOptions : AbstractOptionGroup<ShroudRole>
{
    public override string GroupName => "launchpad.options.shroud";

    [ModdedNumberOption("launchpad.options.shroud.shroudCooldown", 0, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float ShroudCooldown { get; set; } = 30;

    [ModdedToggleOption("launchpad.options.shroud.canUseVent")]
    public bool CanUseVent { get; set; } = true;
}
