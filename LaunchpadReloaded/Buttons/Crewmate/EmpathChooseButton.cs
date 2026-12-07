using LaunchpadRevamped.Features;
using LaunchpadRevamped.Roles.Crewmate;
using LaunchpadRevamped.Utilities;
using MiraAPI.Hud;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using UnityEngine;
using System.Collections.Generic;

namespace LaunchpadRevamped.Buttons.Crewmate;

/// <summary>
/// Opens the shapeshift-style player menu, like TOHO's Empath. The chosen player can be any living player at any distance.
/// </summary>
public class EmpathChooseButton : BaseLaunchpadButton
{
    public override string Name => "launchpad.button.empathChoose";
    public override float Cooldown => 1f;
    public override float EffectDuration => 0;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => LaunchpadAssets.InvestigateButton;
    public override bool TimerAffectedByPlayer => true;
    public override bool AffectedByHack => true;

    public override bool Enabled(RoleBehaviour? role) => role is EmpathRole;

    protected override void OnClick()
    {
        SetTimerPaused(true);

        var playerMenu = CustomPlayerMenu.Create();
        playerMenu.Begin(plr => !plr.AmOwner && !plr.Data.IsDead && !plr.Data.Disconnected, plr =>
        {
            SetTimerPaused(false);

            if (plr == null)
            {
                SetTimer(0);
                return;
            }

            EmpathUtilities.Select(plr);
            EmpathUtilities.Notify(MiraLocaleManager.GetParsed("launchpad.empath.selected", new Dictionary<string, string>
            {
                ["{name}"] = plr.Data.PlayerName,
            }));
            playerMenu.Close();
        });
    }
}
