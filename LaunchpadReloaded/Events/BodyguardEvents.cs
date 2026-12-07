using System.Collections.Generic;
using System.Linq;
using LaunchpadRevamped.Options.Roles.Crewmate;
using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Networking;
using UnityEngine;

namespace LaunchpadRevamped.Events;

/// <summary>
/// Ported from TOHO (Bodyguard). When a player is attacked within the protect radius of a living Bodyguard, the host cancels
/// the attack. The Bodyguard kills the attacker and dies with them. The host decides, like the other kill protections.
/// </summary>
public static class BodyguardEvents
{
    // Bodyguards currently resolving a sacrifice, so their own kill is not intercepted by another Bodyguard.
    private static readonly HashSet<byte> Sacrificing = new();

    [RegisterEvent]
    public static void OnBeforeMurder(BeforeMurderEvent @event)
    {
        if (!AmongUsClient.Instance.AmHost || @event.IsCancelled || @event.IgnoreDefense)
        {
            return;
        }

        var attacker = @event.Source;
        var target = @event.Target;
        if (!attacker || !target || attacker == target || !attacker.Data || !target.Data
            || attacker.Data.IsDead || target.Data.IsDead || Sacrificing.Contains(attacker.PlayerId))
        {
            return;
        }

        var radius = OptionGroupSingleton<BodyguardOptions>.Instance.ProtectRadius;
        var guard = PlayerControl.AllPlayerControls.ToArray().FirstOrDefault(player =>
            player && player != attacker && player != target && player.Data && !player.Data.IsDead
            && !player.Data.Disconnected && player.Data.Role is BodyguardRole
            && Vector2.Distance(player.GetTruePosition(), target.GetTruePosition()) <= radius);

        if (!guard)
        {
            return;
        }

        @event.Cancel();

        Sacrificing.Add(guard!.PlayerId);
        try
        {
            guard.RpcCustomMurder(attacker, resetKillTimer: false, teleportMurderer: false, showKillAnim: false);
            guard.RpcCustomMurder(guard, resetKillTimer: false, createDeadBody: true, teleportMurderer: false, showKillAnim: false);
        }
        finally
        {
            Sacrificing.Remove(guard.PlayerId);
        }
    }
}
