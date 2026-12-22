using LaunchpadRevamped.Roles.Coven;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Coven;

public class HarvesterOptions : AbstractOptionGroup<HarvesterRole>
{
    public override string GroupName => "launchpad.options.harvester";

    [ModdedNumberOption("launchpad.options.harvester.swapCooldown", 0, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float SwapCooldown { get; set; } = 30;

    [ModdedNumberOption("launchpad.options.harvester.amountStolen", 1, 20, 1)]
    public float AmountStolen { get; set; } = 1;

    [ModdedNumberOption("launchpad.options.harvester.maxModifiersCoven", 1, 20, 1)]
    public float MaxModifiersCoven { get; set; } = 5;
}
