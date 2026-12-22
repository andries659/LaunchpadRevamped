using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using LaunchpadRevamped.Features;
using LaunchpadRevamped.Networking;
using LaunchpadRevamped.Networking.Roles;
using LaunchpadRevamped.Options.Roles.Impostor;
using LaunchpadRevamped.Roles.Impostor;
using MiraAPI.GameOptions;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace LaunchpadRevamped.Patches.Roles.Eraser;

/// <summary>
/// Meeting UI of the Eraser: a third button next to the green confirm and red cancel buttons of a player row. It is
/// cloned from the confirm button, so it keeps the confirm button's collider and button group (it appears and
/// disappears together with them). The cloned graphics are hidden and LaunchpadAssets.EraseButton is drawn in their
/// place. It sits to the left of the confirm button.
///
/// The button is available for every player, even ones that cannot be erased, so it never gives away who is a
/// Neutral or Coven.
/// </summary>
[HarmonyPatch(typeof(MeetingHud))]
public static class EraserMeetingPatches
{
    // Color of the border shown while the mouse is over the button. Tweak to taste.
    private static readonly Color HoverBorderColor = new(1f, 0.15f, 0.15f);

    // How far the border sticks out around the button (1.12 = 12% bigger than the button).
    private const float BorderScale = 1.12f;

    // Used when the row has no cancel button to measure the button spacing from.
    private static readonly Vector3 FallbackSpacing = new(0.6f, 0f, 0f);

    private static readonly Dictionary<byte, GameObject> Buttons = new();

    [HarmonyPostfix]
    [HarmonyPatch(nameof(MeetingHud.Start))]
    public static void StartPostfix(MeetingHud __instance)
    {
        Buttons.Clear();

        var local = PlayerControl.LocalPlayer;
        if (!local || !local.Data || local.Data.IsDead || local.Data.Role is not EraserRole)
        {
            return;
        }

        var sprite = LaunchpadAssets.EraseButton.LoadAsset();
        if (!sprite)
        {
            UnityEngine.Debug.LogWarning("[Eraser] The erase sprite could not be loaded, no erase buttons were created.");
            return;
        }

        foreach (var area in __instance.playerStates)
        {
            var targetId = area.TargetId();
            if (targetId == local.PlayerId)
            {
                continue;
            }

            var button = CreateButton(area, targetId, sprite);
            if (button)
            {
                Buttons[targetId] = button!;
            }
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(MeetingHud.Update))]
    public static void UpdatePostfix(MeetingHud __instance)
    {
        if (Buttons.Count == 0)
        {
            return;
        }

        var local = PlayerControl.LocalPlayer;
        EraserRole.Used.TryGetValue(local.PlayerId, out var used);

        var can = local && local.Data && !local.Data.IsDead && local.Data.Role is EraserRole && !__instance.IsOver()
                  && used < (int)OptionGroupSingleton<EraserOptions>.Instance.EraseUses
                  && !EraserRole.UsedThisMeeting.Contains(local.PlayerId);

        // Whether the button is actually on screen is up to its parent group: it only shows while the row's
        // confirm / cancel buttons do.
        foreach (var (targetId, button) in Buttons)
        {
            if (!button)
            {
                continue;
            }

            var target = GameData.Instance.GetPlayerById(targetId);
            button.SetActive(can && target != null && !target.IsDead && !target.Disconnected);

            // The cloned green highlight gets switched back on by the game, so keep hiding everything but ours.
            foreach (var renderer in button.GetComponentsInChildren<SpriteRenderer>(true))
            {
                if (renderer && renderer.name is not ("EraseIcon" or "EraseBorder"))
                {
                    renderer.enabled = false;
                }
            }
        }
    }

    private static GameObject? CreateButton(PlayerVoteArea area, byte targetId, Sprite sprite)
    {
        if (!area.Buttons)
        {
            return null;
        }

        var group = area.Buttons.transform;
        var confirm = group.Find("ConfirmButton");
        var cancel = group.Find("CancelButton");
        if (!confirm)
        {
            UnityEngine.Debug.LogWarning("[Eraser] ConfirmButton template not found on a player row, erase button skipped.");
            return null;
        }

        var go = Object.Instantiate(confirm!.gameObject, group);
        go.name = "EraseButton";

        // One button-width to the left of the confirm button (same spacing as between confirm and cancel).
        var spacing = cancel ? cancel!.localPosition - confirm.localPosition : FallbackSpacing;
        spacing.y = 0f;
        spacing.z = 0f;
        go.transform.localPosition = confirm.localPosition - spacing;
        go.transform.localRotation = confirm.localRotation;
        go.transform.localScale = confirm.localScale;

        // EraseButton.png is a complete button (box and icon), so hide every renderer of the clone, box included,
        // and draw our sprite in its place.
        var root = go.GetComponent<SpriteRenderer>();
        var boxSize = root && root.sprite ? root.sprite.bounds.size : Vector3.one * 0.5f;

        foreach (var renderer in go.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (renderer)
            {
                renderer.enabled = false;
            }
        }

        var iconObject = new GameObject("EraseIcon");
        iconObject.transform.SetParent(go.transform, false);
        iconObject.transform.localPosition = new Vector3(0f, 0f, -0.1f);
        iconObject.layer = go.layer;

        var iconRenderer = iconObject.AddComponent<SpriteRenderer>();
        iconRenderer.sprite = sprite;
        if (root)
        {
            iconRenderer.sortingLayerID = root.sortingLayerID;
            iconRenderer.sortingOrder = root.sortingOrder + 1;
        }

        // Make our sprite the same size as the box it replaces, whatever the PNG's resolution is.
        var spriteSize = sprite.bounds.size;
        var iconScale = Mathf.Min(boxSize.x / spriteSize.x, boxSize.y / spriteSize.y);
        iconObject.transform.localScale = Vector3.one * iconScale;

        // Our own hover border: a slightly bigger, red tinted copy of the sprite behind the button.
        var borderObject = new GameObject("EraseBorder");
        borderObject.transform.SetParent(go.transform, false);
        borderObject.transform.localPosition = new Vector3(0f, 0f, -0.05f);
        borderObject.transform.localScale = Vector3.one * (iconScale * BorderScale);
        borderObject.layer = go.layer;

        var border = borderObject.AddComponent<SpriteRenderer>();
        border.sprite = sprite;
        border.color = Color.clear;
        border.sortingLayerID = iconRenderer.sortingLayerID;
        border.sortingOrder = iconRenderer.sortingOrder;
        iconRenderer.sortingOrder++;

        // The cloned rollover handler is not needed, the button's own mouse events show the border instead.
        var rollover = go.GetComponent<ButtonRolloverHandler>();
        if (rollover)
        {
            rollover.enabled = false;
        }

        // Keep the clone's collider, replace what hovering and clicking do.
        var button = go.GetComponent<PassiveButton>();
        if (button)
        {
            button.OnMouseOver = new UnityEvent();
            button.OnMouseOver.AddListener((UnityAction)(() => border.color = HoverBorderColor));
            button.OnMouseOut = new UnityEvent();
            button.OnMouseOut.AddListener((UnityAction)(() => border.color = Color.clear));

            button.OnClick = new Button.ButtonClickedEvent();
            button.OnClick.AddListener((UnityAction)(() => PlayerControl.LocalPlayer.RpcErase(targetId)));
        }

        return go;
    }
}
