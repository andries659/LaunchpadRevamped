using System.Collections.Generic;
using System.Linq;
using LaunchpadRevamped.Options.Roles.Coven;
using LaunchpadRevamped.Roles.Coven;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Modifiers.Types;
using MiraAPI.Roles;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Harvester). The Harvester picks two players, and when the next meeting starts those two swap their game modifiers.
/// Also, while a Harvester is alive, a Coven member who kills someone takes some of the victim's game modifiers. The picks are only
/// changed through HarvesterRpc so every client agrees, and the host does the swapping and stealing with MiraAPI's own modifier
/// messages, which every client then applies.
/// </summary>
public static class HarvesterUtilities
{
    public static readonly Dictionary<byte, List<byte>> Picks = new();

    public static int PickCount(byte harvesterId) => Picks.TryGetValue(harvesterId, out var list) ? list.Count : 0;

    private static void Swap(PlayerControl a, PlayerControl b)
    {
        var modifiersA = a.GetModifiers<GameModifier>().ToArray();
        var modifiersB = b.GetModifiers<GameModifier>().ToArray();

        foreach (var modifier in modifiersA)
        {
            a.RpcRemoveModifier(modifier.UniqueId);
        }

        foreach (var modifier in modifiersB)
        {
            b.RpcRemoveModifier(modifier.UniqueId);
        }

        foreach (var modifier in modifiersA)
        {
            b.RpcAddModifier(modifier.GetType());
        }

        foreach (var modifier in modifiersB)
        {
            a.RpcAddModifier(modifier.GetType());
        }
    }

    private static bool Usable(PlayerControl? player)
    {
        return player && player!.Data && !player.Data.IsDead && !player.Data.Disconnected;
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        // The picks only last until the meeting that follows them.
        Picks.Clear();
    }

    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent @event)
    {
        if (!AmongUsClient.Instance.AmHost)
        {
            return;
        }

        foreach (var (harvesterId, list) in Picks.ToArray())
        {
            var harvester = AbilityUtils.GetPlayer(harvesterId);
            if (list.Count != 2 || !Usable(harvester))
            {
                continue;
            }

            var first = AbilityUtils.GetPlayer(list[0]);
            var second = AbilityUtils.GetPlayer(list[1]);
            if (Usable(first) && Usable(second))
            {
                Swap(first!, second!);
            }
        }
    }

    // While a Harvester is alive, a Coven member's kill takes some of the victim's modifiers.
    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        var killer = @event.Source;
        var victim = @event.Target;
        if (!AmongUsClient.Instance.AmHost || !killer || !victim || killer == victim || !CovenUtils.IsCoven(killer)
            || !CustomRoleUtils.GetActiveRolesOfType<HarvesterRole>().Any(role => Usable(role.Player)))
        {
            return;
        }

        var options = OptionGroupSingleton<HarvesterOptions>.Instance;
        var stolen = 0;
        foreach (var modifier in victim.GetModifiers<GameModifier>().ToArray())
        {
            if (stolen >= (int)options.AmountStolen || killer.GetModifiers<GameModifier>().Count() >= (int)options.MaxModifiersCoven)
            {
                break;
            }

            if (killer.HasModifier(modifier.GetType()))
            {
                continue;
            }

            victim.RpcRemoveModifier(modifier.UniqueId);
            killer.RpcAddModifier(modifier.GetType());
            stolen++;
        }
    }
}
