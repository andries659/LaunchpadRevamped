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
using Reactor.Utilities;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Celebrity). When the Celebrity is killed everyone is told: a flash and a notification right away, and
/// a news message in the chat at the next meeting (right away if it happened during a meeting). Impostors, Neutrals and
/// the Coven only hear about it if the matching setting is on. Every client sees every murder, so no networking is needed.
/// </summary>
public static class CelebrityUtilities
{
    private static readonly List<string> PendingNews = new();

    private static bool LocalShouldKnow()
    {
        var role = PlayerControl.LocalPlayer.Data.Role;
        var options = OptionGroupSingleton<CelebrityOptions>.Instance;

        if (RoleTeamChecks.IsCoven(role))
        {
            return options.CovenKnows;
        }

        if (RoleTeamChecks.IsNeutral(role))
        {
            return options.NeutralsKnow;
        }

        return !RoleTeamChecks.IsImpostorTeam(role) || options.ImpostorsKnow;
    }

    private static void ShowNews(string name)
    {
        RpcWelcomeMessage.ShowLocal(MiraLocaleManager.GetParsed("launchpad.celebrity.news", new Dictionary<string, string>
        {
            ["{name}"] = name,
        }));
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            PendingNews.Clear();
        }
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        var victim = @event.Target;
        var local = PlayerControl.LocalPlayer;
        if (!victim || !victim.Data || victim.Data.Role is not CelebrityRole || !local || local == victim
            || !local.Data || !LocalShouldKnow())
        {
            return;
        }

        var name = victim.Data.PlayerName;
        if (MeetingHud.Instance)
        {
            ShowNews(name);
            return;
        }

        PendingNews.Add(name);
        MiraAPI.Utilities.Helpers.CreateAndShowNotification(
            MiraLocaleManager.Get("launchpad.celebrity.died", "The Celebrity has been killed!"), LaunchpadPalette.CelebrityColor);
        Coroutines.Start(ModifierHelpers.CoFlash(new Color(LaunchpadPalette.CelebrityColor.r, LaunchpadPalette.CelebrityColor.g, LaunchpadPalette.CelebrityColor.b, 0.5f), 0.6f));
    }

    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent @event)
    {
        foreach (var name in PendingNews)
        {
            ShowNews(name);
        }

        PendingNews.Clear();
    }
}
