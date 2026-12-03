using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

/// <summary>Panel pengaturan: volume musik dan efek suara + tombol Kembali. Dipakai di menu dan jeda.</summary>
public class SettingsPanel
{
    RectTransform root;
    float lastSample = -10f;

    public bool IsOpen { get { return root != null && root.gameObject.activeSelf; } }

    public static SettingsPanel Create(Transform parent, UnityAction onBack)
    {
        SettingsPanel sp = new SettingsPanel();
        RectTransform ov = UIFactory.CreateOverlay(parent, "SettingsOverlay", 0.6f);
        sp.root = ov;

        Image panel = UIFactory.AddImage(ov, "Panel", AssetLoader.GetSprite("ui_panel"), UIFactory.Center,
                                         Vector2.zero, new Vector2(720f, 520f), Image.Type.Sliced);
        panel.gameObject.AddComponent<UIPop>();
        Transform p = panel.transform;

        UIFactory.AddText(p, "Title", "PENGATURAN", 58, GameConfig.Gold, TextAnchor.MiddleCenter,
                          UIFactory.Center, new Vector2(0f, 185f), new Vector2(600f, 80f), true);
        UIFactory.AddImage(p, "Divider", AssetLoader.GetSprite("ui_divider"), UIFactory.Center,
                           new Vector2(0f, 135f), new Vector2(420f, 28f), Image.Type.Simple);

        // Musik
        UIFactory.AddImage(p, "IconMusic", AssetLoader.GetSprite("ui_icon_music"), UIFactory.Center,
                           new Vector2(-305f, 45f), new Vector2(48f, 48f), Image.Type.Simple);
        UIFactory.AddText(p, "LabelMusic", "MUSIK", 30, GameConfig.Ink, TextAnchor.MiddleLeft,
                          UIFactory.Center, new Vector2(-165f, 45f), new Vector2(215f, 50f), false);
        UIFactory.AddSlider(p, "SliderMusic", UIFactory.Center, new Vector2(150f, 45f), new Vector2(330f, 44f),
                            SaveData.MusicVolume, delegate(float v)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(v);
        });

        // Efek suara
        UIFactory.AddImage(p, "IconSfx", AssetLoader.GetSprite("ui_icon_sfx"), UIFactory.Center,
                           new Vector2(-305f, -45f), new Vector2(48f, 48f), Image.Type.Simple);
        UIFactory.AddText(p, "LabelSfx", "EFEK SUARA", 30, GameConfig.Ink, TextAnchor.MiddleLeft,
                          UIFactory.Center, new Vector2(-165f, -45f), new Vector2(215f, 50f), false);
        UIFactory.AddSlider(p, "SliderSfx", UIFactory.Center, new Vector2(150f, -45f), new Vector2(330f, 44f),
                            SaveData.SfxVolume, delegate(float v)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.SetSfxVolume(v);
            if (Time.unscaledTime - sp.lastSample > 0.2f)
            {
                sp.lastSample = Time.unscaledTime;
                AudioManager.Sfx("sfx_score", 1f);
            }
        });

        UnityAction back = onBack;
        UIFactory.AddButton(p, "BackButton", "KEMBALI", "ui_button_brown", UIFactory.Center,
                            new Vector2(0f, -165f), new Vector2(340f, 84f), 38, true, delegate
        {
            sp.Hide();
            if (back != null) back();
        });

        ov.gameObject.SetActive(false);
        return sp;
    }

    public void Show()
    {
        root.gameObject.SetActive(true);
        root.SetAsLastSibling();
    }

    public void Hide()
    {
        root.gameObject.SetActive(false);
    }
}
