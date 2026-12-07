using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Kidnapper). The Kidnapper marks a player, then pulls them to wherever the Kidnapper stands and kills them.
/// The mark is only known to the Kidnapper, so it lives on their own client. The kill is a normal kill.
/// </summary>
public static class KidnapperUtilities
{
    public const byte None = byte.MaxValue;

    public static byte Marked { get; set; } = None;

    public static PlayerControl? MarkedPlayer
    {
        get
        {
            var player = Marked == None ? null : AbilityUtils.GetPlayer(Marked);
            return player && player!.Data && !player.Data.IsDead && !player.Data.Disconnected ? player : null;
        }
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        Marked = None;
    }

    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent @event)
    {
        Marked = None;
    }
}
