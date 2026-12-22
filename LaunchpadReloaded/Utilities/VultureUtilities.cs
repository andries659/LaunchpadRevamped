using System.Collections.Generic;
using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Vulture). Bodies eaten per Vulture are counted through VultureRpc, so every client has the same numbers.
/// How many a Vulture has eaten this round is only the Vulture's own business and is kept on their client.
/// </summary>
public static class VultureUtilities
{
    private static readonly Dictionary<byte, int> Eaten = new();

    public static int EatenThisRound { get; set; }

    public static int GetEaten(byte vultureId) => Eaten.TryGetValue(vultureId, out var count) ? count : 0;

    public static int AddEaten(byte vultureId)
    {
        var count = GetEaten(vultureId) + 1;
        Eaten[vultureId] = count;
        return count;
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        EatenThisRound = 0;
        if (@event.TriggeredByIntro)
        {
            Eaten.Clear();
        }
    }

    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent @event)
    {
        EatenThisRound = 0;
    }
}
