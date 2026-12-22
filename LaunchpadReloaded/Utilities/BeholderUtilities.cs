using System.Collections.Generic;
using System.Linq;
using LaunchpadRevamped.Options.Roles.Neutral;
using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Beholder). Once per round the Beholder fires a random enabled ray at a player: blind, freeze, death or consume.
/// After using a ray the Beholder cannot kill (or fire again) until the next meeting ends. Every client keeps the same list of
/// Beholders who have used their ray, and the host enforces the kill block and picks the ray.
/// </summary>
public static class BeholderUtilities
{
    public enum Ray : byte
    {
        Blind = 0,
        Freeze = 1,
        Death = 2,
        Consume = 3,
    }

    public static readonly HashSet<byte> Used = new();

    public static Ray[] EnabledRays()
    {
        var options = OptionGroupSingleton<BeholderOptions>.Instance;
        var rays = new List<Ray>();
        if (options.EnableBlindRay)
        {
            rays.Add(Ray.Blind);
        }

        if (options.EnableFreezeRay)
        {
            rays.Add(Ray.Freeze);
        }

        if (options.EnableDeathRay)
        {
            rays.Add(Ray.Death);
        }

        if (options.EnableConsumeRay)
        {
            rays.Add(Ray.Consume);
        }

        return rays.ToArray();
    }

    /// <summary>The "consumed" look: same name, but grey and with nothing on. It stays for the rest of the game.</summary>
    public static void ApplyConsumedLook(PlayerControl player)
    {
        var type = player.CurrentOutfitType;
        if (!player.Data.Outfits.TryGetValue(type, out var current))
        {
            return;
        }

        player.RawSetOutfit(new NetworkedPlayerInfo.PlayerOutfit
        {
            PlayerName = current.PlayerName,
            ColorId = 15,
            HatId = string.Empty,
            SkinId = string.Empty,
            VisorId = string.Empty,
            PetId = string.Empty,
            NamePlateId = current.NamePlateId,
        }, type);
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        Used.Clear();
    }

    // The host stops a Beholder who has already used their ray from killing this round.
    [RegisterEvent]
    public static void OnBeforeMurder(BeforeMurderEvent @event)
    {
        var killer = @event.Source;
        if (AmongUsClient.Instance.AmHost && killer && killer.Data && killer.Data.Role is BeholderRole && Used.Contains(killer.PlayerId))
        {
            @event.Cancel();
        }
    }
}
