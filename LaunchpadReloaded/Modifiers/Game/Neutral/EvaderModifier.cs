using System.Collections.Generic;
using LaunchpadRevamped.Networking;
using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Meeting.Voting;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Neutral;

/// <summary>
/// Ported from TOHO (Evader). When the vote ends on you, there is a chance nobody gets ejected.
/// </summary>
public sealed class EvaderModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.evader");

    public override string GetDescription() => MiraLocaleManager.GetParsed(
        "launchpad.modifier.evader.TabDescription",
        new Dictionary<string, string>
        {
            ["{chance}"] = OptionGroupSingleton<EvaderOptions>.Instance.EscapeChance.ToString("0"),
        });

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<NeutralModifierOptions>.Instance.EvaderChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && RoleTeamChecks.IsNeutral(role);

    [RegisterEvent]
    public static void OnProcessVotes(ProcessVotesEvent @event)
    {
        if (!AmongUsClient.Instance.AmHost)
        {
            return;
        }

        var exiled = @event.ExiledPlayer;
        if (exiled == null || !exiled.Object || !exiled.Object.HasModifier<EvaderModifier>())
        {
            return;
        }

        if (UnityEngine.Random.value * 100f >= OptionGroupSingleton<EvaderOptions>.Instance.EscapeChance)
        {
            return;
        }

        @event.ExiledPlayer = null;
        RpcWelcomeMessage.Broadcast(MiraLocaleManager.GetParsed(
            "launchpad.modifier.evader.escaped",
            new Dictionary<string, string> { ["{player}"] = exiled.PlayerName }));
    }
}
