using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Crewmate;
using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.GameOptions;
using MiraAPI.Roles;
using Reactor.Utilities;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Psychic). The Psychic sees a few names in red on the meeting screen: one player who really counts as
/// evil (by the settings) plus random others. The list is only information for the Psychic and nothing else depends on it, so it
/// is picked on the Psychic's own client from roles every client knows. No networking is needed.
/// </summary>
public static class PsychicUtilities
{
    private const float FirstPickDelay = 10f;

    private static readonly HashSet<byte> Reds = new();

    public static void Reset()
    {
        Reds.Clear();
    }

    private static bool IsEvil(PlayerControl player)
    {
        var role = player.Data.Role;
        var options = OptionGroupSingleton<PsychicOptions>.Instance;
        var group = (role as ICustomRole)?.RoleOptionsGroup;

        if (RoleTeamChecks.IsCoven(role))
        {
            return options.CovenRed;
        }

        if (RoleTeamChecks.IsNeutral(role))
        {
            return (group == LaunchpadRoleGroups.NeutralBenign && options.BenignRed)
                   || (group == LaunchpadRoleGroups.NeutralEvil && options.EvilRed)
                   || (group == LaunchpadRoleGroups.NeutralKilling && options.KillingRed);
        }

        return RoleTeamChecks.IsImpostorTeam(role)
               || (group == LaunchpadRoleGroups.CrewmateKilling && options.CrewKillingRed);
    }

    private static void Pick()
    {
        var local = PlayerControl.LocalPlayer;
        Reds.Clear();

        var alive = PlayerControl.AllPlayerControls.ToArray()
            .Where(player => player && player != local && player.Data && !player.Data.IsDead && !player.Data.Disconnected)
            .ToList();

        var evil = alive.Where(IsEvil).ToList();
        if (evil.Count > 0)
        {
            Reds.Add(evil[Random.Range(0, evil.Count)].PlayerId);
        }

        var others = alive.Select(player => player.PlayerId).Where(id => !Reds.Contains(id)).ToList();
        var count = (int)OptionGroupSingleton<PsychicOptions>.Instance.VisionCount;
        while (Reds.Count < count && others.Count > 0)
        {
            var index = Random.Range(0, others.Count);
            Reds.Add(others[index]);
            others.RemoveAt(index);
        }
    }

    // Without "Fresh Vision" the list is picked once, shortly after the game starts.
    private static IEnumerator CoFirstPick()
    {
        for (var elapsed = 0f; elapsed < FirstPickDelay; elapsed += Time.deltaTime)
        {
            yield return null;
        }

        var local = PlayerControl.LocalPlayer;
        if (local && local.Data && !local.Data.IsDead && local.Data.Role is PsychicRole && Reds.Count == 0)
        {
            Pick();
        }
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (!@event.TriggeredByIntro)
        {
            return;
        }

        Reds.Clear();
        if (!OptionGroupSingleton<PsychicOptions>.Instance.Fresh)
        {
            Coroutines.Start(CoFirstPick());
        }
    }

    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent @event)
    {
        var local = PlayerControl.LocalPlayer;
        if (!local || !local.Data || local.Data.IsDead || local.Data.Role is not PsychicRole)
        {
            return;
        }

        if (OptionGroupSingleton<PsychicOptions>.Instance.Fresh || Reds.Count == 0)
        {
            Pick();
        }

        foreach (var state in @event.MeetingHud.playerStates)
        {
            if (state.NameText && Reds.Contains(state.PlayerId))
            {
                state.NameText.color = Palette.ImpostorRed;
            }
        }
    }
}
