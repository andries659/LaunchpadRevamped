using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Crewmate;

public class CopyCatOptions : AbstractOptionGroup<CopyCatRole>
{
    public override string GroupName => "launchpad.options.copyCat";

    [ModdedNumberOption("launchpad.options.copyCat.copyCooldown", 0, 180, 1, MiraNumberSuffixes.Seconds)]
    public float CopyCooldown { get; set; } = 15;

    [ModdedToggleOption("launchpad.options.copyCat.copyCrewVariants")]
    public bool CopyCrewVariants { get; set; } = true;
}
