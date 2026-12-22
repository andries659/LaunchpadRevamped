using System.Collections.Generic;
using System.Linq;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Networking;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Shroud). The Shroud's kill button shrouds a player instead of killing. A shrouded player kills the first
/// player who comes within kill range (credited to the Shroud), and if they have not killed anyone by the end of the next meeting
/// they die. Every client keeps the same list of shrouded players, and only the host does the killing.
/// </summary>
public static class ShroudUtilities
{
    // Shrouded player id -> Shroud id.
    public static readonly Dictionary<byte, byte> Shrouded = new();

    private static PlayerControl? NearestVictim(PlayerControl shrouded)
    {
        var range = AbilityUtils.KillRange();
        var position = shrouded.GetTruePosition();
        PlayerControl? nearest = null;
        var best = float.MaxValue;

        foreach (var other in PlayerControl.AllPlayerControls.ToArray())
        {
            if (!other || other == shrouded || !other.Data || other.Data.IsDead || other.Data.Disconnected
                || other.Data.Role is ShroudRole || other.inVent || other.inMovingPlat)
            {
                continue;
            }

            var distance = Vector2.Distance(position, other.GetTruePosition());
            if (distance <= range && distance < best)
            {
                best = distance;
                nearest = other;
            }
        }

        return nearest;
    }

    /// <summary>Host only, every frame: a shrouded player who has someone in range kills them.</summary>
    public static void HostTick()
    {
        if (!AmongUsClient.Instance.AmHost || Shrouded.Count == 0 || !ShipStatus.Instance || MeetingHud.Instance)
        {
            return;
        }

        foreach (var (shroudedId, shroudId) in Shrouded.ToArray())
        {
            var shrouded = AbilityUtils.GetPlayer(shroudedId);
            if (!shrouded || !shrouded!.Data || shrouded.Data.IsDead || shrouded.Data.Disconnected)
            {
                PlayerControl.LocalPlayer.RpcShroudClear(shroudedId);
                continue;
            }

            if (shrouded.inVent || shrouded.inMovingPlat)
            {
                continue;
            }

            var victim = NearestVictim(shrouded);
            if (!victim)
            {
                continue;
            }

            // Cleared first, so a second pass in the same moment cannot use the same shroud twice.
            PlayerControl.LocalPlayer.RpcShroudClear(shroudedId);
            var shroud = AbilityUtils.GetPlayer(shroudId);
            var killer = shroud && !shroud!.Data.IsDead && !shroud.Data.Disconnected ? shroud : shrouded;
            killer.RpcCustomMurder(victim!, resetKillTimer: false, teleportMurderer: false, showKillAnim: false);
        }
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            Shrouded.Clear();
            return;
        }

        // A meeting just ended. Whoever is still shrouded dies, as long as their Shroud is still alive.
        if (!AmongUsClient.Instance.AmHost)
        {
            return;
        }

        foreach (var (shroudedId, shroudId) in Shrouded.ToArray())
        {
            var shrouded = AbilityUtils.GetPlayer(shroudedId);
            var shroud = AbilityUtils.GetPlayer(shroudId);
            if (shrouded && !shrouded!.Data.IsDead && shroud && !shroud!.Data.IsDead && !shroud.Data.Disconnected)
            {
                shroud.RpcCustomMurder(shrouded, resetKillTimer: false, teleportMurderer: false, showKillAnim: false);
            }

            PlayerControl.LocalPlayer.RpcShroudClear(shroudedId);
        }
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        if (@event.Target)
        {
            Shrouded.Remove(@event.Target.PlayerId);
        }
    }

    // Shrouded players are marked on the meeting screen for everyone.
    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent @event)
    {
        if (Shrouded.Count == 0)
        {
            return;
        }

        var mark = $" <color=#{ColorUtility.ToHtmlStringRGB(LaunchpadPalette.ShroudColor)}>◈</color>";
        foreach (var state in @event.MeetingHud.playerStates)
        {
            if (state.NameText && Shrouded.ContainsKey(state.PlayerId))
            {
                state.NameText.text += mark;
            }
        }
    }
}
