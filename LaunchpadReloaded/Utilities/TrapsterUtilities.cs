using System.Collections.Generic;
using LaunchpadRevamped.Options.Roles.Impostor;
using LaunchpadRevamped.Roles.Impostor;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// Ported from TOHO (Trapster). Players a Trapster kills leave a booby-trapped body: whoever reports it dies instead and the
/// report does not happen. A Trapster's own body is trapped too (setting). Every client sees every kill, so every client has
/// the same list of trapped bodies.
/// </summary>
public static class TrapsterUtilities
{
    public static readonly HashSet<byte> Trapped = new();

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            Trapped.Clear();
        }
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        var killer = @event.Source;
        var victim = @event.Target;
        if (!killer || !victim || killer == victim || !killer.Data || killer.Data.Role is not TrapsterRole)
        {
            return;
        }

        Trapped.Add(victim.PlayerId);

        if (killer.AmOwner)
        {
            KillCooldownOverride.Set(killer, OptionGroupSingleton<TrapsterOptions>.Instance.KillCooldown);
        }
    }
}
