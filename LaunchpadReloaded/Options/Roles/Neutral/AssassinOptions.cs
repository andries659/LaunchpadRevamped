using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Neutral;

public class AssassinOptions : AbstractOptionGroup<AssassinRole>
{
    public override string GroupName => "launchpad.options.assassin";

    [ModdedNumberOption("launchpad.options.assassin.killCooldown", 5, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float KillCooldown { get; set; } = 30;
}
