using System.Collections.Generic;
using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Neutral;

/// <summary>
/// Ported from TOHO (Underclocked). A longer kill cooldown, for Neutral roles that use the normal kill button.
/// The cooldown itself is changed in ExtraModifierPatches (SetKillTimer).
/// </summary>
public sealed class UnderclockedModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.underclocked");

    public override string GetDescription() => MiraLocaleManager.GetParsed(
        "launchpad.modifier.underclocked.TabDescription",
        new Dictionary<string, string>
        {
            ["{percent}"] = OptionGroupSingleton<UnderclockedOptions>.Instance.Increase.ToString("0"),
        });

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<NeutralModifierOptions>.Instance.UnderclockedChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) =>
        base.IsModifierValidOn(role) && RoleTeamChecks.IsNeutral(role) && ModifierHelpers.HasVanillaKillButton(role)
        && (!role.Player || !role.Player.HasModifier<OverclockedModifier>());
}
