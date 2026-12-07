using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Crewmate;

public class CelebrityOptions : AbstractOptionGroup<CelebrityRole>
{
    public override string GroupName => "launchpad.options.celebrity";

    [ModdedToggleOption("launchpad.options.celebrity.impostorsKnow")]
    public bool ImpostorsKnow { get; set; } = false;

    [ModdedToggleOption("launchpad.options.celebrity.neutralsKnow")]
    public bool NeutralsKnow { get; set; } = false;

    [ModdedToggleOption("launchpad.options.celebrity.covenKnows")]
    public bool CovenKnows { get; set; } = false;
}
