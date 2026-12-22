using LaunchpadRevamped.Roles.Coven;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Coven;

public class PotionMasterOptions : AbstractOptionGroup<PotionMasterRole>
{
    public override string GroupName => "launchpad.options.potionMaster";

    [ModdedNumberOption("launchpad.options.potionMaster.potionCooldown", 0, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float PotionCooldown { get; set; } = 20;

    [ModdedNumberOption("launchpad.options.potionMaster.maxReveals", 1, 15, 1)]
    public float MaxReveals { get; set; } = 5;

    [ModdedNumberOption("launchpad.options.potionMaster.maxBarriers", 1, 15, 1)]
    public float MaxBarriers { get; set; } = 5;
}
