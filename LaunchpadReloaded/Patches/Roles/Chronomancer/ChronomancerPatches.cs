using HarmonyLib;
using LaunchpadRevamped.Options.Roles.Impostor;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;

namespace LaunchpadRevamped.Patches.Roles.Chronomancer;

/// <summary>During a massacre the Chronomancer sees less, as in TOHO.</summary>
[HarmonyPatch(typeof(AirshipStatus), nameof(AirshipStatus.CalculateLightRadius))]
[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.CalculateLightRadius))]
public static class ChronomancerVisionPatch
{
    public static void Postfix(ShipStatus __instance, NetworkedPlayerInfo player, ref float __result)
    {
        if (!ChronomancerUtilities.Massacre || player.IsDead || !player.Object || !player.Object.AmOwner)
        {
            return;
        }

        __result = __instance.MaxLightRadius * OptionGroupSingleton<ChronomancerOptions>.Instance.VisionMultiplier;
    }
}
