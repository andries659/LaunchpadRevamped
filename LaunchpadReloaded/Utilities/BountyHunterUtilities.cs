using System.Collections.Generic;
using System.Linq;
using LaunchpadRevamped.Options.Roles.Impostor;
using LaunchpadRevamped.Roles.Impostor;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.GameOptions;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Bounty Hunter). The Bounty Hunter has a target who changes every so often. Killing the target gives a short
/// kill cooldown and a new target, killing anyone else gives a long one. The target is only the Bounty Hunter's own business,
/// so it is picked and kept on their own client (it only changes their own kill cooldown).
/// </summary>
public static class BountyHunterUtilities
{
    public const byte None = byte.MaxValue;

    public static byte Target { get; private set; } = None;

    private static float _timer;

    public static PlayerControl? TargetPlayer
    {
        get
        {
            var player = Target == None ? null : AbilityUtils.GetPlayer(Target);
            return player && player!.Data && !player.Data.IsDead && !player.Data.Disconnected ? player : null;
        }
    }

    public static void Reset()
    {
        Target = None;
        _timer = 0f;
    }

    private static void PickTarget()
    {
        var local = PlayerControl.LocalPlayer;
        _timer = 0f;

        var candidates = PlayerControl.AllPlayerControls.ToArray()
            .Where(player => player && player != local && player.Data && !player.Data.IsDead && !player.Data.Disconnected
                             && !RoleTeamChecks.IsImpostorTeam(player.Data.Role))
            .ToList();

        // Like TOHO, a new target is never the same as the old one if there is anyone else.
        if (candidates.Count >= 2)
        {
            candidates.RemoveAll(player => player.PlayerId == Target);
        }

        Target = candidates.Count == 0 ? None : candidates[Random.Range(0, candidates.Count)].PlayerId;
    }

    /// <summary>Called every fixed update by the Bounty Hunter's button, which is only active for a living Bounty Hunter.</summary>
    public static void Tick(float deltaTime)
    {
        if (!ShipStatus.Instance || MeetingHud.Instance)
        {
            return;
        }

        _timer += deltaTime;
        if (Target == None || TargetPlayer == null || _timer >= OptionGroupSingleton<BountyHunterOptions>.Instance.TargetChangeTime)
        {
            PickTarget();
        }
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        Reset();
    }

    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent @event)
    {
        _timer = 0f;
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        var killer = @event.Source;
        var victim = @event.Target;
        if (!killer || !victim || !killer.AmOwner || killer == victim || killer.Data.Role is not BountyHunterRole)
        {
            return;
        }

        var options = OptionGroupSingleton<BountyHunterOptions>.Instance;
        if (victim.PlayerId == Target)
        {
            KillCooldownOverride.Set(killer, options.SuccessKillCooldown);
            PickTarget();
        }
        else
        {
            KillCooldownOverride.Set(killer, options.FailureKillCooldown);
        }
    }
}
