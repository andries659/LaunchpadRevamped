using System.Collections.Generic;
using System.Linq;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Roles.Coven;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Networking;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Voodoo Master). The Voodoo Master puts dolls on players. While a doll is out, a non-Coven player who attacks the
/// Voodoo Master kills one of the dolls instead. Dolls and the number made this round are only changed through VoodooMasterRpc, so
/// every client agrees. The host does the redirecting. Everything resets when a meeting ends.
/// </summary>
public static class VoodooMasterUtilities
{
    public static readonly Dictionary<byte, List<byte>> Dolls = new();
    private static readonly Dictionary<byte, int> MadeThisRound = new();

    private static bool _redirecting;

    public static string TagName(byte masterId) => $"VoodooDoll{masterId}";

    public static int Made(byte masterId) => MadeThisRound.TryGetValue(masterId, out var count) ? count : 0;

    public static bool IsDoll(byte masterId, byte targetId) => Dolls.TryGetValue(masterId, out var list) && list.Contains(targetId);

    public static void AddDoll(byte masterId, byte targetId)
    {
        if (!Dolls.TryGetValue(masterId, out var list))
        {
            list = new List<byte>();
            Dolls[masterId] = list;
        }

        list.Add(targetId);
        MadeThisRound[masterId] = Made(masterId) + 1;

        // The Voodoo Master and the whole Coven see the dolls.
        RoleTagUtilities.Add(AbilityUtils.GetPlayer(targetId), TagName(masterId), "✂", LaunchpadPalette.VoodooMasterColor, _ =>
        {
            var local = PlayerControl.LocalPlayer;
            return local && local.Data && (local.Data.IsDead || local.PlayerId == masterId || CovenUtils.IsCoven(local));
        });
    }

    public static void RemoveDoll(byte masterId, byte targetId)
    {
        if (Dolls.TryGetValue(masterId, out var list))
        {
            list.Remove(targetId);
        }

        RoleTagUtilities.Remove(AbilityUtils.GetPlayer(targetId), TagName(masterId));
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        // A new game or a finished meeting: every doll is gone and the dolls for the new round can be made.
        foreach (var (masterId, list) in Dolls.ToArray())
        {
            foreach (var id in list.ToArray())
            {
                RemoveDoll(masterId, id);
            }
        }

        Dolls.Clear();
        MadeThisRound.Clear();
    }

    // The host turns an attack on the Voodoo Master into an attack on one of their dolls.
    [RegisterEvent]
    public static void OnBeforeMurder(BeforeMurderEvent @event)
    {
        var killer = @event.Source;
        var master = @event.Target;
        if (!AmongUsClient.Instance.AmHost || _redirecting || @event.IsCancelled || !killer || !master || killer == master
            || !master.Data || master.Data.IsDead || master.Data.Role is not VoodooMasterRole || CovenUtils.IsCoven(killer)
            || !Dolls.TryGetValue(master.PlayerId, out var list))
        {
            return;
        }

        var candidates = list.Select(AbilityUtils.GetPlayer)
            .Where(doll => doll && doll!.Data && !doll.Data.IsDead && !doll.Data.Disconnected && doll != killer)
            .ToList();
        if (candidates.Count == 0)
        {
            return;
        }

        var chosen = candidates[Random.Range(0, candidates.Count)]!;
        @event.Cancel();

        _redirecting = true;
        try
        {
            killer.RpcCustomMurder(chosen, resetKillTimer: false, teleportMurderer: false, showKillAnim: false);
        }
        finally
        {
            _redirecting = false;
        }

        master.RpcVoodooConsume(chosen.PlayerId);
    }
}
