using System;
using System.Globalization;
using System.Reflection;
using HarmonyLib;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Patches.Generic;

/// <summary>
/// MiraAPI only patches <c>FloatGameSetting.GetValueString</c> to draw its custom suffixes. A ModdedNumberOption whose
/// min / max / increment / default are all whole numbers (e.g. every "... Chance" 0-100 step 10) is created as an
/// <c>IntGameSetting</c> instead, and the vanilla int version only knows None / Multiplier / Seconds. Anything else,
/// Percent included, falls into its default branch and is drawn as seconds ("s").
/// Vanilla never uses the Percent suffix, so only Mira options are affected by this.
/// </summary>
[HarmonyPatch]
public static class IntSettingSuffixPatch
{
    [HarmonyPrepare]
    public static bool Prepare()
    {
        return TargetMethod() != null;
    }

    [HarmonyTargetMethod]
    public static MethodBase? TargetMethod()
    {
        return AccessTools.Method(typeof(IntGameSetting), "GetValueString");
    }

    [HarmonyPrefix]
    public static bool Prefix(IntGameSetting __instance, ref string __result, object[] __args)
    {
        if ((MiraNumberSuffixes)__instance.SuffixType != MiraNumberSuffixes.Percent)
        {
            return true; // None / Multiplier / Seconds are already handled correctly by the game
        }

        var value = Convert.ToSingle(__args[0], CultureInfo.InvariantCulture);

        if (__instance.ZeroIsInfinity && Math.Abs(value) < 0.0001f)
        {
            __result = "<b>∞</b>";
            return false;
        }

        __result = value.ToString(__instance.FormatString, NumberFormatInfo.InvariantInfo) + "%";
        return false;
    }
}
