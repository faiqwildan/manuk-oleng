using UnityEngine;
using UnityEngine.UI;

/// <summary>Scene MainMenu: logo, burung (skin terpilih), tombol Mulai / Toko / Prestasi / Statistik / Pengaturan / Keluar.</summary>
public class MenuController : MonoBehaviour
{
    SettingsPanel settings;
    ShopPanel shop;
    AchievementsPanel achievements;
    StatsPanel stats;
    ToastUI toast;
    ScreenFader fader;
    BirdController bird;
    Text coinText;
    Text bestText;

    public void Build()
    {
        Camera cam = Camera.main;
        ScrollingLayer.WorldSpeed = 1.8f;
        PipePair.Speed = 0f;
        Pickup.MagnetOn = false;
        WorldBuilder.Build(cam, 0);
        bird = BirdController.Create(new Vector3(-4.6f, -0.2f, 0f), 2.4f);

        UIFactory.EnsureEventSystem();
        Canvas canvas = UIFactory.CreateCanvas("MenuCanvas", 10);
        Transform root = canvas.transform;

        Image logo = UIFactory.AddImage(root, "Logo", AssetLoader.GetSprite("ui_logo"), UIFactory.TopCenter,
                                        new Vector2(0f, -14f), new Vector2(720f, 245f), Image.Type.Simple);
        Slide(logo.gameObject, new Vector2(0f, 320f), 0.1f);

        Vector2 wide = new Vector2(380f, 84f);
        Vector2 half = new Vector2(183f, 68f);
        Slide(UIFactory.AddButton(root, "BtnMulai", "MULAI", "ui_button_green", UIFactory.Center,
                                  new Vector2(270f, 55f), wide, 44, true, StartGame).gameObject, new Vector2(560f, 0f), 0.25f);
        Slide(UIFactory.AddButton(root, "BtnToko", "TOKO & KARAKTER", "ui_button_red", UIFactory.Center,
                                  new Vector2(270f, -35f), new Vector2(380f, 70f), 30, true, OpenShop).gameObject, new Vector2(560f, 0f), 0.33f);
        Slide(UIFactory.AddButton(root, "BtnPrestasi", "PRESTASI", "ui_button_brown", UIFactory.Center,
                                  new Vector2(171.5f, -115f), half, 27, true, OpenAchievements).gameObject, new Vector2(560f, 0f), 0.41f);
        Slide(UIFactory.AddButton(root, "BtnStatistik", "STATISTIK", "ui_button_brown", UIFactory.Center,
                                  new Vector2(368.5f, -115f), half, 27, true, OpenStats).gameObject, new Vector2(560f, 0f), 0.47f);
        Slide(UIFactory.AddButton(root, "BtnPengaturan", "PENGATURAN", "ui_button_brown", UIFactory.Center,
                                  new Vector2(171.5f, -195f), half, 24, true, OpenSettings).gameObject, new Vector2(560f, 0f), 0.53f);
        Slide(UIFactory.AddButton(root, "BtnKeluar", "KELUAR", "ui_button_red", UIFactory.Center,
                                  new Vector2(368.5f, -195f), half, 27, true, QuitGame).gameObject, new Vector2(560f, 0f), 0.59f);

        // papan koin (kanan atas)
        Image badge = UIFactory.AddImage(root, "CoinBadge", AssetLoader.GetSprite("ui_score_plate"), UIFactory.TopRight,
                                         new Vector2(-20f, -16f), new Vector2(230f, 60f), Image.Type.Sliced);
        UIFactory.AddImage(badge.transform, "Icon", AssetLoader.GetSprite("ui_coin"), UIFactory.Center,
                           new Vector2(-78f, 0f), new Vector2(40f, 40f), Image.Type.Simple);
        coinText = UIFactory.AddText(badge.transform, "CoinText", "0", 30, GameConfig.Gold, TextAnchor.MiddleCenter,
                                     UIFactory.Center, new Vector2(18f, 0f), new Vector2(130f, 50f), false);
        Slide(badge.gameObject, new Vector2(300f, 0f), 0.2f);

        Image plate = UIFactory.AddImage(root, "BestPlate", AssetLoader.GetSprite("ui_score_plate"), UIFactory.BottomCenter,
                                         new Vector2(0f, 30f), new Vector2(440f, 72f), Image.Type.Sliced);
        bestText = UIFactory.AddText(plate.transform, "BestText", "", 32, GameConfig.Gold,
                                     TextAnchor.MiddleCenter, UIFactory.Center, Vector2.zero, new Vector2(440f, 72f), false);
        UIFactory.AddText(root, "Hint", "SPASI / Klik Mouse = Terbang     P / ESC = Jeda", 22, GameConfig.Cream,
                          TextAnchor.MiddleCenter, UIFactory.BottomCenter, new Vector2(0f, 4f), new Vector2(900f, 26f), true);

        toast = ToastUI.Create(root);
        settings = SettingsPanel.Create(root, null);
        shop = ShopPanel.Create(root, toast, OnSkinChanged, RefreshHud);
        achievements = AchievementsPanel.Create(root, toast, RefreshHud);
        stats = StatsPanel.Create(root, null);
        toast.transform.SetAsLastSibling();

        fader = ScreenFader.Create();
        AudioManager.Ensure().PlayMusic("bgm_menu");
        AudioManager.Instance.SetMusicPitch(1f);
        toast.CheckAchievements();      // jaga-jaga: achievement yang belum tercatat
        RefreshHud();
    }

    static void Slide(GameObject go, Vector2 offset, float delay)
    {
        UISlideIn s = go.AddComponent<UISlideIn>();
        s.offset = offset;
        s.delay = delay;
        s.enabled = false;      // OnEnable dipanggil ulang agar offset & delay terbaca
        s.enabled = true;
    }

    void RefreshHud()
    {
        coinText.text = SaveData.Coins.ToString();
        bestText.text = "SKOR TERBAIK: " + SaveData.BestScore;
    }

    void OnSkinChanged() { bird.SetSkin(SaveData.SelectedSkin); }

    void StartGame() { SaveData.Flush(); fader.LoadScene(GameConfig.SceneGame); }
    void OpenShop() { shop.Show(); }
    void OpenAchievements() { achievements.Show(); }
    void OpenStats() { stats.Show(); }
    void OpenSettings() { settings.Show(); }

    void QuitGame()
    {
        SaveData.Flush();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (settings.IsOpen) settings.Hide();
        else if (shop.IsOpen) shop.Hide();
        else if (achievements.IsOpen) achievements.Hide();
        else if (stats.IsOpen) stats.Hide();
    }
}
