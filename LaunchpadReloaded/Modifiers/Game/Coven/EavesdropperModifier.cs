using System.Collections.Generic;
using LaunchpadRevamped.Networking;
using LaunchpadRevamped.Options.Modifiers;
using LaunchpadRevamped.Utilities;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Roles;
using MiraAPI.Translation;

namespace LaunchpadRevamped.Modifiers.Game.Coven;

/// <summary>
/// Ported from TOHO (Eavesdropper / Sleuth). When a meeting starts because a body was reported, you have a chance to learn
/// the role of the dead player. Only your own client shows the message.
/// </summary>
public sealed class EavesdropperModifier : LPModifier
{
    public override string ModifierName => MiraLocaleManager.Get("launchpad.modifier.eavesdropper");

    public override string GetDescription() => MiraLocaleManager.GetParsed(
        "launchpad.modifier.eavesdropper.TabDescription",
        new Dictionary<string, string>
        {
            ["{chance}"] = OptionGroupSingleton<EavesdropperOptions>.Instance.RevealChance.ToString("0"),
        });

    public override int GetAssignmentChance() => (int)OptionGroupSingleton<CovenModifierOptions>.Instance.EavesdropperChance;
    public override int GetAmountPerGame() => 1;

    public override bool IsModifierValidOn(RoleBehaviour role) => base.IsModifierValidOn(role) && RoleTeamChecks.IsCoven(role);

    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent @event)
    {
        var local = PlayerControl.LocalPlayer;
        if (!local || !local.Data || local.Data.IsDead || !local.HasModifier<EavesdropperModifier>())
        {
            return;
        }

        var body = ModifierHelpers.ReportedBody();
        if (body == null || !body.Role)
        {
            return;
        }

        if (UnityEngine.Random.value * 100f >= OptionGroupSingleton<EavesdropperOptions>.Instance.RevealChance)
        {
            return;
        }

        var role = body.Role;
        var roleName = role is ICustomRole custom ? custom.RoleName : role.NiceName;
        RpcWelcomeMessage.ShowLocal(MiraLocaleManager.GetParsed(
            "launchpad.modifier.eavesdropper.learned",
            new Dictionary<string, string> { ["{player}"] = body.PlayerName, ["{role}"] = roleName }));
    }
}
