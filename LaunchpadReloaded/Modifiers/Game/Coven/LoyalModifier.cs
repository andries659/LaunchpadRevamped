using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Coven;

/// <summary>
/// Ported from TOHO (Loyal). You cannot be recruited or turned: the Vampire's bite and the Puppeteer's control fail on you.
/// The checks are in ExtraModifierPatches.
/// </summary>
public sealed class LoyalModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.loyal");

    public override string GetDescription() => MiraLocaleManager.Get("launchpad.modifier.loyal.TabDescription");

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<CovenModifierOptions>.Instance.LoyalChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && RoleTeamChecks.IsCoven(role);
}
