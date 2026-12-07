using System.Collections.Generic;
using System.Linq;
using MiraAPI.Translation;
using AmongUs.GameOptions;
using LaunchpadRevamped.Components;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.GameOver;
using LaunchpadRevamped.Options.Roles.Neutral;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Player;
using MiraAPI.GameEnd;
using MiraAPI.GameOptions;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Utilities;
using Reactor.Utilities.Extensions;
using UnityEngine;

namespace LaunchpadRevamped.Roles.Neutral;

public class ExecutionerRole(System.IntPtr ptr) : RoleBehaviour(ptr), INeutralRole
{
    public string RoleDescription => MiraLocaleManager.GetParsed(
        "LaunchpadRevamped.Roles.Neutral.ExecutionerRole.IntroBlurb",
        new Dictionary<string, string> { ["{target}"] = target ? target!.Data.PlayerName : MiraLocaleManager.Get("launchpad.role.executioner.noTarget") });
    public string RoleLongDescription => RoleDescription;
    public Color RoleColor => LaunchpadPalette.ExecutionerColor;
    public RoleOptionsGroup RoleOptionsGroup => LaunchpadRoleGroups.NeutralEvil;
    public override bool IsDead => false;

    public CustomRoleConfiguration Configuration => new(this)
    {
        TasksCountForProgress = false,
        CanUseVent = false,
        GhostRole = (RoleTypes)RoleId.Get<NeutralGhostRole>(),
    };

    private static readonly PlayerTag TargetTag = new()
    {
        Name = "ExeTarget",
        Text = "Target",
        Color = LaunchpadPalette.ExecutionerColor.LightenColor(),
        IsLocallyVisible = _ => true,
    };

    private PlayerControl? target;
    private bool targetExiled;
    
    [RegisterEvent]
    public static void PlayerDeathEvent(PlayerDeathEvent @event)
    {
        var exes = CustomRoleUtils.GetActiveRolesOfType<ExecutionerRole>()
            .Where(x => x.target && x.target == @event.Player).ToArray();

        foreach (var exe in exes)
        {
            switch (@event.DeathReason)
            {
                case DeathReason.Exile:
                    exe.targetExiled = true;
                    break;
                default:
                    exe.OnTargetDeath();
                    break;
            }
        }
    }

    [RegisterEvent]
    public static void RoundStartEvent(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro) return;

        // If their target was exiled, win game
        var winners = CustomRoleUtils.GetActiveRolesOfType<ExecutionerRole>()
            .Where(x => x.target && x.targetExiled).ToArray();

        if (winners.Length <= 0) return;
        CustomGameOver.Trigger<ExecutionerGameOver>(winners.Select(x => x.Player.Data));
    }

    private static PlayerControl GetValidTarget(PlayerControl source)
    {
        return Helpers.GetAlivePlayers().Where(x => x != source).ToArray().Random()!;
    }

    public void OnTargetDeath()
    {
        var roleType = OptionGroupSingleton<ExecutionerOptions>.Instance.TargetDeathNewRole switch
        {
            ExecutionerOptions.ExecutionerBecomes.Crewmate => RoleTypes.Crewmate,
            ExecutionerOptions.ExecutionerBecomes.Jester => (RoleTypes)RoleId.Get<JesterRole>(),
            _ => RoleTypes.Crewmate
        };

        RoleManager.Instance.SetRole(Player, roleType);
    }

    public void SetTarget(PlayerControl? newTarget)
    {
        if (Player.AmOwner)
        {
            if (target)
            {
                var tagManager = Utilities.Extensions.GetTagManager(target!);
                if (!tagManager) return;
                tagManager!.RemoveTag(TargetTag);
            }

            if (newTarget)
            {
                var tagManager = Utilities.Extensions.GetTagManager(newTarget!);
                if (!tagManager) return;
            
                var existingTag = tagManager!.GetTagByName(TargetTag.Name);
                if (existingTag.HasValue)
                {
                    tagManager.RemoveTag(existingTag.Value);
                }

                tagManager.AddTag(TargetTag);
            }
        }
        
        target = newTarget;
    }

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);

        if (!OptionGroupSingleton<ExecutionerOptions>.Instance.CanCallMeeting)
        {
            player.RemainingEmergencies = 0;
        }
        
        SetTarget(GetValidTarget(player));
    }

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        RoleBehaviourStubs.Deinitialize(this, targetPlayer);
        SetTarget(null);
    }

    public override void OnDeath(DeathReason reason)
    {
        RoleBehaviourStubs.OnDeath(this, reason);
        SetTarget(null);
    }

    public override void AppendTaskHint(Il2CppSystem.Text.StringBuilder taskStringBuilder)
    {
        // remove default task hint
    }

    public override bool DidWin(GameOverReason reason)
    {
        return reason == CustomGameOver.GameOverReason<ExecutionerGameOver>();
    }

    public override bool CanUse(IUsable usable)
    {
        if (!GameManager.Instance.LogicUsables.CanUse(usable, Player))
        {
            return false;
        }

        var console = usable.TryCast<Console>();
        return !(console != null) || console.AllowImpostor;
    }
}
