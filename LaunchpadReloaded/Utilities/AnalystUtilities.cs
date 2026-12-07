using System.Collections.Generic;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking;
using LaunchpadRevamped.Options.Roles.Crewmate;
using LaunchpadRevamped.Roles.Crewmate;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.GameOptions;
using MiraAPI.Translation;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Analyst). Every client notes who killed whom (and their roles) for kills outside meetings. When the
/// Analyst reports a body, the report in the chat names the victim's role and, if the setting allows, the killer's role.
/// All of it is shown on the Analyst's own client only.
/// </summary>
public static class AnalystUtilities
{
    private sealed class KillRecord
    {
        public string KillerRole = string.Empty;
        public string VictimRole = string.Empty;
    }

    private static readonly Dictionary<byte, KillRecord> Records = new();

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            Records.Clear();
        }
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        if (MeetingHud.Instance || !@event.Source || !@event.Target || !@event.Source.Data || !@event.Target.Data)
        {
            return;
        }

        Records[@event.Target.PlayerId] = new KillRecord
        {
            KillerRole = AbilityUtils.RoleDisplayName(@event.Source.Data.Role),
            VictimRole = AbilityUtils.RoleDisplayName(@event.Target.Data.Role),
        };
    }

    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent @event)
    {
        var local = PlayerControl.LocalPlayer;
        var body = ModifierHelpers.ReportedBody();
        var reporter = ModifierHelpers.MeetingCaller();

        if (local && local.Data && !local.Data.IsDead && local.Data.Role is AnalystRole && reporter == local
            && body != null && body.PlayerId != local.PlayerId)
        {
            Records.TryGetValue(body.PlayerId, out var record);
            var victimRole = record?.VictimRole ?? (body.Role ? AbilityUtils.RoleDisplayName(body.Role) : "?");

            var text = MiraLocaleManager.GetParsed("launchpad.analyst.victim", new Dictionary<string, string>
            {
                ["{name}"] = body.PlayerName,
                ["{role}"] = victimRole,
            });
            if (OptionGroupSingleton<AnalystOptions>.Instance.CanKnowKiller)
            {
                text += "\n" + (record == null
                    ? MiraLocaleManager.Get("launchpad.analyst.killerUnknown", "The killer could not be determined.")
                    : MiraLocaleManager.GetParsed("launchpad.analyst.killer", new Dictionary<string, string>
                      {
                          ["{role}"] = record.KillerRole,
                      }));
            }

            RpcWelcomeMessage.ShowLocal($"<color=#{ColorUtility.ToHtmlStringRGB(LaunchpadPalette.AnalystColor)}>{text}</color>");
        }

        Records.Clear();
    }
}
