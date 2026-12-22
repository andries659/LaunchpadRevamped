using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Neutral;

public class VultureOptions : AbstractOptionGroup<VultureRole>
{
    public override string GroupName => "launchpad.options.vulture";

    [ModdedToggleOption("launchpad.options.vulture.showArrows")]
    public bool ShowArrows { get; set; } = true;

    [ModdedNumberOption("launchpad.options.vulture.bodiesToWin", 1, 14, 1)]
    public float BodiesToWinSetting { get; set; } = 5;

    public int BodiesToWin => (int)BodiesToWinSetting;

    [ModdedToggleOption("launchpad.options.vulture.canUseVent")]
    public bool CanUseVent { get; set; } = true;

    [ModdedNumberOption("launchpad.options.vulture.eatCooldown", 0, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float EatCooldown { get; set; } = 10;

    [ModdedNumberOption("launchpad.options.vulture.maxEatenPerRound", 1, 14, 1)]
    public float MaxEatenPerRound { get; set; } = 1;
}
