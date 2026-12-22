using System.Collections.Generic;
using System.Linq;
using LaunchpadRevamped.Components;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Utilities;

public static class SchrodingersCatUtilities
{
    // Cat id -> id of the player who first tried to kill them. Set only by the host's message, so every client agrees.
    private static readonly Dictionary<byte, byte> Teammates = new();

    public static bool IsBound(byte catId) => Teammates.ContainsKey(catId);

    public static PlayerControl? GetTeammate(byte catId)
    {
        return Teammates.TryGetValue(catId, out var id) ? AbilityUtils.GetPlayer(id) : null;
    }

    private static string TagName(string kind, byte catId) => $"Cat{kind}{catId}";

    private static void RemoveTag(PlayerControl? player, string name)
    {
        var tags = player ? player!.GetTagManager() : null;
        var tag = tags ? tags!.GetTagByName(name) : null;
        if (tag.HasValue)
        {
            tags!.RemoveTag(tag.Value);
        }
    }

    private static void AddTag(PlayerControl? player, string name, string text, System.Func<PlayerControl, bool> visible)
    {
        var tags = player ? player!.GetTagManager() : null;
        if (!tags || tags!.GetTagByName(name).HasValue)
        {
            return;
        }

        tags.AddTag(new PlayerTag(name, text, LaunchpadPalette.SchrodingersCatColor) { IsLocallyVisible = visible });
    }

    public static void Bind(byte catId, byte killerId)
    {
        Teammates[catId] = killerId;
        var cat = AbilityUtils.GetPlayer(catId);
        var killer = AbilityUtils.GetPlayer(killerId);

        // The teammate is marked for the Cat and for the dead. The Cat is marked for their teammate.
        AddTag(killer, TagName("Teammate", catId), MiraLocaleManager.Get("launchpad.cat.teammate", "Teammate"), _ =>
        {
            var local = PlayerControl.LocalPlayer;
            return local && local.Data && (local.Data.IsDead || local.PlayerId == catId);
        });
        AddTag(cat, TagName("Cat", catId), MiraLocaleManager.Get("launchpad.cat.cat", "Cat"), _ =>
        {
            var local = PlayerControl.LocalPlayer;
            return local && local.Data && (local.Data.IsDead || local.PlayerId == killerId);
        });
    }

    public static void Unbind(PlayerControl cat)
    {
        if (Teammates.TryGetValue(cat.PlayerId, out var killerId))
        {
            RemoveTag(AbilityUtils.GetPlayer(killerId), TagName("Teammate", cat.PlayerId));
        }

        RemoveTag(cat, TagName("Cat", cat.PlayerId));
        Teammates.Remove(cat.PlayerId);
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (!@event.TriggeredByIntro)
        {
            return;
        }

        foreach (var catId in Teammates.Keys.ToArray())
        {
            var cat = AbilityUtils.GetPlayer(catId);
            if (cat)
            {
                Unbind(cat!);
            }
        }

        Teammates.Clear();
    }

    // The host stops the first attack on an unbound Cat, and tells everyone who the Cat now belongs to.
    [RegisterEvent]
    public static void OnBeforeMurder(BeforeMurderEvent @event)
    {
        var killer = @event.Source;
        var cat = @event.Target;
        if (!AmongUsClient.Instance.AmHost || @event.IsCancelled || !killer || !cat || killer == cat || !killer.Data || !cat.Data
            || killer.Data.IsDead || cat.Data.Role is not SchrodingersCatRole || IsBound(cat.PlayerId))
        {
            return;
        }

        @event.Cancel();
        cat.RpcCatBind(killer.PlayerId);
    }
}
