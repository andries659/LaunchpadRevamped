using AmongUs.GameOptions;
using System.Collections.Generic;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Roles.Crewmate;
using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Roles;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Assassin). The Assassin's first kill decides their side, and the host does the change: killing a Crewmate makes
/// them an Impostor, killing an Impostor makes them a Sheriff, killing a Neutral keeps them a Neutral killer. Killing a Coven
/// member changes nothing (the choice is not used up), as in TOHO.
/// </summary>
public static class AssassinUtilities
{
    public enum Outcome : byte
    {
        Impostor = 0,
        Sheriff = 1,
        Neutral = 2,
    }

    // Host only.
    private static readonly HashSet<byte> Decided = new();

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            Decided.Clear();
        }
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        var killer = @event.Source;
        var victim = @event.Target;
        if (!AmongUsClient.Instance.AmHost || !killer || !victim || killer == victim || !killer.Data
            || killer.Data.Role is not AssassinRole || !victim.Data || Decided.Contains(killer.PlayerId))
        {
            return;
        }

        var role = victim.Data.Role;
        Outcome outcome;
        if (RoleTeamChecks.IsCoven(role))
        {
            return;
        }

        if (RoleTeamChecks.IsNeutral(role))
        {
            outcome = Outcome.Neutral;
        }
        else if (RoleTeamChecks.IsImpostorTeam(role))
        {
            outcome = Outcome.Sheriff;
        }
        else
        {
            outcome = Outcome.Impostor;
        }

        Decided.Add(killer.PlayerId);
        switch (outcome)
        {
            case Outcome.Impostor:
                killer.RpcSetRole(RoleTypes.Impostor, true);
                break;
            case Outcome.Sheriff:
                killer.RpcSetRole((RoleTypes)RoleId.Get<SheriffRole>(), true);
                break;
        }

        killer.RpcAssassinResult((byte)outcome);
    }
}
