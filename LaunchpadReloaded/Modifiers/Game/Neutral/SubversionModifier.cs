using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Neutral;

/// <summary>
/// Ported from TOHO (Subversion). The player gets the sabotage button even though their role normally has none.
/// The Coven version is the Saboteur. The button handling is in ExtraModifierPatches.
/// </summary>
public sealed class SubversionModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.subversion");

    public override string GetDescription() => MiraLocaleManager.Get("launchpad.modifier.subversion.TabDescription");

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<NeutralModifierOptions>.Instance.SubversionChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && RoleTeamChecks.IsNeutral(role);
}
