using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Crewmate;

public class BodyguardOptions : AbstractOptionGroup<BodyguardRole>
{
    public override string GroupName => "launchpad.options.bodyguard";

    [ModdedNumberOption("launchpad.options.bodyguard.protectRadius", 0.5f, 5f, 0.5f)]
    public float ProtectRadius { get; set; } = 1.5f;
}
