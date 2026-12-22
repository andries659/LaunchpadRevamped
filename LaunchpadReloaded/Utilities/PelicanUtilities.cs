using System.Collections.Generic;
using System.Linq;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Networking;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Pelican). The Pelican's kill button swallows a player: they are moved to a spot outside the map and cannot report.
/// When the next meeting starts every swallowed player dies, unless the Pelican was killed first, in which case they are put back
/// where the Pelican died. Every client keeps the same list of swallowed players, and the host moves and kills them.
/// </summary>
public static class PelicanUtilities
{
    // Pelican id -> ids of the players they have swallowed.
    public static readonly Dictionary<byte, HashSet<byte>> Eaten = new();

    public static int EatenCount(byte pelicanId) => Eaten.TryGetValue(pelicanId, out var set) ? set.Count : 0;

    public static bool IsEaten(byte playerId) => Eaten.Values.Any(set => set.Contains(playerId));

    public static Vector2 BlackRoom()
    {
        var ship = ShipStatus.Instance;
        if (ship.TryCast<PolusShipStatus>())
        {
            return new Vector2(42.6f, -19.9f);
        }

        if (ship.TryCast<AirshipStatus>())
        {
            return new Vector2(-16.8f, -6.2f);
        }

        if (ship.TryCast<FungleShipStatus>())
        {
            return new Vector2(9.6f, 23.2f);
        }

        return ship.TryCast<MiraShipStatus>() ? new Vector2(-11.4f, 8.2f) : new Vector2(-27f, 3.3f);
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            Eaten.Clear();
        }
    }

    // The host kills everyone a Pelican has swallowed as soon as a meeting (or an emergency meeting) starts.
    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent @event)
    {
        if (!AmongUsClient.Instance.AmHost)
        {
            return;
        }

        foreach (var (pelicanId, swallowed) in Eaten.ToArray())
        {
            var pelican = AbilityUtils.GetPlayer(pelicanId);
            foreach (var id in swallowed.ToArray())
            {
                var victim = AbilityUtils.GetPlayer(id);
                if (victim && victim!.Data && !victim.Data.IsDead && !victim.Data.Disconnected)
                {
                    var killer = pelican && !pelican!.Data.IsDead ? pelican : victim;
                    killer.RpcCustomMurder(victim, resetKillTimer: false, createDeadBody: false, teleportMurderer: false, showKillAnim: false);
                }
            }

            (pelican ? pelican! : PlayerControl.LocalPlayer).RpcPelicanRelease(pelicanId);
        }
    }

    // A Pelican killed outside a meeting puts everyone they swallowed back where they died.
    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        var victim = @event.Target;
        if (!AmongUsClient.Instance.AmHost || !victim || MeetingHud.Instance || !Eaten.TryGetValue(victim.PlayerId, out var swallowed) || swallowed.Count == 0)
        {
            return;
        }

        var position = victim.GetTruePosition();
        foreach (var id in swallowed.ToArray())
        {
            var player = AbilityUtils.GetPlayer(id);
            if (player && !player!.Data.IsDead)
            {
                player.NetTransform.RpcSnapTo(position);
            }
        }

        victim.RpcPelicanRelease(victim.PlayerId);
    }
}
