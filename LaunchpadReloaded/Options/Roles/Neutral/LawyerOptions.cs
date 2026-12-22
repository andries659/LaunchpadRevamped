using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Neutral;

public class LawyerOptions : AbstractOptionGroup<LawyerRole>
{
    public enum LawyerBecomes
    {
        Crewmate,
        Amnesiac,
        Jester,
        Survivor,
    }

    public override string GroupName => "launchpad.options.lawyer";

    [ModdedToggleOption("launchpad.options.lawyer.canTargetImpostor")]
    public bool CanTargetImpostor { get; set; } = true;

    [ModdedToggleOption("launchpad.options.lawyer.canTargetNeutralKiller")]
    public bool CanTargetNeutralKiller { get; set; } = false;

    [ModdedToggleOption("launchpad.options.lawyer.canTargetCoven")]
    public bool CanTargetCoven { get; set; } = false;

    [ModdedToggleOption("launchpad.options.lawyer.canTargetCrewmate")]
    public bool CanTargetCrewmate { get; set; } = false;

    [ModdedToggleOption("launchpad.options.lawyer.canTargetJester")]
    public bool CanTargetJester { get; set; } = false;

    [ModdedToggleOption("launchpad.options.lawyer.knowTargetRole")]
    public bool KnowTargetRole { get; set; } = false;

    [ModdedToggleOption("launchpad.options.lawyer.targetKnowsLawyer")]
    public bool TargetKnowsLawyer { get; set; } = false;

    [ModdedToggleOption("launchpad.options.lawyer.changeRoleAfterTargetDeath")]
    public bool ChangeRoleAfterTargetDeath { get; set; } = true;

    [ModdedEnumOption("launchpad.options.lawyer.becomes", typeof(LawyerBecomes))]
    public LawyerBecomes BecomesAfterTargetDeath { get; set; } = LawyerBecomes.Amnesiac;
}
