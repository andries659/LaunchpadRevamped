using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Impostor;

/// <summary>
/// Ported from TOHO (Circumvent). A downside for balance: the Impostor can no longer use vents.
/// </summary>
public sealed class CircumventModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.circumvent");

    public override string GetDescription() => MiraLocaleManager.Get("launchpad.modifier.circumvent.TabDescription");

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<ImpostorModifierOptions>.Instance.CircumventChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && RoleTeamChecks.IsImpostorTeam(role);

    public override bool? CanVent() => false;
}
