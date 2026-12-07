using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Crewmate;

public class EmpathOptions : AbstractOptionGroup<EmpathRole>
{
    public override string GroupName => "launchpad.options.empath";

    [ModdedNumberOption("launchpad.options.empath.senseCooldown", 2.5f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float SenseCooldown { get; set; } = 20f;

    [ModdedNumberOption("launchpad.options.empath.burdenMultiplier", 1f, 5f, 0.5f)]
    public float BurdenMultiplier { get; set; } = 2f;
}
