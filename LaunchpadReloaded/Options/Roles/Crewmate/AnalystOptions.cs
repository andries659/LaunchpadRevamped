using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Crewmate;

public class AnalystOptions : AbstractOptionGroup<AnalystRole>
{
    public override string GroupName => "launchpad.options.analyst";

    [ModdedToggleOption("launchpad.options.analyst.canKnowKiller")]
    public bool CanKnowKiller { get; set; } = true;
}
