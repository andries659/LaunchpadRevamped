using System;
using LaunchpadRevamped.Modifiers.Game.Impostor;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;

namespace LaunchpadRevamped.Options.Modifiers;

public class MareOptions : AbstractOptionGroup<MareModifier>
{
    public override string GroupName => "launchpad.options.mare";

    public override Func<bool> GroupVisible =>
        () => OptionGroupSingleton<ImpostorModifierOptions>.Instance.MareChance > 0;

    [ModdedNumberOption("launchpad.options.mare.speedBoost", 1.1f, 2f, 0.1f, MiraNumberSuffixes.Multiplier)]
    public float SpeedBoost { get; set; } = 1.3f;

    [ModdedNumberOption("launchpad.options.mare.killCooldown", 0f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float KillCooldown { get; set; } = 7.5f;
}
