using LaunchpadRevamped.Roles.Impostor;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Impostor;

public class CamouflagerOptions : AbstractOptionGroup<CamouflagerRole>
{
    public override string GroupName => "launchpad.options.camouflager";

    [ModdedNumberOption("launchpad.options.camouflager.camouflageCooldown", 1, 180, 1, MiraNumberSuffixes.Seconds)]
    public float CamouflageCooldown { get; set; } = 25;

    [ModdedNumberOption("launchpad.options.camouflager.camouflageDuration", 1, 180, 1, MiraNumberSuffixes.Seconds)]
    public float CamouflageDuration { get; set; } = 10;

    [ModdedToggleOption("launchpad.options.camouflager.disableReport")]
    public bool DisableReportWhenActive { get; set; } = false;
}
