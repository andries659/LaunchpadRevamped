using System.Collections.Generic;
using System.Linq;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Coven;
using LaunchpadRevamped.Roles.Coven;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Translation;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Potion Master). Two potions: Reveal shows a player's role to the Potion Master for good, Barrier stops anyone from
/// killing the protected player until the next meeting ends. Who has which potion, and how many are left, is only changed through
/// PotionMasterRpc so every client agrees. The host enforces the barrier. The potion currently selected is the Potion Master's own choice.
/// </summary>
public static class PotionMasterUtilities
{
    public const byte Reveal = 0;
    public const byte Barrier = 1;

    public static readonly Dictionary<byte, HashSet<byte>> Reveals = new();
    public static readonly Dictionary<byte, HashSet<byte>> Barriers = new();
    private static readonly Dictionary<byte, int> RevealsLeft = new();
    private static readonly Dictionary<byte, int> BarriersLeft = new();

    // The potion the local Potion Master has selected.
    public static byte Mode { get; set; } = Reveal;

    public static int Left(byte masterId, byte mode)
    {
        var options = OptionGroupSingleton<PotionMasterOptions>.Instance;
        var dictionary = mode == Reveal ? RevealsLeft : BarriersLeft;
        if (!dictionary.TryGetValue(masterId, out var left))
        {
            left = (int)(mode == Reveal ? options.MaxReveals : options.MaxBarriers);
            dictionary[masterId] = left;
        }

        return left;
    }

    public static void Use(byte masterId, byte mode, byte targetId)
    {
        var dictionary = mode == Reveal ? RevealsLeft : BarriersLeft;
        dictionary[masterId] = Left(masterId, mode) - 1;
        var sets = mode == Reveal ? Reveals : Barriers;
        if (!sets.TryGetValue(masterId, out var set))
        {
            set = new HashSet<byte>();
            sets[masterId] = set;
        }

        set.Add(targetId);
    }

    public static bool Has(Dictionary<byte, HashSet<byte>> sets, byte masterId, byte targetId)
    {
        return sets.TryGetValue(masterId, out var set) && set.Contains(targetId);
    }

    public static string TagName(string kind, byte masterId) => $"Potion{kind}{masterId}";

    private static void ClearBarriers()
    {
        foreach (var (masterId, targets) in Barriers.ToArray())
        {
            foreach (var targetId in targets)
            {
                RoleTagUtilities.Remove(AbilityUtils.GetPlayer(targetId), TagName("Barrier", masterId));
            }
        }

        Barriers.Clear();
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        // Barriers end when a meeting is over. A new game wipes everything.
        ClearBarriers();
        if (!@event.TriggeredByIntro)
        {
            return;
        }

        foreach (var (masterId, targets) in Reveals.ToArray())
        {
            foreach (var targetId in targets)
            {
                RoleTagUtilities.Remove(AbilityUtils.GetPlayer(targetId), TagName("Reveal", masterId));
            }
        }

        Reveals.Clear();
        RevealsLeft.Clear();
        BarriersLeft.Clear();
        Mode = Reveal;
    }

    // The host blocks every attack on a protected player (the Potion Master's own attacks excepted) and tells the attacker.
    [RegisterEvent]
    public static void OnBeforeMurder(BeforeMurderEvent @event)
    {
        var killer = @event.Source;
        var target = @event.Target;
        if (!AmongUsClient.Instance.AmHost || @event.IsCancelled || !killer || !target || killer == target)
        {
            return;
        }

        foreach (var (masterId, targets) in Barriers)
        {
            var master = AbilityUtils.GetPlayer(masterId);
            if (targets.Contains(target.PlayerId) && masterId != killer.PlayerId && master && master!.Data && !master.Data.IsDead)
            {
                @event.Cancel();
                killer.RpcPotionBlocked();
                return;
            }
        }
    }
}
