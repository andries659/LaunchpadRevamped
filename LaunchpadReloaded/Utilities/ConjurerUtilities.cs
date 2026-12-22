using System.Collections.Generic;
using LaunchpadRevamped.Buttons.Coven;
using LaunchpadRevamped.Roles.Coven;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Hud;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Conjurer). The first use marks the Conjurer's position (more marks can follow before the blast), the next use
/// sets off a blast at every mark. The marks are only the Conjurer's business, so they live on their own client. The blast is a set
/// of normal kills made by the Conjurer, so every kill protection still applies.
/// </summary>
public static class ConjurerUtilities
{
    public static readonly List<Vector2> Marks = new();

    public static void Reset()
    {
        Marks.Clear();
        if (HudManager.InstanceExists && PlayerControl.LocalPlayer && PlayerControl.LocalPlayer.Data
            && PlayerControl.LocalPlayer.Data.Role is ConjurerRole)
        {
            CustomButtonSingleton<ConjureButton>.Instance.RefreshName();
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
