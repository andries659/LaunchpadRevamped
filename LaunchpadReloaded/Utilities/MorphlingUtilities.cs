using LaunchpadRevamped.Buttons.Impostor;
using LaunchpadRevamped.Options.Roles.Impostor;
using LaunchpadRevamped.Roles.Impostor;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Hud;

namespace LaunchpadRevamped.Utilities;

public static class MorphlingUtilities
{
    // Same as the Swapshifter: the disguise ends before a meeting starts.
    [RegisterEvent]
    public static void OnReportBody(ReportBodyEvent @event)
    {
        if (PlayerControl.LocalPlayer.Data.Role is MorphlingRole && CustomButtonSingleton<MorphButton>.Instance.EffectActive)
        {
            CustomButtonSingleton<MorphButton>.Instance.OnEffectEnd();
        }
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent @event)
    {
        var killer = @event.Source;
        if (killer && killer.AmOwner && killer.Data.Role is MorphlingRole && killer != @event.Target)
        {
            KillCooldownOverride.Set(killer, OptionGroupSingleton<MorphlingOptions>.Instance.KillCooldown);
        }
    }
}
