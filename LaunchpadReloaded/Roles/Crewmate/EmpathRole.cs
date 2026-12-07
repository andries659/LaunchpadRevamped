using LaunchpadRevamped.Features;
using LaunchpadRevamped.Utilities;
using MiraAPI.Roles;
using System;
using UnityEngine;

namespace LaunchpadRevamped.Roles.Crewmate;

public class EmpathRole(IntPtr ptr) : CrewmateRole(ptr), ICustomRole
{
    public Color RoleColor => LaunchpadPalette.EmpathColor;
    public RoleOptionsGroup RoleOptionsGroup => LaunchpadRoleGroups.CrewmateSupport;
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;
    public CustomRoleConfiguration Configuration => new(this)
    {
        Icon = LaunchpadAssets.GazeButton,
    };

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        if (targetPlayer.AmOwner)
        {
            EmpathUtilities.ClearSelection();
        }
    }
}
