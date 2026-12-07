using System.Collections.Generic;
using System.Linq;
using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Impostor;

/// <summary>
/// Ported from TOHO (Last Impostor). Given automatically by the host to the last living Impostor when the game started
/// with more than one, with the chance set in the Impostor modifier options (rolled once per game). It lowers the kill
/// cooldown (see ExtraModifierPatches). It is never handed out by the normal modifier assignment at the start of the game.
/// </summary>
public sealed class LastImpostorModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.lastImpostor");

    public override string GetDescription() => MiraLocaleManager.GetParsed(
        "launchpad.modifier.lastImpostor.TabDescription",
        new Dictionary<string, string>
        {
            ["{percent}"] = OptionGroupSingleton<LastImpostorOptions>.Instance.Reduction.ToString("0"),
        });

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<ImpostorModifierOptions>.Instance.LastImpostorChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => false;

    private static int _startingImpostors;
    private static bool _rolled;

    public override void OnActivate()
    {
        if (Player && Player.AmOwner)
        {
            var reduction = OptionGroupSingleton<LastImpostorOptions>.Instance.Reduction;
            Player.SetKillTimer(Player.killTimer * (1f - reduction / 100f));
        }
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            _startingImpostors = ModifierHelpers.AliveImpostorTeam().Length;
            _rolled = false;
            return;
        }

        CheckForLastImpostor();
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        CheckForLastImpostor();
    }

    private static void CheckForLastImpostor()
    {
        var chance = OptionGroupSingleton<ImpostorModifierOptions>.Instance.LastImpostorChance;
        if (!AmongUsClient.Instance.AmHost || chance <= 0f || _rolled || _startingImpostors < 2)
        {
            return;
        }

        var alive = ModifierHelpers.AliveImpostorTeam();
        if (alive.Length != 1 || alive.Any(player => player.HasModifier<LastImpostorModifier>()))
        {
            return;
        }

        // One roll per game, the moment a single Impostor is left.
        _rolled = true;
        if (UnityEngine.Random.value * 100f < chance)
        {
            alive[0].RpcAddModifier<LastImpostorModifier>();
        }
    }
}
