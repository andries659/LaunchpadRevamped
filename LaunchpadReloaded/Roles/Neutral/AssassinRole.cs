using System;
using AmongUs.GameOptions;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.GameOver;
using MiraAPI.GameEnd;
using MiraAPI.Roles;
using UnityEngine;

namespace LaunchpadRevamped.Roles.Neutral;

public class AssassinRole(IntPtr ptr) : RoleBehaviour(ptr), INeutralRole
{
    public Color RoleColor => LaunchpadPalette.AssassinColor;
    public RoleOptionsGroup RoleOptionsGroup => LaunchpadRoleGroups.NeutralKilling;
    public override bool IsDead => false;

    public CustomRoleConfiguration Configuration => new(this)
    {
        TasksCountForProgress = false,
        CanUseVent = true,
        GhostRole = (RoleTypes)RoleId.Get<NeutralGhostRole>(),
        Icon = LaunchpadAssets.ShootButton,
    };

    public override void AppendTaskHint(Il2CppSystem.Text.StringBuilder taskStringBuilder)
    {
        // remove default task hint
    }

    public override bool DidWin(GameOverReason reason)
    {
        return reason == CustomGameOver.GameOverReason<AssassinGameOver>();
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
