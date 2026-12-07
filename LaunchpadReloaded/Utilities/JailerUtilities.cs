using System.Collections.Generic;
using System.Linq;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Features.Voting;
using LaunchpadRevamped.Networking;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Crewmate;
using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Meeting.Voting;
using MiraAPI.GameOptions;
using MiraAPI.Networking;
using MiraAPI.Roles;
using MiraAPI.Translation;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Jailer). The Jailer jails one player per meeting. If the Jailer votes for that player in the meeting, the
/// player is executed once the meeting is over. Executing a player who is not allowed to be executed (see the settings) costs
/// the Jailer all their remaining executions. Jails are known to every client, votes and executions are handled by the host.
/// </summary>
public static class JailerUtilities
{
    // Jailer id -> jailed player id. Known to every client.
    public static readonly Dictionary<byte, byte> Targets = new();

    // Executions left per Jailer. Changed through JailerRpc, only the host reads them.
    private static readonly Dictionary<byte, int> Uses = new();

    // Host only.
    private static readonly HashSet<byte> HasVoted = new();
    private static readonly HashSet<byte> Execute = new();

    public static bool HasTarget(byte jailerId) => Targets.ContainsKey(jailerId);

    public static int GetUses(byte jailerId)
    {
        if (!Uses.TryGetValue(jailerId, out var uses))
        {
            uses = (int)OptionGroupSingleton<JailerOptions>.Instance.MaxExecutions;
            Uses[jailerId] = uses;
        }

        return uses;
    }

    public static void SetUses(byte jailerId, int uses)
    {
        Uses[jailerId] = uses;
    }

    private static bool CanBeExecuted(RoleBehaviour role)
    {
        var options = OptionGroupSingleton<JailerOptions>.Instance;
        var group = (role as ICustomRole)?.RoleOptionsGroup;

        if (RoleTeamChecks.IsCoven(role))
        {
            return options.CovenCanBeExecuted;
        }

        if (RoleTeamChecks.IsNeutral(role))
        {
            return (group == LaunchpadRoleGroups.NeutralBenign && options.BenignCanBeExecuted)
                   || (group == LaunchpadRoleGroups.NeutralEvil && options.EvilCanBeExecuted)
                   || (group == LaunchpadRoleGroups.NeutralKilling && options.KillingCanBeExecuted);
        }

        return RoleTeamChecks.IsImpostorTeam(role)
               || (group == LaunchpadRoleGroups.CrewmateKilling && options.CrewKillingCanBeExecuted);
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            Targets.Clear();
            Uses.Clear();
            HasVoted.Clear();
            Execute.Clear();
            return;
        }

        // A meeting just ended. Only the host executes and then clears every Jailer's jail for all clients.
        if (!AmongUsClient.Instance.AmHost)
        {
            return;
        }

        foreach (var (jailerId, targetId) in Targets.ToArray())
        {
            var jailer = AbilityUtils.GetPlayer(jailerId);
            var target = AbilityUtils.GetPlayer(targetId);
            var uses = GetUses(jailerId);

            if (Execute.Contains(jailerId) && jailer && !jailer!.Data.IsDead && !jailer.Data.Disconnected
                && target && !target!.Data.IsDead && !target.Data.Disconnected)
            {
                jailer.RpcCustomMurder(target, resetKillTimer: false, teleportMurderer: false, showKillAnim: false);
                uses = CanBeExecuted(target.Data.Role) ? uses - 1 : 0;
            }

            if (jailer)
            {
                jailer!.RpcJailerReset(uses);
            }
            else
            {
                Targets.Remove(jailerId);
            }
        }

        HasVoted.Clear();
        Execute.Clear();
    }

    [RegisterEvent]
    public static void OnVote(HandleVoteEvent @event)
    {
        if (!AmongUsClient.Instance.AmHost || @event.TargetId >= (byte)SpecialVotes.Confirm)
        {
            return;
        }

        var voter = @event.Player;
        if (!voter || !voter.Data || voter.Data.Role is not JailerRole || !Targets.TryGetValue(voter.PlayerId, out var jailed)
            || !HasVoted.Add(voter.PlayerId))
        {
            return;
        }

        // Only the first vote counts.
        if (@event.TargetId == jailed && GetUses(voter.PlayerId) > 0)
        {
            Execute.Add(voter.PlayerId);
        }
    }

    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent @event)
    {
        var local = PlayerControl.LocalPlayer;
        if (!local || !local.Data || local.Data.IsDead)
        {
            return;
        }

        if (OptionGroupSingleton<JailerOptions>.Instance.NotifyJailed && Targets.ContainsValue(local.PlayerId))
        {
            RpcWelcomeMessage.ShowLocal(MiraLocaleManager.Get("launchpad.jailer.jailed", "You were jailed by the Jailer!"));
        }

        if (local.Data.Role is JailerRole && Targets.TryGetValue(local.PlayerId, out var targetId))
        {
            var mark = $" <color=#{ColorUtility.ToHtmlStringRGB(LaunchpadPalette.JailerColor)}>⊠</color>";
            foreach (var state in @event.MeetingHud.playerStates)
            {
                if (state.NameText && state.PlayerId == targetId)
                {
                    state.NameText.text += mark;
                }
            }
        }
    }
}
