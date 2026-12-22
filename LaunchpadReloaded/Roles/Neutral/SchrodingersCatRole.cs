using System;
using AmongUs.GameOptions;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Utilities;
using MiraAPI.Roles;
using UnityEngine;

namespace LaunchpadRevamped.Roles.Neutral;

/// <summary>
/// Ported from TOHO (Schrodinger's Cat). The first player who tries to kill the Cat fails and the Cat joins their team. The Cat wins
/// whenever that player wins. Which player it is is recorded by SchrodingersCatUtilities, the same on every client.
/// </summary>
public class SchrodingersCatRole(IntPtr ptr) : RoleBehaviour(ptr), INeutralRole
{
    public Color RoleColor => LaunchpadPalette.SchrodingersCatColor;
    public RoleOptionsGroup RoleOptionsGroup => LaunchpadRoleGroups.NeutralBenign;
    public override bool IsDead => false;

    public CustomRoleConfiguration Configuration => new(this)
    {
        TasksCountForProgress = false,
        CanUseVent = false,
        GhostRole = (RoleTypes)RoleId.Get<NeutralGhostRole>(),
        Icon = LaunchpadAssets.LuckyIcon,
    };

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        MiraAPI.Patches.Stubs.RoleBehaviourStubs.Deinitialize(this, targetPlayer);
        SchrodingersCatUtilities.Unbind(targetPlayer);
    }

    public override void AppendTaskHint(Il2CppSystem.Text.StringBuilder taskStringBuilder)
    {
        // remove default task hint
    }

    public override bool DidWin(GameOverReason reason)
    {
        var teammate = SchrodingersCatUtilities.GetTeammate(Player.PlayerId);
        return teammate && teammate!.Data && teammate.Data.Role is not SchrodingersCatRole && teammate.Data.Role.DidWin(reason);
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
