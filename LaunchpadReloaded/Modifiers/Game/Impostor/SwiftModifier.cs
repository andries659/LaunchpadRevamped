using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Impostor;

/// <summary>
/// Ported from TOHO (Swift). Your kills do not make you jump to the body. The effect is in ExtraModifierPatches.
/// </summary>
public sealed class SwiftModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.swift");

    public override string GetDescription() => MiraLocaleManager.Get("launchpad.modifier.swift.TabDescription");

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<ImpostorModifierOptions>.Instance.SwiftChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && RoleTeamChecks.IsImpostorTeam(role);
}
