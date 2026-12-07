using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Coven;

/// <summary>
/// The Coven version of Subversion (TOHO): the player gets the sabotage button even though their role normally has none.
/// The button handling is in ExtraModifierPatches.
/// </summary>
public sealed class SaboteurModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.saboteur");

    public override string GetDescription() => MiraLocaleManager.Get("launchpad.modifier.saboteur.TabDescription");

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<CovenModifierOptions>.Instance.SaboteurChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && RoleTeamChecks.IsCoven(role);
}
