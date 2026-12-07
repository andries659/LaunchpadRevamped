using System.Collections.Generic;
using System.Linq;
using LaunchpadRevamped.Options.Roles.Crewmate;
using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Roles;
using AmongUs.GameOptions;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (CopyCat). The CopyCat becomes a copy of a Crewmate's role until the next meeting ends, then goes back to being
/// a CopyCat. The role change is done by the host, and every client keeps the same list of who is copying.
/// </summary>
public static class CopyCatUtilities
{
    // Players who are currently a copy. Known to every client.
    public static readonly HashSet<byte> Copied = new();

    public static string RoleName(RoleTypes role)
    {
        return RoleManager.Instance.GetRole(role) is { } behaviour ? AbilityUtils.RoleDisplayName(behaviour) : role.ToString();
    }

    /// <summary>The role the CopyCat would get from this target, or null if the target cannot be copied.</summary>
    public static RoleTypes? Resolve(RoleBehaviour targetRole)
    {
        // Gamblers guess roles, so a CopyCat that knows everyone's role must not get one.
        if (targetRole is CopyCatRole or GamblerRole)
        {
            return null;
        }

        if (!RoleTeamChecks.IsCoven(targetRole) && !RoleTeamChecks.IsNeutral(targetRole) && !RoleTeamChecks.IsImpostorTeam(targetRole))
        {
            return targetRole.Role;
        }

        // With crew variants on, some roles from other teams are copied as their Crewmate counterpart.
        if (OptionGroupSingleton<CopyCatOptions>.Instance.CopyCrewVariants && CrewVariants.TryGetValue(targetRole.GetType(), out var variant))
        {
            return variant();
        }

        return null;
    }

    private static readonly Dictionary<System.Type, System.Func<RoleTypes>> CrewVariants = new()
    {
        [typeof(Roles.Impostor.JanitorRole)] = () => (RoleTypes)RoleId.Get<CoronerRole>(),
    };

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            Copied.Clear();
            return;
        }

        // A meeting just ended. Everyone who was a copy goes back to being a CopyCat, changed by the host.
        if (AmongUsClient.Instance.AmHost)
        {
            foreach (var id in Copied.ToArray())
            {
                var player = AbilityUtils.GetPlayer(id);
                if (player && player!.Data && !player.Data.IsDead && !player.Data.Disconnected && player.Data.Role is not CopyCatRole)
                {
                    player.RpcSetRole((RoleTypes)RoleId.Get<CopyCatRole>(), true);
                }
            }
        }

        Copied.Clear();
    }
}
