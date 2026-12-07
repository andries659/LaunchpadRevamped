using System.Collections.Generic;
using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Neutral;

/// <summary>
/// Ported from TOHO (Overclocked). A shorter kill cooldown, for Neutral roles that use the normal kill button.
/// The cooldown itself is changed in ExtraModifierPatches (SetKillTimer).
/// </summary>
public sealed class OverclockedModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.overclocked");

    public override string GetDescription() => MiraLocaleManager.GetParsed(
        "launchpad.modifier.overclocked.TabDescription",
        new Dictionary<string, string>
        {
            ["{percent}"] = OptionGroupSingleton<OverclockedOptions>.Instance.Reduction.ToString("0"),
        });

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<NeutralModifierOptions>.Instance.OverclockedChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) =>
        base.IsModifierValidOn(role) && RoleTeamChecks.IsNeutral(role) && ModifierHelpers.HasVanillaKillButton(role)
        && (!role.Player || !role.Player.HasModifier<UnderclockedModifier>());
}
