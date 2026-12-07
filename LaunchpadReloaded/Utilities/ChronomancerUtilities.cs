using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Impostor;
using LaunchpadRevamped.Roles.Impostor;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.GameOptions;
using MiraAPI.Translation;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Chronomancer). The Chronomancer slowly charges. Once fully charged, their next kill starts a massacre:
/// kills come with a tiny cooldown and their vision shrinks while the charge drains. Meetings reset the charge. It only affects the
/// Chronomancer's own kill cooldown and view, so it all runs on their own client.
/// </summary>
public static class ChronomancerUtilities
{
    private const float MassacreKillCooldown = 0.1f;

    private static float _chargeAccumulator;
    private static float _drainAccumulator;

    public static int Charge { get; private set; }

    public static bool Massacre { get; private set; }

    public static int FullCharge => Mathf.Max(1, (int)OptionGroupSingleton<ChronomancerOptions>.Instance.ChargeTime);

    public static int Percent => Mathf.Clamp(Mathf.RoundToInt(Charge * 100f / FullCharge), 0, 100);

    public static void Reset()
    {
        Charge = 0;
        Massacre = false;
        _chargeAccumulator = 0f;
        _drainAccumulator = 0f;
    }

    /// <summary>Called every fixed update by the Chronomancer's button, which is only active for a living Chronomancer.</summary>
    public static void Tick(float deltaTime)
    {
        if (!ShipStatus.Instance || MeetingHud.Instance)
        {
            return;
        }

        if (!Massacre)
        {
            if (Charge >= FullCharge)
            {
                return;
            }

            _chargeAccumulator += deltaTime;
            while (_chargeAccumulator >= 1f && Charge < FullCharge)
            {
                _chargeAccumulator -= 1f;
                Charge++;
            }

            return;
        }

        var step = OptionGroupSingleton<ChronomancerOptions>.Instance.DecreaseTime;
        _drainAccumulator += deltaTime;
        while (_drainAccumulator >= step && Charge > 0)
        {
            _drainAccumulator -= step;
            Charge--;
        }

        if (Charge < 1)
        {
            Massacre = false;
            _chargeAccumulator = 0f;
            _drainAccumulator = 0f;
        }
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        // Intro or after a meeting: start charging from nothing again.
        Reset();
    }

    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent @event)
    {
        Reset();
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        var killer = @event.Source;
        if (!killer || !killer.AmOwner || killer == @event.Target || killer.Data.Role is not ChronomancerRole)
        {
            return;
        }

        if (!Massacre && Charge >= FullCharge)
        {
            Massacre = true;
            _drainAccumulator = 0f;
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.chronomancer.massacre", "Massacre!"), LaunchpadPalette.ChronomancerColor);
        }

        if (Massacre)
        {
            KillCooldownOverride.Set(killer, MassacreKillCooldown);
        }
    }
}
