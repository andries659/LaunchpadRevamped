using System.Collections.Generic;
using LaunchpadRevamped.Networking;
using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Impostor;

/// <summary>
/// Ported from TOHO (Clumsy). A kill has a chance to miss: the target is untouched and the cooldown starts over.
/// The host decides, like every other kill protection.
/// </summary>
public sealed class ClumsyModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.clumsy");

    public override string GetDescription() => MiraLocaleManager.GetParsed(
        "launchpad.modifier.clumsy.TabDescription",
        new Dictionary<string, string>
        {
            ["{chance}"] = OptionGroupSingleton<ClumsyOptions>.Instance.MissChance.ToString("0"),
        });

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<ImpostorModifierOptions>.Instance.ClumsyChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && RoleTeamChecks.IsImpostorTeam(role);

    [RegisterEvent(10)]
    public static void OnBeforeMurder(BeforeMurderEvent @event)
    {
        if (!AmongUsClient.Instance.AmHost || @event.IsCancelled || @event.IsIndirectAttack)
        {
            return;
        }

        var source = @event.Source;
        var target = @event.Target;
        if (!source || !target || !source.HasModifier<ClumsyModifier>())
        {
            return;
        }

        if (UnityEngine.Random.value * 100f >= OptionGroupSingleton<ClumsyOptions>.Instance.MissChance)
        {
            return;
        }

        @event.Cancel();
        target.RpcModifierDefense(source, ModifierDefenseRpc.Miss);
    }
}
