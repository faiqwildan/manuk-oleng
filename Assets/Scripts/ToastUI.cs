using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Banner notifikasi yang meluncur dari kanan atas (achievement, info toko, dsb). Mendukung antrean.</summary>
public class ToastUI : MonoBehaviour
{
    class Item
    {
        public string head;
        public string body;
        public string icon;
        public string sound;
    }

    static readonly Vector2 Shown = new Vector2(-16f, -102f);
    static readonly Vector2 Hidden = new Vector2(520f, -102f);

    RectTransform panel;
    Text headText;
    Text bodyText;
    Image iconImg;
    Queue<Item> queue = new Queue<Item>();
    int state;
    float t;

    public static ToastUI Create(Transform canvasRoot)
    {
        Image bg = UIFactory.AddImage(canvasRoot, "Toast", AssetLoader.GetSprite("ui_score_plate"), UIFactory.TopRight,
                                      Hidden, new Vector2(460f, 96f), Image.Type.Sliced);
        ToastUI ui = bg.gameObject.AddComponent<ToastUI>();
        ui.panel = bg.rectTransform;
        ui.iconImg = UIFactory.AddImage(bg.transform, "Icon", null, UIFactory.Center, new Vector2(-180f, 0f), new Vector2(58f, 58f), Image.Type.Simple);
        ui.iconImg.preserveAspect = true;
        ui.headText = UIFactory.AddText(bg.transform, "Head", "", 21, GameConfig.Gold, TextAnchor.MiddleLeft,
                                        UIFactory.Center, new Vector2(35f, 21f), new Vector2(340f, 30f), false);
        ui.bodyText = UIFactory.AddText(bg.transform, "Body", "", 25, Color.white, TextAnchor.MiddleLeft,
                                        UIFactory.Center, new Vector2(35f, -14f), new Vector2(340f, 36f), false);
        return ui;
    }

    public void Show(string head, string body, string icon, string sound)
    {
        Item it = new Item();
        it.head = head;
        it.body = body;
        it.icon = icon;
        it.sound = sound;
        queue.Enqueue(it);
    }

    public void ShowAchievement(AchievementDef d)
    {
        Show("PRESTASI TERBUKA!", d.Title + "  +" + d.Reward + " koin", "ui_trophy", "sfx_achieve");
    }

    /// <summary>Periksa semua achievement dan tampilkan notifikasi untuk yang baru selesai.</summary>
    public void CheckAchievements()
    {
        List<AchievementDef> list = Achievements.CheckAll();
        for (int i = 0; i < list.Count; i++) ShowAchievement(list[i]);
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        if (state == 0)
        {
            if (queue.Count == 0) return;
            Item it = queue.Dequeue();
            headText.text = it.head;
            bodyText.text = it.body;
            iconImg.sprite = AssetLoader.GetSprite(it.icon);
            if (it.sound != null) AudioManager.Sfx(it.sound, 1f);
            state = 1;
            t = 0f;
            return;
        }

        t += dt;
        if (state == 1)
        {
            float k = Mathf.Clamp01(t / 0.35f) - 1f;
            float e = 1f + 1.9f * k * k * k + 0.9f * k * k;
            panel.anchoredPosition = Hidden + (Shown - Hidden) * e;
            if (t >= 0.35f) { state = 2; t = 0f; }
        }
        else if (state == 2)
        {
            if (t >= 2.6f) { state = 3; t = 0f; }
        }
        else
        {
            float k2 = Mathf.Clamp01(t / 0.3f);
            panel.anchoredPosition = Shown + (Hidden - Shown) * (k2 * k2);
            if (t >= 0.3f) { state = 0; panel.anchoredPosition = Hidden; }
        }
    }
}
