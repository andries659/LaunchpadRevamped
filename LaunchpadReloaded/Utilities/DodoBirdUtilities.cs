using System.Collections.Generic;
using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;

namespace LaunchpadRevamped.Utilities;

public static class DodoBirdUtilities
{
    // Dodo Bird id -> id of the player who killed them. Every client sees every murder, so every client has the same list.
    private static readonly Dictionary<byte, byte> Killers = new();

    public static PlayerControl? GetKiller(byte dodoId)
    {
        return Killers.TryGetValue(dodoId, out var killerId) ? AbilityUtils.GetPlayer(killerId) : null;
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            Killers.Clear();
        }
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        var victim = @event.Target;
        var killer = @event.Source;
        if (victim && killer && victim != killer && victim.Data && victim.Data.Role is DodoBirdRole)
        {
            Killers[victim.PlayerId] = killer.PlayerId;
        }
    }
}
