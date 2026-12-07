using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Crewmate;

public class BastionOptions : AbstractOptionGroup<BastionRole>
{
    public override string GroupName => "launchpad.options.bastion";

    [ModdedNumberOption("launchpad.options.bastion.maxBombs", 1, 20, 1)]
    public float MaxBombs { get; set; } = 5;

    [ModdedNumberOption("launchpad.options.bastion.bombCooldown", 0, 180, 1, MiraNumberSuffixes.Seconds)]
    public float BombCooldown { get; set; } = 15;

    [ModdedToggleOption("launchpad.options.bastion.clearAfterMeeting")]
    public bool BombsClearAfterMeeting { get; set; } = false;

    [ModdedNumberOption("launchpad.options.bastion.useGainPerTask", 0f, 5f, 0.1f)]
    public float UseGainPerTask { get; set; } = 1f;
}
