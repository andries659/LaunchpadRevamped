using HarmonyLib;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Utilities;
using Reactor.Utilities;

namespace LaunchpadRevamped.Patches.Roles.Bastion;

/// <summary>The host sets off a bomb when anyone but the player who planted it enters the vent.</summary>
[HarmonyPatch(typeof(Vent), nameof(Vent.EnterVent))]
public static class BastionVentPatch
{
    public static void Postfix(Vent __instance, [HarmonyArgument(0)] PlayerControl pc)
    {
        if (!AmongUsClient.Instance.AmHost || !pc || !pc.Data || pc.Data.IsDead
            || !BastionUtilities.BombedVents.TryGetValue(__instance.Id, out var ownerId) || ownerId == pc.PlayerId)
        {
            return;
        }

        // The detonation message removes the bomb on every client. If the planter is gone it is removed here instead.
        var bastion = AbilityUtils.GetPlayer(ownerId);
        if (bastion)
        {
            bastion!.RpcDetonate(pc.PlayerId, __instance.Id);
        }

        BastionUtilities.BombedVents.Remove(__instance.Id);

        Coroutines.Start(BastionUtilities.CoDetonate(pc));
    }
}
