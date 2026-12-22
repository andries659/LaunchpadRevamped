using System;
using AmongUs.GameOptions;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Utilities;
using MiraAPI.Roles;
using UnityEngine;

namespace LaunchpadRevamped.Roles.Neutral;

/// <summary>
/// Ported from TOHO (Dodo Bird). Wins together with whoever killed them, if that player wins.
/// Who killed the Dodo Bird is kept by DodoBirdUtilities, which every client fills from the same murder event.
/// </summary>
public class DodoBirdRole(IntPtr ptr) : RoleBehaviour(ptr), INeutralRole
{
    public Color RoleColor => LaunchpadPalette.DodoBirdColor;
    public RoleOptionsGroup RoleOptionsGroup => LaunchpadRoleGroups.NeutralBenign;
    public override bool IsDead => false;

    public CustomRoleConfiguration Configuration => new(this)
    {
        TasksCountForProgress = false,
        CanUseVent = false,
        GhostRole = (RoleTypes)RoleId.Get<NeutralGhostRole>(),
        Icon = LaunchpadAssets.SurvivorIcon,
    };

    public override void AppendTaskHint(Il2CppSystem.Text.StringBuilder taskStringBuilder)
    {
        // remove default task hint
    }

    public override bool DidWin(GameOverReason reason)
    {
        var killer = DodoBirdUtilities.GetKiller(Player.PlayerId);
        return killer && killer!.Data && killer.Data.Role is not DodoBirdRole && killer.Data.Role.DidWin(reason);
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
