using System.Linq;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Neutral;
using LaunchpadRevamped.Utilities;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;
using LaunchpadRevamped.Modifiers;
using UnityEngine;

namespace LaunchpadRevamped.Networking.Roles;

public static class BeholderRpc
{
    /// <summary>
    /// Sent by a Beholder who fires a ray. Every client checks it and records that the ray was used, and the host picks which
    /// ray it is and tells everyone with RpcBeholderApply.
    /// </summary>
    [MethodRpc((uint)LaunchpadRpc.BeholderUse)]
    public static void RpcBeholderUse(this PlayerControl beholder, byte targetId)
    {
        if (beholder.Data.Role is not BeholderRole)
        {
            beholder.KickForCheating();
            return;
        }

        var target = AbilityUtils.GetPlayer(targetId);
        var rays = BeholderUtilities.EnabledRays();
        if (beholder.Data.IsDead || BeholderUtilities.Used.Contains(beholder.PlayerId) || rays.Length == 0
            || !target || target == beholder || target!.Data.IsDead || target.Data.Disconnected)
        {
            return;
        }

        BeholderUtilities.Used.Add(beholder.PlayerId);

        if (AmongUsClient.Instance.AmHost)
        {
            beholder.RpcBeholderApply(targetId, (byte)rays[Random.Range(0, rays.Length)]);
        }
    }

    /// <summary>Sent by the host. Every client applies what the ray does to its own view, and the host does the parts that change the game.</summary>
    [MethodRpc((uint)LaunchpadRpc.BeholderApply)]
    public static void RpcBeholderApply(this PlayerControl beholder, byte targetId, byte ray)
    {
        var target = AbilityUtils.GetPlayer(targetId);
        if (!BeholderUtilities.Used.Contains(beholder.PlayerId) || !target || ray > (byte)BeholderUtilities.Ray.Consume)
        {
            return;
        }

        var kind = (BeholderUtilities.Ray)ray;
        switch (kind)
        {
            case BeholderUtilities.Ray.Blind:
                if (target!.AmOwner && !target.Data.IsDead && !target.HasModifier<BlindedModifier>())
                {
                    target.AddModifier<BlindedModifier>();
                }

                break;
            case BeholderUtilities.Ray.Freeze:
                if (AmongUsClient.Instance.AmHost)
                {
                    target!.RpcFreeze(15f);
                }

                break;
            case BeholderUtilities.Ray.Death:
                if (AmongUsClient.Instance.AmHost && !beholder.Data.IsDead)
                {
                    beholder.RpcCustomMurder(target!, resetKillTimer: false, createDeadBody: false, teleportMurderer: false, showKillAnim: false);
                }

                break;
            case BeholderUtilities.Ray.Consume:
                BeholderUtilities.ApplyConsumedLook(target!);
                break;
        }

        if (beholder.AmOwner)
        {
            var text = LocaleFormat.Parsed("launchpad.beholder.hit", ("{ray}", MiraLocaleManager.Get($"launchpad.beholder.ray.{kind}")),
                ("{name}", target!.Data.PlayerName));
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(text, LaunchpadPalette.BeholderColor);
        }
    }
}
