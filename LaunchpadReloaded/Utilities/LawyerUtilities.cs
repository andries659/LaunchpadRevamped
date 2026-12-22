using AmongUs.GameOptions;
using System.Collections.Generic;
using System.Linq;
using LaunchpadRevamped.Components;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Neutral;
using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Player;
using MiraAPI.GameOptions;
using MiraAPI.Roles;
using MiraAPI.Translation;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

public static class LawyerUtilities
{
    // Lawyer id -> client id. Set only by the host's message, so every client has the same list.
    private static readonly Dictionary<byte, byte> Clients = new();

    // Lawyers whose client was voted out. They change role once the meeting is over, so a win for the client is not lost.
    private static readonly HashSet<byte> ClientExiled = new();

    public static PlayerControl? GetClient(byte lawyerId)
    {
        return Clients.TryGetValue(lawyerId, out var id) ? AbilityUtils.GetPlayer(id) : null;
    }

    private static string TagName(string kind, byte lawyerId) => $"Lawyer{kind}{lawyerId}";

    private static void RemoveTag(PlayerControl? player, string name)
    {
        var tags = player ? player!.GetTagManager() : null;
        var tag = tags ? tags!.GetTagByName(name) : null;
        if (tag.HasValue)
        {
            tags!.RemoveTag(tag.Value);
        }
    }

    private static void AddTag(PlayerControl? player, string name, string text, System.Func<PlayerControl, bool> visible)
    {
        var tags = player ? player!.GetTagManager() : null;
        if (!tags || tags!.GetTagByName(name).HasValue)
        {
            return;
        }

        tags.AddTag(new PlayerTag(name, text, LaunchpadPalette.LawyerColor) { IsLocallyVisible = visible });
    }

    private static void RefreshTags(byte lawyerId)
    {
        var options = OptionGroupSingleton<LawyerOptions>.Instance;
        var lawyer = AbilityUtils.GetPlayer(lawyerId);
        var client = GetClient(lawyerId);

        RemoveTag(client, TagName("Client", lawyerId));
        RemoveTag(client, TagName("Role", lawyerId));
        RemoveTag(lawyer, TagName("Lawyer", lawyerId));

        if (!lawyer || !client)
        {
            return;
        }

        // The client is marked for the Lawyer and for the dead.
        AddTag(client, TagName("Client", lawyerId), MiraLocaleManager.Get("launchpad.lawyer.client", "Client"), _ =>
        {
            var local = PlayerControl.LocalPlayer;
            return local && local.Data && (local.Data.IsDead || local.PlayerId == lawyerId);
        });

        if (options.KnowTargetRole && client!.Data.Role)
        {
            AddTag(client, TagName("Role", lawyerId), AbilityUtils.RoleDisplayName(client.Data.Role), _ =>
            {
                var local = PlayerControl.LocalPlayer;
                return local && local.PlayerId == lawyerId;
            });
        }

        if (options.TargetKnowsLawyer)
        {
            AddTag(lawyer, TagName("Lawyer", lawyerId), MiraLocaleManager.Get("launchpad.lawyer.lawyer", "Lawyer"), _ =>
            {
                var local = PlayerControl.LocalPlayer;
                return local && local.Data && !local.Data.IsDead && Clients.TryGetValue(lawyerId, out var id) && id == local.PlayerId;
            });
        }
    }

    public static void SetClient(byte lawyerId, byte clientId)
    {
        Clients[lawyerId] = clientId;
        RefreshTags(lawyerId);
    }

    private static bool IsAllowedClient(PlayerControl candidate)
    {
        var options = OptionGroupSingleton<LawyerOptions>.Instance;
        var role = candidate.Data.Role;
        var group = (role as ICustomRole)?.RoleOptionsGroup;

        if (RoleTeamChecks.IsCoven(role))
        {
            return options.CanTargetCoven;
        }

        if (RoleTeamChecks.IsNeutral(role))
        {
            return (group == LaunchpadRoleGroups.NeutralKilling && options.CanTargetNeutralKiller)
                   || (role is JesterRole && options.CanTargetJester);
        }

        return RoleTeamChecks.IsImpostorTeam(role) ? options.CanTargetImpostor : options.CanTargetCrewmate;
    }

    /// <summary>The role a Lawyer turns into when they have no client, or when the client dies (null if the setting says to stay).</summary>
    private static RoleTypes? ChangedRole(bool force)
    {
        var options = OptionGroupSingleton<LawyerOptions>.Instance;
        if (!options.ChangeRoleAfterTargetDeath && !force)
        {
            return null;
        }

        return options.BecomesAfterTargetDeath switch
        {
            LawyerOptions.LawyerBecomes.Amnesiac => (RoleTypes)RoleId.Get<AmnesiacRole>(),
            LawyerOptions.LawyerBecomes.Jester => (RoleTypes)RoleId.Get<JesterRole>(),
            LawyerOptions.LawyerBecomes.Survivor => (RoleTypes)RoleId.Get<SurvivorRole>(),
            _ => RoleTypes.Crewmate,
        };
    }

    /// <summary>Host only. Picks a random client for the Lawyer, or turns them into another role if nobody fits.</summary>
    public static void AssignClient(PlayerControl lawyer)
    {
        if (!AmongUsClient.Instance.AmHost || !lawyer || !lawyer.Data || lawyer.Data.IsDead || Clients.ContainsKey(lawyer.PlayerId))
        {
            return;
        }

        var candidates = PlayerControl.AllPlayerControls.ToArray()
            .Where(player => player && player != lawyer && player.Data && !player.Data.IsDead && !player.Data.Disconnected
                             && !Clients.ContainsValue(player.PlayerId) && IsAllowedClient(player))
            .ToList();

        if (candidates.Count == 0)
        {
            lawyer.RpcSetRole(ChangedRole(true) ?? RoleTypes.Crewmate, true);
            return;
        }

        lawyer.RpcSetLawyerClient(candidates[Random.Range(0, candidates.Count)].PlayerId);
    }

    public static void OnLawyerAdded(PlayerControl player)
    {
        // A role that arrives in the middle of a game (for example an Amnesiac who remembers a Lawyer) gets a client at once.
        // At the start of a game the clients are given when the intro ends.
        if (ShipStatus.Instance && !IntroCutscene.Instance)
        {
            AssignClient(player);
        }
    }

    public static void OnLawyerRemoved(PlayerControl player)
    {
        RemoveTag(GetClient(player.PlayerId), TagName("Client", player.PlayerId));
        RemoveTag(GetClient(player.PlayerId), TagName("Role", player.PlayerId));
        RemoveTag(player, TagName("Lawyer", player.PlayerId));
        Clients.Remove(player.PlayerId);
        ClientExiled.Remove(player.PlayerId);
    }

    private static void ChangeRole(byte lawyerId)
    {
        var lawyer = AbilityUtils.GetPlayer(lawyerId);
        var role = ChangedRole(false);
        if (lawyer && lawyer!.Data && role.HasValue && lawyer.Data.Role is LawyerRole)
        {
            RoleManager.Instance.SetRole(lawyer, role.Value);
        }
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            Clients.Clear();
            ClientExiled.Clear();
            if (AmongUsClient.Instance.AmHost)
            {
                foreach (var role in CustomRoleUtils.GetActiveRolesOfType<LawyerRole>().ToArray())
                {
                    AssignClient(role.Player);
                }
            }

            return;
        }

        // A meeting just ended: Lawyers whose client was voted out change role now (the game did not end).
        foreach (var lawyerId in ClientExiled.ToArray())
        {
            ChangeRole(lawyerId);
        }

        ClientExiled.Clear();

        foreach (var lawyerId in Clients.Keys.ToArray())
        {
            RefreshTags(lawyerId);
        }
    }

    [RegisterEvent]
    public static void OnPlayerDeath(PlayerDeathEvent @event)
    {
        foreach (var (lawyerId, clientId) in Clients.ToArray())
        {
            if (clientId != @event.Player.PlayerId)
            {
                continue;
            }

            if (@event.DeathReason == DeathReason.Exile)
            {
                ClientExiled.Add(lawyerId);
            }
            else
            {
                ChangeRole(lawyerId);
            }
        }
    }
}
