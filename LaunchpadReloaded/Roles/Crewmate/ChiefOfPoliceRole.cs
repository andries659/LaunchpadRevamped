using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Crewmate;
using MiraAPI.GameOptions;
using MiraAPI.Roles;
using System;
using UnityEngine;

namespace LaunchpadRevamped.Roles.Crewmate;

public class ChiefOfPoliceRole(IntPtr ptr) : CrewmateRole(ptr), ICustomRole
{
    public Color RoleColor => LaunchpadPalette.ChiefOfPoliceColor;
    public RoleOptionsGroup RoleOptionsGroup => LaunchpadRoleGroups.CrewmateSupport;
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;
    public CustomRoleConfiguration Configuration => new(this)
    {
        Icon = LaunchpadAssets.CallButton,
    };

    // With "Chief Of Police And Sheriff See Each Other" on, Sheriffs see which player is the Chief Of Police.
    public bool CanLocalPlayerSeeRole(PlayerControl player)
    {
        return PlayerControl.LocalPlayer.Data.Role is SheriffRole
               && OptionGroupSingleton<ChiefOfPoliceOptions>.Instance.CanSeePolice;
    }
}
