using LaunchpadRevamped.Buttons.Crewmate;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Crewmate;
using LaunchpadRevamped.Utilities;
using MiraAPI.Hud;
using MiraAPI.Networking;
using MiraAPI.Roles;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;
using AmongUs.GameOptions;

namespace LaunchpadRevamped.Networking.Roles;

public static class ChiefOfPoliceRpc
{
    /// <summary>
    /// Sent by a Chief Of Police who tries to recruit. Every client checks that the sender really is a Chief Of Police, and the
    /// host decides what happens and tells everyone with RpcChiefResult.
    /// </summary>
    [MethodRpc((uint)LaunchpadRpc.ChiefRecruit)]
    public static void RpcChiefRecruit(this PlayerControl chief, byte targetId)
    {
        if (chief.Data.Role is not ChiefOfPoliceRole)
        {
            chief.KickForCheating();
            return;
        }

        var target = AbilityUtils.GetPlayer(targetId);
        if (!AmongUsClient.Instance.AmHost || chief.Data.IsDead || ChiefOfPoliceUtilities.Used.Contains(chief.PlayerId)
            || !target || target == chief || target!.Data.IsDead || target.Data.Disconnected)
        {
            return;
        }

        var outcome = ChiefOfPoliceUtilities.Decide(target.Data.Role);
        switch (outcome)
        {
            case ChiefOfPoliceUtilities.Outcome.Recruited:
                ChiefOfPoliceUtilities.Used.Add(chief.PlayerId);
                target.RpcSetRole((RoleTypes)RoleId.Get<SheriffRole>(), true);
                break;
            case ChiefOfPoliceUtilities.Outcome.Misfire:
                ChiefOfPoliceUtilities.Used.Add(chief.PlayerId);
                chief.RpcCustomMurder(chief, resetKillTimer: false, createDeadBody: true, teleportMurderer: false, showKillAnim: false);
                break;
        }

        chief.RpcChiefResult(targetId, (byte)outcome);
    }

    /// <summary>Sent by the host. Tells the Chief Of Police and the recruited player what happened.</summary>
    [MethodRpc((uint)LaunchpadRpc.ChiefResult)]
    public static void RpcChiefResult(this PlayerControl chief, byte targetId, byte outcome)
    {
        var result = (ChiefOfPoliceUtilities.Outcome)outcome;
        var target = AbilityUtils.GetPlayer(targetId);

        if (chief.AmOwner)
        {
            var key = result switch
            {
                ChiefOfPoliceUtilities.Outcome.Recruited => "launchpad.chiefOfPolice.recruited",
                ChiefOfPoliceUtilities.Outcome.Misfire => "launchpad.chiefOfPolice.misfire",
                _ => "launchpad.chiefOfPolice.failed",
            };
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(MiraLocaleManager.Get(key), LaunchpadPalette.ChiefOfPoliceColor);

            // A failed try does not use up the recruit.
            if (result == ChiefOfPoliceUtilities.Outcome.Failed)
            {
                CustomButtonSingleton<RecruitButton>.Instance.AddUses(1);
            }
        }

        if (result == ChiefOfPoliceUtilities.Outcome.Recruited && target && target!.AmOwner)
        {
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.chiefOfPolice.beRecruited"), LaunchpadPalette.ChiefOfPoliceColor);
        }
    }
}
