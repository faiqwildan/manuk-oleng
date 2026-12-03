using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

/// <summary>Dasar panel modal layar penuh (dimmer + panel bergaya batik + judul + tombol kembali).</summary>
public abstract class ModalPanel
{
    protected RectTransform root;
    protected Transform panel;
    protected UnityAction onClose;
    protected ToastUI toastRef;

    public bool IsOpen { get { return root != null && root.gameObject.activeSelf; } }

    protected void BuildFrame(Transform parent, string name, Vector2 size, string title, int titleSize, float titleY)
    {
        root = UIFactory.CreateOverlay(parent, name, 0.6f);
        Image p = UIFactory.AddImage(root, "Panel", AssetLoader.GetSprite("ui_panel"), UIFactory.Center,
                                     Vector2.zero, size, Image.Type.Sliced);
        p.gameObject.AddComponent<UIPop>();
        panel = p.transform;
        UIFactory.AddText(panel, "Title", title, titleSize, GameConfig.Gold, TextAnchor.MiddleCenter,
                          UIFactory.Center, new Vector2(0f, titleY), new Vector2(size.x - 420f, 80f), true);
    }

    protected void AddCloseButton(float y, Vector2 size)
    {
        UIFactory.AddButton(panel, "CloseButton", "KEMBALI", "ui_button_brown", UIFactory.Center,
                            new Vector2(0f, y), size, 32, true, delegate { Hide(); });
    }

    public void Show()
    {
        Refresh();
        root.gameObject.SetActive(true);
        root.SetAsLastSibling();
        if (toastRef != null) toastRef.transform.SetAsLastSibling();
    }

    public void Hide()
    {
        root.gameObject.SetActive(false);
        if (onClose != null) onClose();
    }

    protected abstract void Refresh();
}

/// <summary>Toko & pemilihan karakter: beli skin dengan koin, lalu pakai kapan saja.</summary>
public class ShopPanel : ModalPanel
{
    Text coinText;
    Text[] labels = new Text[GameConfig.SkinCount];
    Image[] btnImgs = new Image[GameConfig.SkinCount];
    Image[] previews = new Image[GameConfig.SkinCount];
    Image[] locks = new Image[GameConfig.SkinCount];
    ToastUI toast;
    UnityAction onSkinChanged;

    public static ShopPanel Create(Transform parent, ToastUI toast, UnityAction onSkinChanged, UnityAction onClose)
    {
        ShopPanel sp = new ShopPanel();
        sp.toast = toast;
        sp.toastRef = toast;
        sp.onSkinChanged = onSkinChanged;
        sp.onClose = onClose;
        sp.BuildFrame(parent, "ShopOverlay", new Vector2(1120f, 680f), "TOKO & KARAKTER", 48, 282f);

        Image plate = UIFactory.AddImage(sp.panel, "CoinPlate", AssetLoader.GetSprite("ui_score_plate"), UIFactory.Center,
                                         new Vector2(405f, 282f), new Vector2(210f, 56f), Image.Type.Sliced);
        UIFactory.AddImage(plate.transform, "CoinIcon", AssetLoader.GetSprite("ui_coin"), UIFactory.Center,
                           new Vector2(-72f, 0f), new Vector2(40f, 40f), Image.Type.Simple);
        sp.coinText = UIFactory.AddText(plate.transform, "CoinText", "0", 30, GameConfig.Gold, TextAnchor.MiddleCenter,
                                        UIFactory.Center, new Vector2(18f, 0f), new Vector2(120f, 50f), false);

        for (int i = 0; i < GameConfig.SkinCount; i++) sp.BuildCard(i);
        sp.AddCloseButton(-290f, new Vector2(280f, 58f));
        sp.root.gameObject.SetActive(false);
        return sp;
    }

    void BuildCard(int i)
    {
        SkinInfo s = SkinCatalog.All[i];
        Vector2 pos = new Vector2(-360f + (i % 3) * 360f, 105f - (i / 3) * 235f);
        Image card = UIFactory.AddImage(panel, "Card" + i, AssetLoader.GetSprite("ui_panel"), UIFactory.Center, pos,
                                        new Vector2(335f, 215f), Image.Type.Sliced);
        card.color = new Color(0.95f, 0.85f, 0.66f, 1f);

        previews[i] = UIFactory.AddImage(card.transform, "Preview", SkinCatalog.Frame(i, 1), UIFactory.Center,
                                         new Vector2(-105f, 24f), new Vector2(108f, 108f), Image.Type.Simple);
        previews[i].preserveAspect = true;
        locks[i] = UIFactory.AddImage(card.transform, "Lock", AssetLoader.GetSprite("ui_lock"), UIFactory.Center,
                                      new Vector2(-105f, 24f), new Vector2(44f, 44f), Image.Type.Simple);
        UIFactory.AddText(card.transform, "Name", s.Name, 23, GameConfig.Ink, TextAnchor.MiddleLeft,
                          UIFactory.Center, new Vector2(58f, 62f), new Vector2(180f, 34f), false);
        UIFactory.AddText(card.transform, "Desc", s.Description, 16, new Color(0.45f, 0.27f, 0.12f, 1f), TextAnchor.UpperLeft,
                          UIFactory.Center, new Vector2(58f, 14f), new Vector2(172f, 60f), false);

        int idx = i;
        Button b = UIFactory.AddButton(card.transform, "Btn", "...", "ui_button_green", UIFactory.Center,
                                       new Vector2(0f, -66f), new Vector2(280f, 58f), 24, true, delegate { OnCard(idx); });
        btnImgs[i] = (Image)b.targetGraphic;
        labels[i] = b.GetComponentInChildren<Text>();
    }

    void OnCard(int idx)
    {
        SkinInfo s = SkinCatalog.All[idx];
        if (SaveData.IsSkinOwned(idx))
        {
            if (SaveData.SelectedSkin != idx)
            {
                SaveData.SelectedSkin = idx;
                SaveData.Flush();
                if (onSkinChanged != null) onSkinChanged();
            }
            Refresh();
            return;
        }
        if (SaveData.TrySpend(s.Price))
        {
            SaveData.UnlockSkin(idx);
            SaveData.SelectedSkin = idx;
            SaveData.Flush();
            AudioManager.Sfx("sfx_buy", 1f);
            if (toast != null)
            {
                toast.Show("SKIN TERBUKA!", s.Name + " siap dipakai", "ui_coin", null);
                toast.CheckAchievements();
            }
            if (onSkinChanged != null) onSkinChanged();
            Refresh();
        }
        else
        {
            AudioManager.Sfx("sfx_error", 1f);
            if (toast != null) toast.Show("KOIN BELUM CUKUP", "Butuh " + (s.Price - SaveData.Coins) + " koin lagi", "ui_lock", null);
        }
    }

    protected override void Refresh()
    {
        coinText.text = SaveData.Coins.ToString();
        int sel = SaveData.SelectedSkin;
        for (int i = 0; i < GameConfig.SkinCount; i++)
        {
            SkinInfo s = SkinCatalog.All[i];
            bool owned = SaveData.IsSkinOwned(i);
            locks[i].gameObject.SetActive(!owned);
            previews[i].color = owned ? Color.white : new Color(0.22f, 0.22f, 0.22f, 1f);
            if (!owned)
            {
                btnImgs[i].sprite = AssetLoader.GetSprite("ui_button_green");
                labels[i].text = "BELI  " + s.Price;
                labels[i].color = SaveData.Coins >= s.Price ? Color.white : new Color(1f, 0.75f, 0.7f, 1f);
            }
            else if (i == sel)
            {
                btnImgs[i].sprite = AssetLoader.GetSprite("ui_button_brown");
                labels[i].text = "DIPAKAI";
                labels[i].color = GameConfig.Gold;
            }
            else
            {
                btnImgs[i].sprite = AssetLoader.GetSprite("ui_button_brown");
                labels[i].text = "PAKAI";
                labels[i].color = Color.white;
            }
        }
    }
}

/// <summary>Daftar achievement beserta progres dan hadiah koin.</summary>
public class AchievementsPanel : ModalPanel
{
    class Card
    {
        public Image bg;
        public Image icon;
        public Text title;
        public Text progress;
        public RectTransform fill;
    }

    Card[] cards = new Card[Achievements.All.Length];
    Text summary;

    public static AchievementsPanel Create(Transform parent, ToastUI toast, UnityAction onClose)
    {
        AchievementsPanel ap = new AchievementsPanel();
        ap.toastRef = toast;
        ap.onClose = onClose;
        ap.BuildFrame(parent, "AchievementsOverlay", new Vector2(1120f, 680f), "PRESTASI", 52, 282f);
        ap.summary = UIFactory.AddText(ap.panel, "Summary", "", 28, GameConfig.Ink, TextAnchor.MiddleCenter,
                                       UIFactory.Center, new Vector2(400f, 282f), new Vector2(300f, 44f), false);
        for (int i = 0; i < Achievements.All.Length; i++) ap.BuildCard(i);
        ap.AddCloseButton(-290f, new Vector2(280f, 58f));
        ap.root.gameObject.SetActive(false);
        return ap;
    }

    void BuildCard(int i)
    {
        AchievementDef d = Achievements.All[i];
        Card c = new Card();
        Vector2 pos = new Vector2(-270f + (i % 2) * 540f, 178f - (i / 2) * 94f);
        c.bg = UIFactory.AddImage(panel, "Ach" + i, AssetLoader.GetSprite("ui_score_plate"), UIFactory.Center, pos,
                                  new Vector2(520f, 88f), Image.Type.Sliced);
        Transform t = c.bg.transform;
        c.icon = UIFactory.AddImage(t, "Icon", AssetLoader.GetSprite("ui_trophy"), UIFactory.Center,
                                    new Vector2(-218f, 0f), new Vector2(54f, 54f), Image.Type.Simple);
        c.title = UIFactory.AddText(t, "Title", d.Title, 24, GameConfig.Gold, TextAnchor.MiddleLeft,
                                    UIFactory.Center, new Vector2(-30f, 24f), new Vector2(300f, 30f), false);
        UIFactory.AddText(t, "Desc", d.Description, 17, GameConfig.Cream, TextAnchor.MiddleLeft,
                          UIFactory.Center, new Vector2(-30f, 2f), new Vector2(300f, 24f), false);

        Image barBg = UIFactory.AddImage(t, "BarBg", AssetLoader.GetSprite("ui_slider_bg"), UIFactory.Center,
                                         new Vector2(-55f, -24f), new Vector2(250f, 14f), Image.Type.Sliced);
        RectTransform fr = UIFactory.NewRect("Fill", barBg.transform);
        fr.anchorMin = Vector2.zero;
        fr.anchorMax = Vector2.one;
        fr.pivot = new Vector2(0f, 0.5f);
        fr.offsetMin = new Vector2(2f, 2f);
        fr.offsetMax = new Vector2(-2f, -2f);
        Image fi = fr.gameObject.AddComponent<Image>();
        fi.sprite = AssetLoader.GetSprite("ui_slider_fill");
        fi.type = Image.Type.Sliced;
        fi.raycastTarget = false;
        c.fill = fr;

        c.progress = UIFactory.AddText(t, "Progress", "0/0", 17, GameConfig.Cream, TextAnchor.MiddleCenter,
                                       UIFactory.Center, new Vector2(100f, -24f), new Vector2(90f, 22f), false);
        UIFactory.AddImage(t, "Coin", AssetLoader.GetSprite("ui_coin"), UIFactory.Center,
                           new Vector2(160f, 18f), new Vector2(28f, 28f), Image.Type.Simple);
        UIFactory.AddText(t, "Reward", "+" + d.Reward, 26, GameConfig.Gold, TextAnchor.MiddleLeft,
                          UIFactory.Center, new Vector2(206f, 18f), new Vector2(70f, 32f), false);
        cards[i] = c;
    }

    protected override void Refresh()
    {
        for (int i = 0; i < Achievements.All.Length; i++)
        {
            AchievementDef d = Achievements.All[i];
            Card c = cards[i];
            bool done = Achievements.IsDone(d);
            int prog = Achievements.Progress(d);
            float f = Mathf.Clamp01((float)prog / d.Target);
            c.bg.color = done ? new Color(0.55f, 1f, 0.55f, 1f) : Color.white;
            c.icon.color = done ? Color.white : new Color(0.4f, 0.4f, 0.4f, 1f);
            c.title.color = done ? new Color(0.7f, 1f, 0.6f, 1f) : GameConfig.Gold;
            c.progress.text = done ? "SELESAI" : (prog + "/" + d.Target);
            c.fill.gameObject.SetActive(f > 0.04f);
            c.fill.anchorMax = new Vector2(f, 1f);
            c.fill.offsetMax = new Vector2(-2f, -2f);
        }
        summary.text = "SELESAI: " + Achievements.DoneCount + " / " + Achievements.All.Length;
    }
}

/// <summary>Halaman statistik pemain (data dari PlayerPrefs).</summary>
public class StatsPanel : ModalPanel
{
    string[] labelNames =
    {
        "SKOR TERTINGGI", "TOTAL PERMAINAN", "RINTANGAN DILEWATI", "KOIN DIKUMPULKAN",
        "SKIN TERBUKA", "PRESTASI SELESAI", "POWER-UP DIAMBIL"
    };
    Text[] values = new Text[7];

    public static StatsPanel Create(Transform parent, UnityAction onClose)
    {
        StatsPanel sp = new StatsPanel();
        sp.onClose = onClose;
        sp.BuildFrame(parent, "StatsOverlay", new Vector2(760f, 640f), "STATISTIK", 54, 262f);
        for (int i = 0; i < sp.labelNames.Length; i++)
        {
            float y = 165f - i * 58f;
            Image stripe = UIFactory.AddImage(sp.panel, "Row" + i, null, UIFactory.Center, new Vector2(0f, y), new Vector2(640f, 48f), Image.Type.Simple);
            stripe.color = (i % 2 == 0) ? new Color(0.29f, 0.16f, 0.07f, 0.13f) : new Color(0.29f, 0.16f, 0.07f, 0.04f);
            UIFactory.AddText(sp.panel, "Label" + i, sp.labelNames[i], 25, GameConfig.Ink, TextAnchor.MiddleLeft,
                              UIFactory.Center, new Vector2(-105f, y), new Vector2(400f, 44f), false);
            sp.values[i] = UIFactory.AddText(sp.panel, "Value" + i, "0", 30, new Color(0.7f, 0.42f, 0.05f, 1f), TextAnchor.MiddleRight,
                                             UIFactory.Center, new Vector2(205f, y), new Vector2(200f, 44f), false);
        }
        sp.AddCloseButton(-262f, new Vector2(260f, 58f));
        sp.root.gameObject.SetActive(false);
        return sp;
    }

    protected override void Refresh()
    {
        values[0].text = SaveData.BestScore.ToString();
        values[1].text = SaveData.TotalGames.ToString();
        values[2].text = SaveData.TotalPipes.ToString();
        values[3].text = SaveData.TotalCoinsCollected.ToString();
        values[4].text = SaveData.SkinsUnlocked + " / " + GameConfig.SkinCount;
        values[5].text = Achievements.DoneCount + " / " + Achievements.All.Length;
        values[6].text = SaveData.TotalPowerUps.ToString();
    }
}
