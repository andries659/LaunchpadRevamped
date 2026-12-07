using System.Collections.Generic;
using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using UnityEngine;

namespace LaunchpadRevamped.Modifiers.Game.Impostor;

/// <summary>
/// Ported from TOHO (Stealer). Every kill earns extra votes for the next meetings, added the same way the Mayor
/// modifier adds its votes. Kills are counted on every client, so everyone agrees on the number.
/// </summary>
public sealed class StealerModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.stealer");

    public override string GetDescription() => MiraLocaleManager.GetParsed(
        "launchpad.modifier.stealer.TabDescription",
        new Dictionary<string, string>
        {
            ["{votes}"] = OptionGroupSingleton<StealerOptions>.Instance.VotesPerKill.ToString("0.#"),
        });

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<ImpostorModifierOptions>.Instance.StealerChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && RoleTeamChecks.IsImpostorTeam(role);

    public int Kills { get; private set; }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        var stealer = @event.Source ? @event.Source.GetModifier<StealerModifier>() : null;
        if (stealer != null)
        {
            stealer.Kills++;
        }
    }

    public override void OnMeetingStart()
    {
        var extra = Mathf.FloorToInt(Kills * OptionGroupSingleton<StealerOptions>.Instance.VotesPerKill);
        if (extra <= 0)
        {
            return;
        }

        var voteData = Player.GetVoteData();
        if (!voteData)
        {
            return;
        }

        voteData.VotesRemaining += extra;
    }
}
