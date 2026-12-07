using LaunchpadRevamped.Options.Roles.Crewmate;
using MiraAPI.GameOptions;
using LaunchpadRevamped.Features;
using MiraAPI.Roles;
using System;
using UnityEngine;

namespace LaunchpadRevamped.Roles.Crewmate;

public class SheriffRole(IntPtr ptr) : CrewmateRole(ptr), ICustomRole
{
    public Color RoleColor => LaunchpadPalette.SheriffColor;
    public RoleOptionsGroup RoleOptionsGroup => LaunchpadRoleGroups.CrewmateKilling;
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;

    public CustomRoleConfiguration Configuration => new(this)
    {
        Icon = LaunchpadAssets.ShootButton,
    };

    // With "Chief Of Police And Sheriff See Each Other" on, a Chief Of Police sees which players are Sheriffs.
    public bool CanLocalPlayerSeeRole(PlayerControl player)
    {
        return PlayerControl.LocalPlayer.Data.Role is ChiefOfPoliceRole
               && OptionGroupSingleton<ChiefOfPoliceOptions>.Instance.CanSeePolice;
    }
}
