using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

/// <summary>Pembantu untuk membangun UI (Canvas, teks, gambar, tombol, slider) lewat kode.</summary>
public static class UIFactory
{
    public static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    public static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
    public static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    public static readonly Vector2 TopRight = new Vector2(1f, 1f);
    public static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);

    public static Canvas CreateCanvas(string name, int sortingOrder)
    {
        GameObject go = new GameObject(name);
        Canvas c = go.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = sortingOrder;
        CanvasScaler cs = go.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1280f, 720f);
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        cs.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return c;
    }

    public static void EnsureEventSystem()
    {
        if (EventSystem.current != null) return;
        if (UnityEngine.Object.FindObjectOfType<EventSystem>() != null) return;
        GameObject go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<StandaloneInputModule>();
    }

    public static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    /// <summary>Anchor = pivot = titik yang diberikan; pos dan size dalam satuan referensi 1280x720.</summary>
    public static void Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    public static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    public static Image AddImage(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector2 pos, Vector2 size, Image.Type type)
    {
        RectTransform rt = NewRect(name, parent);
        Place(rt, anchor, pos, size);
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.type = type;
        img.raycastTarget = false;
        return img;
    }

    public static Text AddText(Transform parent, string name, string content, int fontSize, Color color,
                               TextAnchor align, Vector2 anchor, Vector2 pos, Vector2 box, bool outline)
    {
        RectTransform rt = NewRect(name, parent);
        Place(rt, anchor, pos, box);
        Text t = rt.gameObject.AddComponent<Text>();
        t.font = AssetLoader.GetFont();
        t.text = content;
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = align;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        if (outline)
        {
            Outline o = rt.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.2f, 0.1f, 0.04f, 1f);
            o.effectDistance = new Vector2(Mathf.Max(2f, fontSize * 0.055f), -Mathf.Max(2f, fontSize * 0.055f));
        }
        return t;
    }

    public static Button AddButton(Transform parent, string name, string label, string spriteName, Vector2 anchor,
                                   Vector2 pos, Vector2 size, int fontSize, bool sliced, UnityAction onClick)
    {
        Image img = AddImage(parent, name, AssetLoader.GetSprite(spriteName), anchor, pos, size,
                             sliced ? Image.Type.Sliced : Image.Type.Simple);
        img.raycastTarget = true;
        Button b = img.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.transition = Selectable.Transition.ColorTint;
        ColorBlock cb = b.colors;
        cb.normalColor = new Color(0.93f, 0.93f, 0.93f, 1f);
        cb.highlightedColor = Color.white;
        cb.pressedColor = new Color(0.7f, 0.7f, 0.7f, 1f);
        cb.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.6f);
        cb.colorMultiplier = 1f;
        cb.fadeDuration = 0.06f;
        b.colors = cb;
        Navigation nav = new Navigation();
        nav.mode = Navigation.Mode.None;
        b.navigation = nav;

        UnityAction handler = onClick;
        b.onClick.AddListener(delegate
        {
            AudioManager.Sfx("sfx_click", 1f);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            if (handler != null) handler();
        });
        img.gameObject.AddComponent<UIButtonFx>();

        if (!string.IsNullOrEmpty(label))
        {
            Text t = AddText(img.transform, "Label", label, fontSize, Color.white, TextAnchor.MiddleCenter,
                             Center, Vector2.zero, size, true);
            Stretch(t.rectTransform);
        }
        return b;
    }

    public static Slider AddSlider(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size,
                                   float value, UnityAction<float> onChanged)
    {
        RectTransform root = NewRect(name, parent);
        Place(root, anchor, pos, size);
        Slider s = root.gameObject.AddComponent<Slider>();

        Image bg = AddImage(root, "Background", AssetLoader.GetSprite("ui_slider_bg"), Center, Vector2.zero, size, Image.Type.Sliced);
        bg.raycastTarget = true;
        Stretch(bg.rectTransform);

        RectTransform fillArea = NewRect("Fill Area", root);
        fillArea.anchorMin = Vector2.zero;
        fillArea.anchorMax = Vector2.one;
        fillArea.offsetMin = new Vector2(6f, 6f);
        fillArea.offsetMax = new Vector2(-6f, -6f);
        Image fill = AddImage(fillArea, "Fill", AssetLoader.GetSprite("ui_slider_fill"), Center, Vector2.zero, Vector2.zero, Image.Type.Sliced);
        Stretch(fill.rectTransform);

        RectTransform handleArea = NewRect("Handle Slide Area", root);
        handleArea.anchorMin = Vector2.zero;
        handleArea.anchorMax = Vector2.one;
        handleArea.offsetMin = new Vector2(24f, 0f);
        handleArea.offsetMax = new Vector2(-24f, 0f);
        Image handle = AddImage(handleArea, "Handle", AssetLoader.GetSprite("ui_slider_handle"), Center, Vector2.zero, new Vector2(56f, 56f), Image.Type.Simple);
        handle.raycastTarget = true;
        handle.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        handle.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        handle.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        handle.rectTransform.anchoredPosition = Vector2.zero;
        handle.rectTransform.sizeDelta = new Vector2(56f, 56f);

        Navigation nav = new Navigation();
        nav.mode = Navigation.Mode.None;
        s.navigation = nav;
        s.fillRect = fill.rectTransform;
        s.handleRect = handle.rectTransform;
        s.targetGraphic = handle;
        s.direction = Slider.Direction.LeftToRight;
        s.minValue = 0f;
        s.maxValue = 1f;
        s.wholeNumbers = false;
        s.value = value;
        if (onChanged != null) s.onValueChanged.AddListener(onChanged);
        return s;
    }

    /// <summary>Lapisan gelap layar penuh (memblokir klik ke belakangnya). Anak-anaknya tampil di atasnya.</summary>
    public static RectTransform CreateOverlay(Transform parent, string name, float dim)
    {
        RectTransform rt = NewRect(name, parent);
        Stretch(rt);
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(0.05f, 0.02f, 0f, dim);
        img.raycastTarget = true;
        return rt;
    }
}
