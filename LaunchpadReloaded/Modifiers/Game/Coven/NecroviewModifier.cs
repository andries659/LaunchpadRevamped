using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Coven;

/// <summary>
/// Ported from TOHO (Necroview). In meetings the names of dead players are coloured by the team they were on: red for
/// Impostor, cyan for Crewmate, grey for Neutral and purple for the Coven. The effect is in ExtraModifierPatches.
/// </summary>
public sealed class NecroviewModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.necroview");

    public override string GetDescription() => MiraLocaleManager.Get("launchpad.modifier.necroview.TabDescription");

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<CovenModifierOptions>.Instance.NecroviewChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && RoleTeamChecks.IsCoven(role);
}
