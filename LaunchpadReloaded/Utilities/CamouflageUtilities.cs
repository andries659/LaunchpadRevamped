using System.Collections.Generic;
using LaunchpadRevamped.Roles.Impostor;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Camouflager). While it is on, every player on every client looks the same (blank, grey, no name). Every
/// client applies and removes it itself when it gets the Camouflager's message, and keeps a copy of each player's look to restore.
/// It also ends when a meeting starts or the Camouflager dies.
/// </summary>
public static class CamouflageUtilities
{
    private sealed class SavedLook
    {
        public PlayerOutfitType Type;
        public NetworkedPlayerInfo.PlayerOutfit Outfit = null!;
    }

    private static readonly Dictionary<byte, SavedLook> Saved = new();

    public static bool Active { get; private set; }

    public static byte OwnerId { get; private set; } = byte.MaxValue;

    private static NetworkedPlayerInfo.PlayerOutfit Copy(NetworkedPlayerInfo.PlayerOutfit outfit)
    {
        return new NetworkedPlayerInfo.PlayerOutfit
        {
            PlayerName = outfit.PlayerName,
            ColorId = outfit.ColorId,
            HatId = outfit.HatId,
            SkinId = outfit.SkinId,
            VisorId = outfit.VisorId,
            PetId = outfit.PetId,
            NamePlateId = outfit.NamePlateId,
        };
    }

    public static void Apply(byte ownerId)
    {
        if (Active)
        {
            return;
        }

        Active = true;
        OwnerId = ownerId;

        foreach (var player in PlayerControl.AllPlayerControls.ToArray())
        {
            if (!player || !player.Data || player.Data.Disconnected)
            {
                continue;
            }

            var type = player.CurrentOutfitType;
            if (!player.Data.Outfits.TryGetValue(type, out var current))
            {
                continue;
            }

            Saved[player.PlayerId] = new SavedLook { Type = type, Outfit = Copy(current) };
            player.RawSetOutfit(new NetworkedPlayerInfo.PlayerOutfit
            {
                PlayerName = string.Empty,
                ColorId = 15,
                HatId = string.Empty,
                SkinId = string.Empty,
                VisorId = string.Empty,
                PetId = string.Empty,
                NamePlateId = string.Empty,
            }, type);
        }
    }

    public static void Clear()
    {
        if (!Active)
        {
            return;
        }

        foreach (var (id, look) in Saved)
        {
            var player = AbilityUtils.GetPlayer(id);
            if (player && player!.Data && !player.Data.Disconnected)
            {
                player.RawSetOutfit(look.Outfit, look.Type);
            }
        }

        Saved.Clear();
        Active = false;
        OwnerId = byte.MaxValue;
    }

    private static void Forget()
    {
        Saved.Clear();
        Active = false;
        OwnerId = byte.MaxValue;
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            Forget();
        }
    }

    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent @event)
    {
        Clear();
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        if (Active && @event.Target && @event.Target.PlayerId == OwnerId && !MeetingHud.Instance)
        {
            Clear();
        }
    }
}
