using LaunchpadRevamped.Components;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>Small helpers for the name tags the Coven roles put on players (a text shown next to the name for whoever may see it).</summary>
public static class RoleTagUtilities
{
    public static void Add(PlayerControl? player, string name, string text, Color color, System.Func<PlayerControl, bool> visible)
    {
        var tags = player ? player!.GetTagManager() : null;
        if (!tags || tags!.GetTagByName(name).HasValue)
        {
            return;
        }

        tags.AddTag(new PlayerTag(name, text, color) { IsLocallyVisible = visible });
    }

    public static void Remove(PlayerControl? player, string name)
    {
        var tags = player ? player!.GetTagManager() : null;
        var tag = tags ? tags!.GetTagByName(name) : null;
        if (tag.HasValue)
        {
            tags!.RemoveTag(tag.Value);
        }
    }
}
