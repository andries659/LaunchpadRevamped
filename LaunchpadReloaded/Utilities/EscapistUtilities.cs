using LaunchpadRevamped.Buttons.Impostor;
using LaunchpadRevamped.Roles.Impostor;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Hud;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Escapist). The first use marks the Escapist's position and the second teleports them back to it.
/// The mark only matters to the Escapist, so it is kept on their own client. The teleport itself is a normal position update.
/// </summary>
public static class EscapistUtilities
{
    public static Vector2? Mark { get; set; }

    public static void Reset()
    {
        Mark = null;
        if (HudManager.InstanceExists && PlayerControl.LocalPlayer && PlayerControl.LocalPlayer.Data
            && PlayerControl.LocalPlayer.Data.Role is EscapistRole)
        {
            CustomButtonSingleton<EscapeButton>.Instance.RefreshName();
        }
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            Reset();
        }
    }
}
