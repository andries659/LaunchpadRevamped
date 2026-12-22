using HarmonyLib;
using LaunchpadRevamped.Features;
using UnityEngine;

namespace LaunchpadRevamped.Patches.Generic;

/// <summary>
/// Wraps the in-game map in a tablet frame.
/// </summary>
[HarmonyPatch(typeof(MapBehaviour), nameof(MapBehaviour.Awake))]
public static class MapTabletPatch
{
    private const string FrameName = "LaunchpadTabletFrame";
    private const string BackingName = "LaunchpadTabletBacking";
    private const string CloseButtonName = "CloseButton";

    // Where the transparent "screen" sits inside MapTablet.png (359x200 source image),
    // as fractions of the full sprite. Re-measure these if you change the image.
    private const float ScreenWidthFraction = 308f / 359f;
    private const float ScreenHeightFraction = 164f / 200f;
    private const float ScreenCenterOffsetX = (176.5f - 179.5f) / 359f; // screen is ~3px left of centre
    private const float ScreenCenterOffsetY = 0.5f / 200f;

    // Extra breathing room between the map and the screen edge (1 = none).
    private const float ScreenPadding = 1.04f;

    // Renderers bigger than this fraction of the camera view are ignored when measuring the map.
    private const float MaxRendererViewFraction = 1.0f;

    // How much of the camera view the finished tablet may take up (1 = edge to edge).
    private const float TabletViewFraction = 0.92f;

    // How far the close (X) button sits in from the screen's top-left corner, as a fraction of the screen height.
    private const float CloseButtonInset = 0.07f;

    // Prints every sprite under the map to the BepInEx console/log so we can see what is being measured.
    private const bool LogRenderers = true;

    private static readonly Color ScreenColor = new Color32(0x2B, 0x3A, 0x3F, 0xFF);

    public static void Postfix(MapBehaviour __instance)
    {
        var root = __instance.transform;
        if (root.Find(FrameName)) return;

        // Measure everything the map currently draws, in the map's local space.
        if (!TryGetLocalBounds(root, out var mapBounds)) return;

        var frameSprite = LaunchpadAssets.MapTablet.LoadAsset();
        var spriteSize = frameSprite.bounds.size; // world units at scale 1

        // Scale the frame so the transparent screen fully contains the map (letterboxed, never stretched).
        var screenW = spriteSize.x * ScreenWidthFraction;
        var screenH = spriteSize.y * ScreenHeightFraction;
        var scale = Mathf.Max(mapBounds.size.x / screenW, mapBounds.size.y / screenH) * ScreenPadding;

        // Put the screen's centre on the map's centre.
        var frameOffset = new Vector3(-ScreenCenterOffsetX * spriteSize.x, -ScreenCenterOffsetY * spriteSize.y, 0f) * scale;
        if (LogRenderers)
            Info($"[MapTablet] map bounds size=({mapBounds.size.x:F2}, {mapBounds.size.y:F2}) frame scale={scale:F2}");

        var framePos = new Vector3(mapBounds.center.x, mapBounds.center.y, 5f) + frameOffset;

        // Frame (behind the map).
        var frame = new GameObject(FrameName) { layer = root.gameObject.layer };
        frame.transform.SetParent(root, false);
        frame.transform.localPosition = framePos;
        frame.transform.localScale = Vector3.one * scale;
        frame.AddComponent<SpriteRenderer>().sprite = frameSprite;

        // Solid screen colour (behind the frame) so letterbox bars don't show the game world.
        var backing = new GameObject(BackingName) { layer = root.gameObject.layer };
        backing.transform.SetParent(root, false);
        var tex = Texture2D.whiteTexture;
        var backingRend = backing.AddComponent<SpriteRenderer>();
        backingRend.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);
        backingRend.color = ScreenColor;
        backing.transform.localPosition = new Vector3(
            mapBounds.center.x, mapBounds.center.y, 6f) + new Vector3(frameOffset.x, frameOffset.y, 0f);
        backing.transform.localScale = new Vector3(screenW * scale, screenH * scale, 1f);

        // Move the X button to the top-left corner of the tablet's screen.
        // (framePos is the screen's centre in the map's local space.)
        PlaceCloseButton(root, framePos, screenW * scale, screenH * scale);

        // The map already fills the whole camera view, so a tablet that contains it is bigger than the view.
        // Scale the whole map (frame included) down until the tablet fits, keeping it centred on the same spot.
        var cam = GetUiCamera();
        if (cam)
        {
            var viewH = cam.orthographicSize * 2f;
            var viewW = viewH * cam.aspect;
            var frameW = spriteSize.x * scale;
            var frameH = spriteSize.y * scale;
            var fit = Mathf.Min(viewW * TabletViewFraction / frameW, viewH * TabletViewFraction / frameH);

            var centreWorldBefore = root.TransformPoint(framePos);
            root.localScale *= fit;
            root.position += centreWorldBefore - root.TransformPoint(framePos);

            // Keep the dimming overlay full-screen: undo the shrink on it and add a little slack.
            var faded = root.Find("FadedBackground");
            if (faded)
            {
                faded.localScale *= 1f / fit * 1.1f;
                faded.position = new Vector3(cam.transform.position.x, cam.transform.position.y, faded.position.z);
            }

            if (LogRenderers) Info($"[MapTablet] view=({viewW:F2}, {viewH:F2}) frame=({frameW:F2}, {frameH:F2}) shrink={fit:F2}");
        }
    }

    private static void PlaceCloseButton(Transform root, Vector3 screenCentre, float screenW, float screenH)
    {
        var close = root.Find(CloseButtonName);
        if (!close)
        {
            if (LogRenderers) Info($"[MapTablet] could not find '{CloseButtonName}' under the map");
            return;
        }

        var inset = screenH * CloseButtonInset;

        // Local position inside the map root, so it stays correct when the whole map is scaled down afterwards.
        // Keeps the button's own local depth.
        close.localPosition = new Vector3(
            screenCentre.x - screenW / 2f + inset,
            screenCentre.y + screenH / 2f - inset,
            close.localPosition.z);
    }

    private static bool TryGetLocalBounds(Transform root, out Bounds bounds)
    {
        bounds = default;
        var found = false;

        // Anything wider/taller than the camera view is not "the map".
        var cam = GetUiCamera();
        var viewH = cam ? cam.orthographicSize * 2f : 6f;
        var viewW = cam ? viewH * cam.aspect : 10.7f;
        var maxW = viewW * MaxRendererViewFraction;
        var maxH = viewH * MaxRendererViewFraction;

        foreach (var rend in root.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (!rend || !rend.sprite) continue;
            if (rend.name == FrameName || rend.name == BackingName) continue;

            var wb = rend.bounds;

            if (LogRenderers)
                Info($"[MapTablet] {GetPath(rend.transform, root)} size=({wb.size.x:F2}, {wb.size.y:F2}) sprite={rend.sprite.name}");

            // Skip full-screen overlays / dimmers: they would make the tablet huge.
            if (wb.size.x > maxW || wb.size.y > maxH) continue;
            var min = root.InverseTransformPoint(wb.min);
            var max = root.InverseTransformPoint(wb.max);
            var b = new Bounds((min + max) / 2f, new Vector3(Mathf.Abs(max.x - min.x), Mathf.Abs(max.y - min.y), 0f));

            if (!found) { bounds = b; found = true; }
            else bounds.Encapsulate(b);
        }

        return found;
    }

    private static string GetPath(Transform t, Transform root)
    {
        var path = t.name;
        while (t.parent && t.parent != root)
        {
            t = t.parent;
            path = t.name + "/" + path;
        }
        return path;
    }

    private static Camera? GetUiCamera()
    {
        var hud = HudManager.Instance;
        return hud && hud.UICamera ? hud.UICamera : Camera.main;
    }
}
