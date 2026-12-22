using LaunchpadRevamped.Roles.Coven;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Coven;

public class VoodooMasterOptions : AbstractOptionGroup<VoodooMasterRole>
{
    public override string GroupName => "launchpad.options.voodooMaster";

    [ModdedNumberOption("launchpad.options.voodooMaster.voodooCooldown", 0, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float VoodooCooldown { get; set; } = 30;

    [ModdedNumberOption("launchpad.options.voodooMaster.dollsPerRound", 1, 15, 1)]
    public float DollsPerRound { get; set; } = 1;

    [ModdedToggleOption("launchpad.options.voodooMaster.canDollCoven")]
    public bool CanDollCoven { get; set; } = true;
}
