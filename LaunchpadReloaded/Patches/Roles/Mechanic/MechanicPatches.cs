using System.Collections.Generic;
using HarmonyLib;
using LaunchpadRevamped.Options.Roles.Crewmate;
using LaunchpadRevamped.Roles.Crewmate;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;

namespace LaunchpadRevamped.Patches.Roles.Mechanic;

/// <summary>
/// Ported from TOHO (Mechanic). When a Mechanic opens a sabotage panel the host fixes it at once, and flipping a switch fixes the
/// lights. The numbers are the same system messages TOHO sends. Doors cost nothing, the other fixes use up the Mechanic's uses.
/// </summary>
[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.UpdateSystem), typeof(SystemTypes), typeof(PlayerControl), typeof(byte))]
public static class MechanicUpdateSystemPatch
{
    private static bool _doorsProgressing;

    private static bool IsActiveMechanic(PlayerControl? player)
    {
        return AmongUsClient.Instance.AmHost && player && player!.Data && !player.Data.IsDead && player.Data.Role is MechanicRole;
    }

    private static void OpenDoors(ShipStatus ship, int amount, int min, int max)
    {
        if (amount < min || amount > max)
        {
            return;
        }

        for (var id = min; id <= max; id++)
        {
            ship.RpcUpdateSystem(SystemTypes.Doors, (byte)id);
        }
    }

    private static void FixDoors(ShipStatus ship, int amount)
    {
        var ranges = new List<(int Min, int Max)>();
        if (ship.TryCast<PolusShipStatus>())
        {
            ranges.AddRange(new[] { (71, 72), (67, 68), (64, 66), (73, 74) });
        }
        else if (ship.TryCast<AirshipStatus>())
        {
            ranges.AddRange(new[] { (64, 67), (71, 73), (74, 75), (76, 78), (68, 70), (83, 84) });
        }
        else if (ship.TryCast<FungleShipStatus>())
        {
            ranges.Add((64, 71));
        }

        foreach (var (min, max) in ranges)
        {
            OpenDoors(ship, amount, min, max);
        }
    }

    public static void Prefix(ShipStatus __instance, [HarmonyArgument(0)] SystemTypes systemType, [HarmonyArgument(1)] PlayerControl player, [HarmonyArgument(2)] byte amount)
    {
        if (!IsActiveMechanic(player))
        {
            return;
        }

        var options = OptionGroupSingleton<MechanicOptions>.Instance;
        var reactorCost = options.ReactorOrOxygenCost;
        var lightsCommsCost = options.LightsOrCommsCost;

        switch (systemType)
        {
            case SystemTypes.Reactor:
            case SystemTypes.Laboratory:
                if (options.FixesReactors && amount is 64 or 65 && MechanicUtilities.TrySpend(player, reactorCost))
                {
                    if (systemType == SystemTypes.Reactor)
                    {
                        __instance.RpcUpdateSystem(SystemTypes.Reactor, 16);
                        __instance.RpcUpdateSystem(SystemTypes.Reactor, 17);
                    }
                    else
                    {
                        __instance.RpcUpdateSystem(SystemTypes.Laboratory, 67);
                        __instance.RpcUpdateSystem(SystemTypes.Laboratory, 66);
                    }
                }

                break;
            case SystemTypes.LifeSupp:
                if (options.FixesOxygen && amount is 64 or 65 && MechanicUtilities.TrySpend(player, reactorCost))
                {
                    __instance.RpcUpdateSystem(SystemTypes.LifeSupp, 67);
                    __instance.RpcUpdateSystem(SystemTypes.LifeSupp, 66);
                }

                break;
            case SystemTypes.Comms:
                if (options.FixesComms && amount is 64 or 65 && MechanicUtilities.TrySpend(player, lightsCommsCost))
                {
                    __instance.RpcUpdateSystem(SystemTypes.Comms, 16);
                    __instance.RpcUpdateSystem(SystemTypes.Comms, 17);
                }

                break;
            case SystemTypes.Doors:
                if (options.FixesDoors && !_doorsProgressing)
                {
                    _doorsProgressing = true;
                    try
                    {
                        FixDoors(__instance, amount);
                    }
                    finally
                    {
                        _doorsProgressing = false;
                    }
                }

                break;
        }
    }

    // Flipping a switch while the lights are out fixes them for the Mechanic.
    public static void Postfix(ShipStatus __instance, [HarmonyArgument(0)] SystemTypes systemType, [HarmonyArgument(1)] PlayerControl player, [HarmonyArgument(2)] byte amount)
    {
        if (systemType != SystemTypes.Electrical || amount > 4 || !IsActiveMechanic(player)
            || !OptionGroupSingleton<MechanicOptions>.Instance.FixesElectrical)
        {
            return;
        }

        var lights = __instance.Systems[SystemTypes.Electrical].TryCast<SwitchSystem>();
        if (lights == null || !lights.IsActive
            || !MechanicUtilities.TrySpend(player, OptionGroupSingleton<MechanicOptions>.Instance.LightsOrCommsCost))
        {
            return;
        }

        lights.ActualSwitches = 0;
        lights.ExpectedSwitches = 0;
    }
}
