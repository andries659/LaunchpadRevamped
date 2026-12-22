using System;
using AmongUs.GameOptions;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Neutral;
using MiraAPI.GameOptions;
using MiraAPI.Roles;
using UnityEngine;

namespace LaunchpadRevamped.Roles.Neutral;

/// <summary>
/// Ported from TOHO (Amnesiac). Has no win of their own. Reporting a body remembers that player's role and becomes it.
/// The remembering is in AmnesiacPatches and AmnesiacRpc.
/// </summary>
public class AmnesiacRole(IntPtr ptr) : RoleBehaviour(ptr), INeutralRole
{
    public Color RoleColor => LaunchpadPalette.AmnesiacColor;
    public RoleOptionsGroup RoleOptionsGroup => LaunchpadRoleGroups.NeutralBenign;
    public override bool IsDead => false;

    public CustomRoleConfiguration Configuration => new(this)
    {
        TasksCountForProgress = false,
        CanUseVent = OptionGroupSingleton<AmnesiacOptions>.Instance.CanUseVent,
        GhostRole = (RoleTypes)RoleId.Get<NeutralGhostRole>(),
        Icon = LaunchpadAssets.SoulButton,
    };

    public override void AppendTaskHint(Il2CppSystem.Text.StringBuilder taskStringBuilder)
    {
        // remove default task hint
    }

    // An Amnesiac who never remembers has no win of their own.
    public override bool DidWin(GameOverReason reason) => false;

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
