using System.Linq;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Coven;
using LaunchpadRevamped.Roles.Coven;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Networking;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Coven;

public class ConjureButton : BaseLaunchpadButton
{
    public override string Name => "launchpad.button.conjure";
    public override float Cooldown => OptionGroupSingleton<ConjurerOptions>.Instance.ConjureCooldown;
    public override float EffectDuration => 0;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.BombButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is ConjurerRole;

    public void RefreshName()
    {
        var key = ConjurerUtilities.Marks.Count > 0 ? "launchpad.button.conjureBlast" : Name;
        OverrideName(MiraLocaleManager.Get(key, key).ToUpperInvariant());
    }

    protected override void OnClick()
    {
        var local = PlayerControl.LocalPlayer;
        if (ConjurerUtilities.Marks.Count == 0)
        {
            ConjurerUtilities.Marks.Add(local.GetTruePosition());
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                MiraLocaleManager.Get("launchpad.conjurer.marked", "Position marked!"), LaunchpadPalette.ConjurerColor);
            RefreshName();
            return;
        }

        var options = OptionGroupSingleton<ConjurerOptions>.Instance;
        var marks = ConjurerUtilities.Marks.ToArray();
        ConjurerUtilities.Marks.Clear();

        foreach (var player in PlayerControl.AllPlayerControls.ToArray())
        {
            if (!player || !player.Data || player.Data.IsDead || player.Data.Disconnected
                || (CovenUtils.IsCoven(player) && !options.CovenDiesInBlast))
            {
                continue;
            }

            var position = player.GetTruePosition();
            if (marks.Any(mark => Vector2.Distance(mark, position) <= options.ConjureRadius))
            {
                local.RpcCustomMurder(player, resetKillTimer: false, teleportMurderer: false, showKillAnim: false);
            }
        }

        MiraAPI.Utilities.Helpers.CreateAndShowNotification(
            MiraLocaleManager.Get("launchpad.conjurer.meteor", "The meteor strikes!"), LaunchpadPalette.ConjurerColor);
        RefreshName();
    }
}
