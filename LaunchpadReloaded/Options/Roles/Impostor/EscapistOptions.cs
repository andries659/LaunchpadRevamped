using LaunchpadRevamped.Roles.Impostor;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Impostor;

public class EscapistOptions : AbstractOptionGroup<EscapistRole>
{
    public override string GroupName => "launchpad.options.escapist";

    [ModdedNumberOption("launchpad.options.escapist.escapeCooldown", 1, 180, 1, MiraNumberSuffixes.Seconds)]
    public float EscapeCooldown { get; set; } = 5;
}
