using System.Collections;
using HarmonyLib;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Utilities;
using MiraAPI.Translation;
using Reactor.Utilities;
using UnityEngine;

namespace LaunchpadRevamped.Patches.Roles.Glitch;

/// <summary>A hacked player cannot report a body. This runs on their own client, before the report is sent.</summary>
[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.CmdReportDeadBody))]
public static class GlitchReportPatch
{
    public static bool Prefix(PlayerControl __instance, [HarmonyArgument(0)] NetworkedPlayerInfo target)
    {
        if (!__instance.AmOwner || target == null || !GlitchUtilities.IsHacked(__instance.PlayerId))
        {
            return true;
        }

        MiraAPI.Utilities.Helpers.CreateAndShowNotification(
            MiraLocaleManager.Get("launchpad.glitch.noReport", "You are hacked and cannot report."), LaunchpadPalette.GlitchColor);
        return false;
    }
}

/// <summary>The host throws a hacked player out of a vent half a second after they enter it.</summary>
[HarmonyPatch(typeof(Vent), nameof(Vent.EnterVent))]
public static class GlitchVentPatch
{
    private static IEnumerator CoBoot(PlayerControl player, int ventId)
    {
        for (var elapsed = 0f; elapsed < 0.5f; elapsed += Time.deltaTime)
        {
            yield return null;
        }

        if (player && player.inVent)
        {
            player.MyPhysics.RpcBootFromVent(ventId);
        }
    }

    public static void Postfix(Vent __instance, [HarmonyArgument(0)] PlayerControl pc)
    {
        if (AmongUsClient.Instance.AmHost && pc && GlitchUtilities.IsHacked(pc.PlayerId))
        {
            Coroutines.Start(CoBoot(pc, __instance.Id));
        }
    }
}
