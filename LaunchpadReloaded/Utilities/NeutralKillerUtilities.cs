using System.Collections;
using System.Linq;
using LaunchpadRevamped.GameOver;
using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameEnd;
using Reactor.Utilities;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Win check for the Neutral killers (Assassin, Beholder, Shroud, Glitch, Pelican). Like TOHO, a Neutral killer wins when they are alive and at most one
/// other player is left. Only the host decides, after each kill and after each meeting.
/// </summary>
public static class NeutralKillerUtilities
{
    private static bool _checking;
    private static bool _won;

    private static IEnumerator CoCheck(float delay)
    {
        _checking = true;
        yield return new WaitForSeconds(delay);
        _checking = false;

        if (_won || !AmongUsClient.Instance.AmHost || !ShipStatus.Instance || MeetingHud.Instance)
        {
            yield break;
        }

        var alive = PlayerControl.AllPlayerControls.ToArray()
            .Where(player => player && player.Data && !player.Data.IsDead && !player.Data.Disconnected)
            .ToArray();
        var killer = alive.FirstOrDefault(player => player.Data.Role is AssassinRole or BeholderRole or ShroudRole or GlitchRole or PelicanRole);
        if (!killer || alive.Length - 1 > 1)
        {
            yield break;
        }

        _won = true;
        switch (killer!.Data.Role)
        {
            case AssassinRole:
                CustomGameOver.Trigger<AssassinGameOver>([killer.Data]);
                break;
            case BeholderRole:
                CustomGameOver.Trigger<BeholderGameOver>([killer.Data]);
                break;
            case ShroudRole:
                CustomGameOver.Trigger<ShroudGameOver>([killer.Data]);
                break;
            case GlitchRole:
                CustomGameOver.Trigger<GlitchGameOver>([killer.Data]);
                break;
            default:
                CustomGameOver.Trigger<PelicanGameOver>([killer.Data]);
                break;
        }
    }

    private static void Schedule(float delay)
    {
        if (AmongUsClient.Instance.AmHost && !_checking && !_won)
        {
            Coroutines.Start(CoCheck(delay));
        }
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            _won = false;
            _checking = false;
            return;
        }

        Schedule(1f);
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        Schedule(0.5f);
    }
}
