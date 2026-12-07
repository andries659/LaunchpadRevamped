using LaunchpadRevamped.Roles.Impostor;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Impostor;

public class MorphlingOptions : AbstractOptionGroup<MorphlingRole>
{
    public override string GroupName => "launchpad.options.morphling";

    [ModdedNumberOption("launchpad.options.morphling.killCooldown", 0, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float KillCooldown { get; set; } = 25;

    [ModdedNumberOption("launchpad.options.morphling.morphCooldown", 1, 180, 1, MiraNumberSuffixes.Seconds)]
    public float MorphCooldown { get; set; } = 10;

    [ModdedNumberOption("launchpad.options.morphling.morphDuration", 1, 180, 1, MiraNumberSuffixes.Seconds)]
    public float MorphDuration { get; set; } = 25;
}
