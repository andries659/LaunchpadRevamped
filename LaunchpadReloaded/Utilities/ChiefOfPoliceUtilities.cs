using System.Collections.Generic;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Crewmate;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Roles;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Chief Of Police). The Chief Of Police can recruit one player into a Sheriff. The host decides, using the
/// target's role. A recruit that is not allowed either does nothing or kills the Chief Of Police, depending on the settings.
/// </summary>
public static class ChiefOfPoliceUtilities
{
    public enum Outcome : byte
    {
        Failed = 0,
        Recruited = 1,
        Misfire = 2,
    }

    // Host only. Chiefs who already used their recruit (a failed try is not counted).
    public static readonly HashSet<byte> Used = new();

    public static bool CanKill(RoleBehaviour role)
    {
        if (role.IsImpostor)
        {
            return true;
        }

        if (role is not ICustomRole custom)
        {
            return false;
        }

        var group = custom.RoleOptionsGroup;
        return custom.Configuration.UseVanillaKillButton
               || group == LaunchpadRoleGroups.CrewmateKilling
               || group == LaunchpadRoleGroups.ImpostorKilling
               || group == LaunchpadRoleGroups.NeutralKilling
               || group == LaunchpadRoleGroups.CovenKilling;
    }

    public static Outcome Decide(RoleBehaviour targetRole)
    {
        var options = OptionGroupSingleton<ChiefOfPoliceOptions>.Instance;

        var allowed = RoleTeamChecks.IsCoven(targetRole)
            ? options.CanRecruitCoven
            : RoleTeamChecks.IsNeutral(targetRole)
                ? options.CanRecruitNeutral
                : !RoleTeamChecks.IsImpostorTeam(targetRole) || options.CanRecruitImpostor;

        if (!allowed || (options.PreventRecruitNonKiller && !CanKill(targetRole)))
        {
            return options.SuicideWhenNotRecruitable ? Outcome.Misfire : Outcome.Failed;
        }

        return Outcome.Recruited;
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            Used.Clear();
        }
    }
}
