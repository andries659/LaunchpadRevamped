using LaunchpadRevamped.Roles.Coven;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Coven;

public class WitchDoctorOptions : AbstractOptionGroup<WitchDoctorRole>
{
    public override string GroupName => "launchpad.options.witchDoctor";

    [ModdedNumberOption("launchpad.options.witchDoctor.enchantCooldown", 0, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float EnchantCooldown { get; set; } = 30;

    [ModdedNumberOption("launchpad.options.witchDoctor.recruits", 1, 5, 1)]
    public float Recruits { get; set; } = 2;
}
