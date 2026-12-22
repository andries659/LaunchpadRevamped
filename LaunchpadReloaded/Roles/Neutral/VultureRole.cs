using System;
using System.Text;
using AmongUs.GameOptions;
using Il2CppInterop.Runtime.Attributes;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.GameOver;
using LaunchpadRevamped.Options.Roles.Neutral;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameEnd;
using MiraAPI.GameOptions;
using MiraAPI.Roles;
using UnityEngine;

namespace LaunchpadRevamped.Roles.Neutral;

public class VultureRole(IntPtr ptr) : RoleBehaviour(ptr), INeutralRole
{
    public Color RoleColor => LaunchpadPalette.VultureColor;
    public RoleOptionsGroup RoleOptionsGroup => LaunchpadRoleGroups.NeutralEvil;
    public override bool IsDead => false;

    public CustomRoleConfiguration Configuration => new(this)
    {
        TasksCountForProgress = false,
        CanUseVent = OptionGroupSingleton<VultureOptions>.Instance.CanUseVent,
        GhostRole = (RoleTypes)RoleId.Get<NeutralGhostRole>(),
        Icon = LaunchpadAssets.SoulButton,
    };

    [HideFromIl2Cpp]
    public StringBuilder SetTabText()
    {
        var sb = CustomRoleUtils.CreateForRole(this);
        sb.Append($"\n<b>{VultureUtilities.GetEaten(Player.PlayerId)}/{OptionGroupSingleton<VultureOptions>.Instance.BodiesToWin} bodies eaten.");
        return sb;
    }

    public override void AppendTaskHint(Il2CppSystem.Text.StringBuilder taskStringBuilder)
    {
        // remove default task hint
    }

    public override bool DidWin(GameOverReason reason)
    {
        return reason == CustomGameOver.GameOverReason<VultureGameOver>();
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
