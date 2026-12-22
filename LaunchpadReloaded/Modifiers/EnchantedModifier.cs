using LaunchpadRevamped.Features;
using LaunchpadRevamped.Utilities;
using MiraAPI.Modifiers;
using MiraAPI.Translation;
using UnityEngine;

namespace LaunchpadRevamped.Modifiers;

/// <summary>
/// Given by the Witch Doctor (TOHO's "Enchanted"). An enchanted player keeps their role but counts as part of the Coven: they are counted
/// for the Coven's win and win with it. Coven members and enchanted players are shown to each other with an outline.
/// </summary>
public sealed class EnchantedModifier : BaseModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.enchanted");

    public override string GetDescription() => MiraLocaleManager.Get("launchpad.modifier.enchanted.TabDescription");

    private static bool LocalKnowsCoven()
    {
        var local = PlayerControl.LocalPlayer;
        return local && local.Data && (local.Data.IsDead || CovenUtils.IsCoven(local));
    }

    public override void FixedUpdate()
    {
        if (!Player || !Player.cosmetics || Player.AmOwner || !LocalKnowsCoven())
        {
            return;
        }

        Player.cosmetics.SetOutline(true, new Il2CppSystem.Nullable<Color>(LaunchpadPalette.CovenColor));
    }

    public override void OnDeactivate()
    {
        if (Player && Player.cosmetics && !Player.AmOwner)
        {
            Player.cosmetics.SetOutline(false, new Il2CppSystem.Nullable<Color>(LaunchpadPalette.CovenColor));
        }
    }
}
