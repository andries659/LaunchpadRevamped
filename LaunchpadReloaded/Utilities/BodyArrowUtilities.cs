using LaunchpadRevamped.Components;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Options.Roles.Neutral;
using LaunchpadRevamped.Roles.Neutral;
using MiraAPI.GameOptions;
using MiraAPI.Translation;
using UnityEngine;

namespace LaunchpadRevamped.Utilities;

/// <summary>
/// An arrow to the nearest body for the Amnesiac and the Vulture (TOHO gives them an arrow to every body; one arrow to the nearest
/// keeps the screen readable). The Amnesiac's report button is also relabelled. Runs on the local player only, every frame.
/// </summary>
public static class BodyArrowUtilities
{
    private static ArrowBehaviour? _arrow;

    private static void Hide()
    {
        if (_arrow)
        {
            _arrow!.gameObject.SetActive(false);
        }
    }

    public static void Update()
    {
        var local = PlayerControl.LocalPlayer;
        if (!local || !local.Data || local.Data.IsDead || !ShipStatus.Instance || MeetingHud.Instance)
        {
            Hide();
            return;
        }

        Color color;
        bool show;
        if (local.Data.Role is AmnesiacRole)
        {
            color = LaunchpadPalette.AmnesiacColor;
            show = OptionGroupSingleton<AmnesiacOptions>.Instance.ShowArrows;
            HudManager.Instance.ReportButton.OverrideText(MiraLocaleManager.Get("launchpad.amnesiac.reportButton", "Remember"));
        }
        else if (local.Data.Role is VultureRole)
        {
            color = LaunchpadPalette.VultureColor;
            show = OptionGroupSingleton<VultureOptions>.Instance.ShowArrows;
        }
        else
        {
            Hide();
            return;
        }

        DeadBodyCacheComponent? nearest = null;
        var best = float.MaxValue;
        foreach (var body in DeadBodyCacheComponent.AllBodies)
        {
            if (!body || body.hidden || !body.body)
            {
                continue;
            }

            var distance = Vector2.Distance(local.GetTruePosition(), body.body.transform.position);
            if (distance < best)
            {
                best = distance;
                nearest = body;
            }
        }

        if (!show || nearest == null)
        {
            Hide();
            return;
        }

        if (!_arrow)
        {
            _arrow = MiraAPI.Utilities.Helpers.CreateArrow(local.transform, color);
        }

        _arrow!.gameObject.SetActive(true);
        _arrow.target = nearest.body.transform.position;
    }
}
