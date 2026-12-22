using System.Collections.Generic;
using LaunchpadRevamped.Buttons.Neutral;
using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Hud;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Glitch). A hacked player cannot report bodies, cannot kill and is thrown out of vents for a while. Every
/// client keeps its own clock for each hack (started when the hack message arrives), and the host enforces the kill block.
/// </summary>
public static class GlitchUtilities
{
    private static readonly Dictionary<byte, float> HackedUntil = new();

    public static bool IsHacked(byte playerId)
    {
        return HackedUntil.TryGetValue(playerId, out var until) && Time.time < until;
    }

    public static void Hack(byte playerId, float duration)
    {
        HackedUntil[playerId] = Time.time + duration;
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            HackedUntil.Clear();
        }
    }

    // A hacked player's kills fail. Decided by the host like every other kill block.
    [RegisterEvent]
    public static void OnBeforeMurder(BeforeMurderEvent @event)
    {
        var killer = @event.Source;
        if (AmongUsClient.Instance.AmHost && killer && killer != @event.Target && IsHacked(killer.PlayerId))
        {
            @event.Cancel();
        }
    }

    // The mimic ends before a meeting starts, like the Swapshifter's swap.
    [RegisterEvent]
    public static void OnReportBody(ReportBodyEvent @event)
    {
        if (PlayerControl.LocalPlayer.Data.Role is GlitchRole && CustomButtonSingleton<MimicButton>.Instance.EffectActive)
        {
            CustomButtonSingleton<MimicButton>.Instance.OnEffectEnd();
        }
    }
}
