using System.Collections.Generic;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Crewmate;
using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Player;
using MiraAPI.GameOptions;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Mechanic). The Mechanic's uses are changed only through MechanicRpc (+ for tasks, - for fixes), so every
/// client adds up the same amounts. Only the host reads them, to decide on a fix.
/// </summary>
public static class MechanicUtilities
{
    private static readonly Dictionary<byte, float> Uses = new();

    public static float GetUses(byte playerId)
    {
        if (!Uses.TryGetValue(playerId, out var uses))
        {
            uses = OptionGroupSingleton<MechanicOptions>.Instance.SkillLimit;
            Uses[playerId] = uses;
        }

        return uses;
    }

    public static void AddUses(byte playerId, float delta)
    {
        Uses[playerId] = System.Math.Max(0f, GetUses(playerId) + delta);
    }

    /// <summary>Host only. Takes the cost from the Mechanic's uses if they have enough.</summary>
    public static bool TrySpend(PlayerControl mechanic, float cost)
    {
        if (GetUses(mechanic.PlayerId) < cost)
        {
            return false;
        }

        mechanic.RpcMechanicUses(-cost);
        return true;
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            Uses.Clear();
        }
    }

    [RegisterEvent]
    public static void OnTaskCompleted(CompleteTaskEvent @event)
    {
        var player = @event.Player;
        if (!player || !player.AmOwner || !player.Data || player.Data.IsDead || player.Data.Role is not MechanicRole)
        {
            return;
        }

        var gain = OptionGroupSingleton<MechanicOptions>.Instance.UseGainPerTask;
        if (gain > 0f)
        {
            player.RpcMechanicUses(gain);
        }
    }
}
