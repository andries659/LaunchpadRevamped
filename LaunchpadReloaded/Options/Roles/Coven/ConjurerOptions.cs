using LaunchpadRevamped.Roles.Coven;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Coven;

public class ConjurerOptions : AbstractOptionGroup<ConjurerRole>
{
    public override string GroupName => "launchpad.options.conjurer";

    [ModdedNumberOption("launchpad.options.conjurer.conjureCooldown", 0, 180, 2.5f, MiraNumberSuffixes.Seconds)]
    public float ConjureCooldown { get; set; } = 30;

    [ModdedNumberOption("launchpad.options.conjurer.conjureRadius", 0.5f, 20f, 0.5f)]
    public float ConjureRadius { get; set; } = 2f;

    [ModdedToggleOption("launchpad.options.conjurer.covenDies")]
    public bool CovenDiesInBlast { get; set; } = false;
}
