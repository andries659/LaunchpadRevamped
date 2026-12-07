using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Neutral;

/// <summary>
/// Ported from TOHO (Watcher). In meetings you see who everyone voted for, even when votes are anonymous.
/// The effect is in ExtraModifierPatches.
/// </summary>
public sealed class WatcherModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.watcher");

    public override string GetDescription() => MiraLocaleManager.Get("launchpad.modifier.watcher.TabDescription");

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<NeutralModifierOptions>.Instance.WatcherChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && RoleTeamChecks.IsNeutral(role);
}
