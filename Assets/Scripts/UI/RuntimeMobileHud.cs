using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Restores essential touch controls when an older level scene has not yet been
/// rebaked. Existing authored controls are always preferred and left untouched.
/// </summary>
public static class RuntimeMobileHud
{
    public static void Ensure()
    {
        var canvas = FindCanvas();
        if (canvas == null) return;
        var safe = canvas.transform.Find("SafeArea") ?? canvas.transform;

        if (Object.FindFirstObjectByType<MobileJoystick>(FindObjectsInactive.Include) == null)
            CreateControls(safe);
        if (Object.FindFirstObjectByType<PlayerHealthBar>(FindObjectsInactive.Include) == null)
            CreateHealthBar(safe);
    }

    static Canvas FindCanvas()
    {
        var hud = GameObject.Find("GameHUD");
        if (hud != null && hud.TryGetComponent<Canvas>(out var existing)) return existing;
        return Object.FindFirstObjectByType<Canvas>(FindObjectsInactive.Include);
    }

    static void CreateControls(Transform parent)
    {
        var root = NewRect("Mobile Controls", parent);
        Stretch(root);

        var stick = NewImage("Movement Stick", root, new Color(.04f, .12f, .14f, .72f));
        Place(stick.rectTransform, Vector2.zero, new Vector2(155, 155), new Vector2(270, 270));
        var joystick = stick.gameObject.AddComponent<MobileJoystick>();
        joystick.maxDragDistance = 88f;

        var knob = NewImage("Stick knob", stick.transform, new Color(.95f, .62f, .35f, .96f));
        knob.raycastTarget = false;
        knob.rectTransform.anchorMin = knob.rectTransform.anchorMax = new Vector2(.5f, .5f);
        knob.rectTransform.pivot = new Vector2(.5f, .5f);
        knob.rectTransform.sizeDelta = new Vector2(112, 112);
        joystick.knob = knob.rectTransform;

        var jump = NewButton("Jump Button", root, "JUMP", new Vector2(-155, 160), new Vector2(190, 190), new Color(.88f, .48f, .22f, .92f));
        jump.AddComponent<MobileControlButton>().jumpButton = true;
        var fire = NewButton("Fire Button", root, "FIRE", new Vector2(-370, 125), new Vector2(165, 165), new Color(.68f, .25f, .25f, .90f));
        fire.AddComponent<MobileControlButton>().jumpButton = false;
    }

    static void CreateHealthBar(Transform parent)
    {
        var root = NewRect("Player Health", parent);
        Place(root, new Vector2(0, 1), new Vector2(80, -285), new Vector2(520, 62));
        var background = NewImage("Background", root, new Color(.03f, .06f, .08f, .88f));
        Stretch(background.rectTransform);

        var fill = NewImage("Fill", root, new Color(.88f, .22f, .28f, 1f));
        fill.raycastTarget = false;
        fill.rectTransform.anchorMin = new Vector2(0, 0);
        fill.rectTransform.anchorMax = new Vector2(1, 1);
        fill.rectTransform.pivot = new Vector2(0, .5f);
        fill.rectTransform.offsetMin = new Vector2(8, 8);
        fill.rectTransform.offsetMax = new Vector2(-8, -8);

        var labelObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        labelObject.transform.SetParent(root, false);
        var label = labelObject.GetComponent<Text>();
        label.text = "HP 3 / 3";
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 32;
        label.fontStyle = FontStyle.Bold;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.raycastTarget = false;
        Stretch(label.rectTransform);

        var healthBar = root.gameObject.AddComponent<PlayerHealthBar>();
        healthBar.fill = fill.rectTransform;
        healthBar.label = label;
    }

    static GameObject NewButton(string name, Transform parent, string text, Vector2 position, Vector2 size, Color color)
    {
        var image = NewImage(name, parent, color);
        Place(image.rectTransform, new Vector2(1, 0), position, size);
        var labelObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        labelObject.transform.SetParent(image.transform, false);
        var label = labelObject.GetComponent<Text>();
        label.text = text;
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 34;
        label.fontStyle = FontStyle.Bold;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.raycastTarget = false;
        Stretch(label.rectTransform);
        return image.gameObject;
    }

    static RectTransform NewRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    static Image NewImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        var image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = true;
        return image;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}
