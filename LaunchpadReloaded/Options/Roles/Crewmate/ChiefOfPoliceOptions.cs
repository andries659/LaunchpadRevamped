using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Roles.Crewmate;

public class ChiefOfPoliceOptions : AbstractOptionGroup<ChiefOfPoliceRole>
{
    public override string GroupName => "launchpad.options.chiefOfPolice";

    [ModdedNumberOption("launchpad.options.chiefOfPolice.recruitCooldown", 2.5f, 900f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float RecruitCooldown { get; set; } = 20f;

    [ModdedToggleOption("launchpad.options.chiefOfPolice.canRecruitImpostor")]
    public bool CanRecruitImpostor { get; set; } = false;

    [ModdedToggleOption("launchpad.options.chiefOfPolice.canRecruitNeutral")]
    public bool CanRecruitNeutral { get; set; } = false;

    [ModdedToggleOption("launchpad.options.chiefOfPolice.canRecruitCoven")]
    public bool CanRecruitCoven { get; set; } = false;

    [ModdedToggleOption("launchpad.options.chiefOfPolice.canSeePolice")]
    public bool CanSeePolice { get; set; } = false;

    [ModdedToggleOption("launchpad.options.chiefOfPolice.preventNonKiller")]
    public bool PreventRecruitNonKiller { get; set; } = false;

    [ModdedToggleOption("launchpad.options.chiefOfPolice.suicideOnMisfire")]
    public bool SuicideWhenNotRecruitable { get; set; } = false;
}
