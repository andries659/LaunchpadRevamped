using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Coven;
using LaunchpadRevamped.Roles.Coven;
using LaunchpadRevamped.Utilities;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace LaunchpadRevamped.Buttons.Coven;

/// <summary>Pick any living player from the menu. Two picks swap their modifiers when the next meeting starts.</summary>
public class HarvestSelectButton : BaseLaunchpadButton
{
    public override string Name => "launchpad.button.harvest";
    public override float Cooldown => OptionGroupSingleton<HarvesterOptions>.Instance.SwapCooldown;
    public override float EffectDuration => 0;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.SwapButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is HarvesterRole;

    public override bool CanUse()
    {
        return base.CanUse() && HarvesterUtilities.PickCount(PlayerControl.LocalPlayer.PlayerId) < 2;
    }

    protected override void OnClick()
    {
        SetTimerPaused(true);

        var playerMenu = CustomPlayerMenu.Create();
        playerMenu.Begin(plr => !plr.Data.IsDead && !plr.Data.Disconnected, plr =>
        {
            SetTimerPaused(false);

            if (plr == null)
            {
                SetTimer(0);
                return;
            }

            PlayerControl.LocalPlayer.RpcHarvesterSelect(plr.PlayerId);
            playerMenu.Close();
        });
    }
}
