using AmongUs.GameOptions;
using System.Collections.Generic;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// The role every murdered player had at the moment they died. A dead player's role may be swapped for a ghost role afterwards,
/// so roles that need to know what a body "was" (the Amnesiac) read it from here. Every client sees every murder.
/// </summary>
public static class DeadRoleUtilities
{
    private static readonly Dictionary<byte, RoleTypes> Roles = new();

    public static bool TryGet(byte playerId, out RoleTypes role) => Roles.TryGetValue(playerId, out role);

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            Roles.Clear();
        }
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        var victim = @event.Target;
        if (victim && victim.Data && victim.Data.Role)
        {
            Roles[victim.PlayerId] = victim.Data.Role.Role;
        }
    }
}
