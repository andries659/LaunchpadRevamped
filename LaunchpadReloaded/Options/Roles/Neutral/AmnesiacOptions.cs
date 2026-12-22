using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Neutral;

public class AmnesiacOptions : AbstractOptionGroup<AmnesiacRole>
{
    public override string GroupName => "launchpad.options.amnesiac";

    [ModdedToggleOption("launchpad.options.amnesiac.showArrows")]
    public bool ShowArrows { get; set; } = true;

    [ModdedToggleOption("launchpad.options.amnesiac.canUseVent")]
    public bool CanUseVent { get; set; } = false;

    [ModdedToggleOption("launchpad.options.amnesiac.reportWhenFailed")]
    public bool ReportWhenFailedRemember { get; set; } = true;
}
