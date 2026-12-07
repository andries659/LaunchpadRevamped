using System.Collections.Generic;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Lets a role set its own kill cooldown right after a kill. The game sets the kill timer itself at about the same moment, so for
/// one second after a kill the override also replaces that timer (see KillCooldownOverridePatch). Only the owner's client uses it.
/// </summary>
public static class KillCooldownOverride
{
    private const float Window = 1f;

    private static readonly Dictionary<byte, (float Seconds, float Until)> Active = new();

    public static void Set(PlayerControl player, float seconds)
    {
        Active[player.PlayerId] = (seconds, Time.time + Window);
        player.SetKillTimer(seconds);
    }

    public static bool TryGet(byte playerId, out float seconds)
    {
        if (Active.TryGetValue(playerId, out var entry) && Time.time <= entry.Until)
        {
            seconds = entry.Seconds;
            return true;
        }

        seconds = 0f;
        return false;
    }
}
