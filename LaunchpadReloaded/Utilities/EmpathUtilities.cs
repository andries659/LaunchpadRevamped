using System.Collections.Generic;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Crewmate;
using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Translation;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Empath). The Empath picks a player and then senses them: Guilty if they have killed, Agitated if they
/// are an Impostor, Calm otherwise. A player who kills the Empath is Burdened, which multiplies their kill cooldown.
/// The reading is worked out on the Empath's own client from data every client has (kill counts, roles). The burden is
/// recorded on every client from the murder event, so all clients agree on it.
/// </summary>
public static class EmpathUtilities
{
    private const int NoSelection = -1;

    private static int _selected = NoSelection;
    private static readonly HashSet<byte> Burdened = new();

    public static bool HasSelection => _selected != NoSelection;

    public static PlayerControl? SelectedPlayer => HasSelection ? AbilityUtils.GetPlayer((byte)_selected) : null;

    public static void Select(PlayerControl player)
    {
        _selected = player.PlayerId;
    }

    public static void ClearSelection()
    {
        _selected = NoSelection;
    }

    public static bool IsBurdened(byte playerId) => Burdened.Contains(playerId);

    public static string Reading(PlayerControl player)
    {
        if (KillTracker.Count(player.PlayerId) > 0)
        {
            return MiraLocaleManager.Get("launchpad.empath.guilty", "Guilty");
        }

        return RoleTeamChecks.IsImpostorTeam(player.Data.Role)
            ? MiraLocaleManager.Get("launchpad.empath.agitated", "Agitated")
            : MiraLocaleManager.Get("launchpad.empath.calm", "Calm");
    }

    public static void Notify(string text)
    {
        MiraAPI.Utilities.Helpers.CreateAndShowNotification(text, LaunchpadPalette.EmpathColor);
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            Burdened.Clear();
            ClearSelection();
        }
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        var killer = @event.Source;
        var victim = @event.Target;
        if (!killer || !victim || killer == victim || !victim.Data || victim.Data.Role is not EmpathRole)
        {
            return;
        }

        if (!Burdened.Add(killer.PlayerId) || !killer.AmOwner)
        {
            return;
        }

        Notify(MiraLocaleManager.Get("launchpad.empath.burdened", "You are burdened: your kill cooldown is longer."));

        // Apply the burden right away. Only the vanilla kill timer is affected, roles with their own kill buttons keep theirs.
        if (killer.Data && ModifierHelpers.HasVanillaKillButton(killer.Data.Role))
        {
            killer.SetKillTimer(ModifierHelpers.BaseKillCooldown);
        }
    }
}
