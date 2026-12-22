using System;
using AmongUs.GameOptions;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Utilities;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using UnityEngine;

namespace LaunchpadRevamped.Roles.Neutral;

/// <summary>
/// Ported from TOHO (Lawyer). The Lawyer has a client and wins together with them, if the client wins. When the client dies the Lawyer
/// becomes another role (a setting). The host picks the client and every client is told, see LawyerUtilities and LawyerRpc.
/// </summary>
public class LawyerRole(IntPtr ptr) : RoleBehaviour(ptr), INeutralRole
{
    public Color RoleColor => LaunchpadPalette.LawyerColor;
    public RoleOptionsGroup RoleOptionsGroup => LaunchpadRoleGroups.NeutralBenign;
    public override bool IsDead => false;

    public CustomRoleConfiguration Configuration => new(this)
    {
        TasksCountForProgress = false,
        CanUseVent = false,
        GhostRole = (RoleTypes)RoleId.Get<NeutralGhostRole>(),
        Icon = LaunchpadAssets.CallButton,
    };

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);
        LawyerUtilities.OnLawyerAdded(player);
    }

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        RoleBehaviourStubs.Deinitialize(this, targetPlayer);
        LawyerUtilities.OnLawyerRemoved(targetPlayer);
    }

    public override void AppendTaskHint(Il2CppSystem.Text.StringBuilder taskStringBuilder)
    {
        // remove default task hint
    }

    // Wins with the client: whatever wins for the client's role also wins for the Lawyer.
    public override bool DidWin(GameOverReason reason)
    {
        var client = LawyerUtilities.GetClient(Player.PlayerId);
        return client && client!.Data && client.Data.Role is not LawyerRole && client.Data.Role.DidWin(reason);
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
