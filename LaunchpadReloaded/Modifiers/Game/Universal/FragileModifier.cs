using LaunchpadRevamped.Options.Modifiers;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Universal;

/// <summary>
/// Ported from TOHO (Fragile). Any attack kills you, because the attack ignores every defense: shields, the Lucky dodge,
/// the Jinx and Extra Life do not work against it. Runs before the other kill handlers so they see the flag.
/// </summary>
public sealed class FragileModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.fragile");

    public override string GetDescription() => MiraLocaleManager.Get("launchpad.modifier.fragile.TabDescription");

    public override int GetAssignmentChance() =>
        (int)OptionGroupSingleton<UniversalModifierOptions>.Instance.FragileChance;

    public override int GetAmountPerGame() => 1;

    [RegisterEvent(-100)]
    public static void OnBeforeMurder(BeforeMurderEvent @event)
    {
        if (@event.Target && @event.Target.HasModifier<FragileModifier>())
        {
            @event.IgnoreDefense = true;
        }
    }
}
