using System.Collections.Generic;
using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Impostor;

/// <summary>
/// Ported from TOHO (Temporal). Every kill adds time to the emergency button cooldown. The event runs on every client,
/// so every client's button cooldown grows by the same amount.
/// </summary>
public sealed class TemporalModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.temporal");

    public override string GetDescription() => MiraLocaleManager.GetParsed(
        "launchpad.modifier.temporal.TabDescription",
        new Dictionary<string, string>
        {
            ["{seconds}"] = OptionGroupSingleton<TemporalOptions>.Instance.Increase.ToString("0.#"),
        });

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<ImpostorModifierOptions>.Instance.TemporalChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && RoleTeamChecks.IsImpostorTeam(role);

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        if (@event.Source && @event.Source.HasModifier<TemporalModifier>())
        {
            ModifierHelpers.AddEmergencyCooldown(OptionGroupSingleton<TemporalOptions>.Instance.Increase);
        }
    }
}
