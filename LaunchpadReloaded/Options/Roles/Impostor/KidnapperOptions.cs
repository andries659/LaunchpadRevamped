using LaunchpadRevamped.Roles.Impostor;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Impostor;

public class KidnapperOptions : AbstractOptionGroup<KidnapperRole>
{
    public override string GroupName => "launchpad.options.kidnapper";

    [ModdedNumberOption("launchpad.options.kidnapper.kidnapCooldown", 0, 60, 1, MiraNumberSuffixes.Seconds)]
    public float KidnapCooldown { get; set; } = 20;

    [ModdedNumberOption("launchpad.options.kidnapper.kidnapUses", 1, 10, 1)]
    public float KidnapUses { get; set; } = 4;
}
