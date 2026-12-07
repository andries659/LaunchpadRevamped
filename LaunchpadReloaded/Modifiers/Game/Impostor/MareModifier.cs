using System.Collections.Generic;
using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;
using UnityEngine;

namespace LaunchpadRevamped.Modifiers.Game.Impostor;

/// <summary>
/// Ported from TOHO (Mare). While the lights are out you move faster and your kill cooldown is short. The cooldown part is
/// in ExtraModifierPatches (SetKillTimer); the speed is only changed on the owner's client.
/// </summary>
public sealed class MareModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.mare");

    public override string GetDescription() => MiraLocaleManager.GetParsed(
        "launchpad.modifier.mare.TabDescription",
        new Dictionary<string, string>
        {
            ["{boost}"] = OptionGroupSingleton<MareOptions>.Instance.SpeedBoost.ToString("0.0"),
            ["{cooldown}"] = OptionGroupSingleton<MareOptions>.Instance.KillCooldown.ToString("0.#"),
        });

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<ImpostorModifierOptions>.Instance.MareChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && RoleTeamChecks.IsImpostorTeam(role);

    private bool _boosted;
    private float _factor = 1f;

    public override void FixedUpdate()
    {
        if (!Player || !Player.AmOwner || !Player.Data)
        {
            return;
        }

        var dark = !MeetingHud.Instance && !Player.Data.IsDead && ModifierHelpers.IsLightsOut();
        if (dark && !_boosted)
        {
            Begin();
        }
        else if (!dark && _boosted)
        {
            End();
        }
    }

    private void Begin()
    {
        var options = OptionGroupSingleton<MareOptions>.Instance;
        _boosted = true;
        _factor = options.SpeedBoost;
        Player.MyPhysics.Speed *= _factor;
        Player.SetKillTimer(Mathf.Min(Player.killTimer, options.KillCooldown));
    }

    private void End()
    {
        if (!_boosted)
        {
            return;
        }

        _boosted = false;
        Player.MyPhysics.Speed /= _factor;
    }

    public override void OnMeetingStart() => End();

    public override void OnDeactivate() => End();

    public override void OnDeath(DeathReason reason)
    {
        End();
        base.OnDeath(reason);
    }
}
