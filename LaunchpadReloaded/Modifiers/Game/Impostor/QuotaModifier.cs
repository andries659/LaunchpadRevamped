using System.Collections.Generic;
using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Impostor;

/// <summary>
/// Ported from TOHO (Quota). The Impostor only wins with the team if they made enough kills.
/// </summary>
public sealed class QuotaModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.quota");

    public override string GetDescription() => MiraLocaleManager.GetParsed(
        "launchpad.modifier.quota.TabDescription",
        new Dictionary<string, string>
        {
            ["{kills}"] = ((int)OptionGroupSingleton<QuotaOptions>.Instance.Kills).ToString(),
        });

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<ImpostorModifierOptions>.Instance.QuotaChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && RoleTeamChecks.IsImpostorTeam(role);

    public int Kills { get; private set; }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        var quota = @event.Source ? @event.Source.GetModifier<QuotaModifier>() : null;
        if (quota != null)
        {
            quota.Kills++;
        }
    }

    // Returning null keeps the normal win condition, false takes the win away.
    public override bool? DidWin(GameOverReason reason)
    {
        return Kills >= (int)OptionGroupSingleton<QuotaOptions>.Instance.Kills ? null : false;
    }
}
