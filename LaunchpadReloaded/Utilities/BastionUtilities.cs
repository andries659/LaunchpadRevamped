using System.Collections;
using System.Collections.Generic;
using LaunchpadRevamped.Buttons.Crewmate;
using LaunchpadRevamped.Options.Roles.Crewmate;
using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Player;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Networking;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Bastion). Bombs are planted in vents and every client keeps the same list (vent id and who planted it).
/// Whoever other than the planter enters a bombed vent dies half a second later, decided by the host.
/// </summary>
public static class BastionUtilities
{
    private const float DetonationDelay = 0.5f;

    public static readonly Dictionary<int, byte> BombedVents = new();

    private static float _taskProgress;

    public static IEnumerator CoDetonate(PlayerControl victim)
    {
        for (var elapsed = 0f; elapsed < DetonationDelay; elapsed += Time.deltaTime)
        {
            yield return null;
        }

        if (victim && victim.Data && !victim.Data.IsDead && !victim.Data.Disconnected)
        {
            victim.RpcCustomMurder(victim, resetKillTimer: false, createDeadBody: true, teleportMurderer: false, showKillAnim: false);
        }
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            BombedVents.Clear();
            _taskProgress = 0f;
        }
    }

    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent @event)
    {
        if (OptionGroupSingleton<BastionOptions>.Instance.BombsClearAfterMeeting)
        {
            BombedVents.Clear();
        }
    }

    [RegisterEvent]
    public static void OnTaskCompleted(CompleteTaskEvent @event)
    {
        var player = @event.Player;
        if (!player || !player.AmOwner || !player.Data || player.Data.IsDead || player.Data.Role is not BastionRole)
        {
            return;
        }

        _taskProgress += OptionGroupSingleton<BastionOptions>.Instance.UseGainPerTask;
        var whole = Mathf.FloorToInt(_taskProgress);
        if (whole < 1)
        {
            return;
        }

        _taskProgress -= whole;
        CustomButtonSingleton<BombVentButton>.Instance.AddUses(whole);
    }
}
