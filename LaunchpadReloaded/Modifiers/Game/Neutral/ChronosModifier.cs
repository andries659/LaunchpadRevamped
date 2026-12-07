using System.Collections.Generic;
using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Neutral;

/// <summary>
/// Ported from TOHO (Chronos). While a Chronos is alive, the discussion time of every meeting is bent. The effect is in
/// ExtraModifierPatches.
/// </summary>
public sealed class ChronosModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.chronos");

    public override string GetDescription() => MiraLocaleManager.GetParsed(
        "launchpad.modifier.chronos.TabDescription",
        new Dictionary<string, string>
        {
            ["{cut}"] = OptionGroupSingleton<ChronosOptions>.Instance.Cut.ToString("0"),
            ["{seconds}"] = OptionGroupSingleton<ChronosOptions>.Instance.Extend.ToString("0"),
        });

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<NeutralModifierOptions>.Instance.ChronosChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && RoleTeamChecks.IsNeutral(role);
}
