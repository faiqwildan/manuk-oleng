using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Scene Gameplay: state permainan, spawn tiang/koin/power-up, skor, kesulitan, latar dinamis,
/// achievement, statistik, pause, dan Game Over.
/// </summary>
public class GameController : MonoBehaviour
{
    enum State { Ready, Playing, Dying, Over }

    class Slot
    {
        public GameObject root;
        public RectTransform fill;

        public void Set(bool on, float frac)
        {
            if (root.activeSelf != on) root.SetActive(on);
            if (!on) return;
            frac = Mathf.Clamp01(frac);
            fill.gameObject.SetActive(frac > 0.04f);
            fill.anchorMax = new Vector2(frac, 1f);
            fill.offsetMax = new Vector2(-2f, -2f);
        }
    }

    static readonly string[] PhaseMessages = { "", "SIANG HARI", "SENJA", "MALAM TIBA" };

    State state = State.Ready;
    bool paused;
    bool leaving;

    Camera cam;
    BirdController bird;
    DayNight dayNight;
    List<PipePair> pipes = new List<PipePair>();
    List<Pickup> pickups = new List<Pickup>();
    ScreenFader fader;

    int score;
    int startBest;
    bool newBest;
    int runCoins;
    int phase;
    float distSinceSpawn;
    float lastGapCenter = 0.6f;
    bool havePending;
    float pendCenter;
    float pendGap;
    int pipesSinceBoost;
    float dyingTimer;
    float overTimer;
    float popT;
    float magnetTimer;
    float slowTimer;
    float slowSmooth = 1f;
    float msgTimer;

    // UI
    Text scoreText;
    Text bestText;
    Text coinText;
    Text msgText;
    GameObject hintPanel;
    RectTransform pauseRoot;
    RectTransform overRoot;
    Image flash;
    Image slowOverlay;
    SettingsPanel settings;
    ToastUI toast;
    Slot shieldSlot;
    Slot magnetSlot;
    Slot slowSlot;
    Text overScore;
    Text overBest;
    Text overNew;
    Text overCoins;

    // ------------------------------------------------------------ setup
    public void Build()
    {
        cam = Camera.main;
        startBest = SaveData.BestScore;
        ScrollingLayer.WorldSpeed = GameConfig.SpeedStart;
        PipePair.Speed = GameConfig.SpeedStart;
        Pickup.MagnetOn = false;

        dayNight = WorldBuilder.Build(cam, 0);
        bird = BirdController.Create(new Vector3(GameConfig.BirdX, 0.5f, 0f), 1f);
        Pickup.MagnetTarget = bird.transform;

        UIFactory.EnsureEventSystem();
        BuildUI();
        fader = ScreenFader.Create();
        AudioManager.Ensure().PlayMusic("bgm_game");
        AudioManager.Instance.SetMusicPitch(1f);
    }

    Slot MakeSlot(Transform parent, string icon, Vector2 pos)
    {
        RectTransform r = UIFactory.NewRect("Slot_" + icon, parent);
        UIFactory.Place(r, UIFactory.TopLeft, pos, new Vector2(58f, 74f));
        UIFactory.AddImage(r, "Icon", AssetLoader.GetSprite(icon), UIFactory.TopLeft, Vector2.zero, new Vector2(58f, 58f), Image.Type.Simple);
        Image bg = UIFactory.AddImage(r, "BarBg", AssetLoader.GetSprite("ui_slider_bg"), UIFactory.TopLeft,
                                      new Vector2(0f, -62f), new Vector2(58f, 12f), Image.Type.Sliced);
        RectTransform fr = UIFactory.NewRect("BarFill", bg.transform);
        fr.anchorMin = Vector2.zero;
        fr.anchorMax = Vector2.one;
        fr.pivot = new Vector2(0f, 0.5f);
        fr.offsetMin = new Vector2(2f, 2f);
        fr.offsetMax = new Vector2(-2f, -2f);
        Image fi = fr.gameObject.AddComponent<Image>();
        fi.sprite = AssetLoader.GetSprite("ui_slider_fill");
        fi.type = Image.Type.Sliced;
        fi.raycastTarget = false;
        Slot s = new Slot();
        s.root = r.gameObject;
        s.fill = fr;
        r.gameObject.SetActive(false);
        return s;
    }

    void BuildUI()
    {
        Canvas canvas = UIFactory.CreateCanvas("GameCanvas", 10);
        Transform root = canvas.transform;

        // lapisan biru tipis saat slow-motion (paling bawah)
        slowOverlay = UIFactory.AddImage(root, "SlowOverlay", null, UIFactory.Center, Vector2.zero, Vector2.zero, Image.Type.Simple);
        UIFactory.Stretch(slowOverlay.rectTransform);
        slowOverlay.color = new Color(0.35f, 0.45f, 1f, 0f);

        // HUD: skor (tengah atas), skor terbaik + koin (kiri atas), tombol jeda (kanan atas)
        Image plate = UIFactory.AddImage(root, "ScorePlate", AssetLoader.GetSprite("ui_score_plate"), UIFactory.TopCenter,
                                         new Vector2(0f, -14f), new Vector2(240f, 92f), Image.Type.Sliced);
        scoreText = UIFactory.AddText(plate.transform, "Score", "0", 64, GameConfig.Gold, TextAnchor.MiddleCenter,
                                      UIFactory.Center, Vector2.zero, new Vector2(240f, 92f), true);
        bestText = UIFactory.AddText(root, "Best", "TERBAIK: " + startBest, 28, GameConfig.Cream, TextAnchor.MiddleLeft,
                                     UIFactory.TopLeft, new Vector2(24f, -16f), new Vector2(380f, 40f), true);
        Image coinPlate = UIFactory.AddImage(root, "CoinPlate", AssetLoader.GetSprite("ui_score_plate"), UIFactory.TopLeft,
                                             new Vector2(24f, -60f), new Vector2(200f, 50f), Image.Type.Sliced);
        UIFactory.AddImage(coinPlate.transform, "Icon", AssetLoader.GetSprite("ui_coin"), UIFactory.Center,
                           new Vector2(-66f, 0f), new Vector2(34f, 34f), Image.Type.Simple);
        coinText = UIFactory.AddText(coinPlate.transform, "CoinText", SaveData.Coins.ToString(), 28, GameConfig.Gold,
                                     TextAnchor.MiddleCenter, UIFactory.Center, new Vector2(16f, 0f), new Vector2(130f, 44f), false);
        UIFactory.AddButton(root, "PauseButton", "", "ui_btn_pause", UIFactory.TopRight,
                            new Vector2(-20f, -14f), new Vector2(80f, 80f), 0, false, OnPauseButton);

        shieldSlot = MakeSlot(root, "pu_shield", new Vector2(24f, -120f));
        magnetSlot = MakeSlot(root, "pu_magnet", new Vector2(92f, -120f));
        slowSlot = MakeSlot(root, "pu_slow", new Vector2(160f, -120f));

        msgText = UIFactory.AddText(root, "Message", "", 38, GameConfig.Gold, TextAnchor.MiddleCenter,
                                    UIFactory.TopCenter, new Vector2(0f, -116f), new Vector2(800f, 54f), true);
        msgText.color = new Color(1f, 0.85f, 0.35f, 0f);

        // Petunjuk kontrol
        Image hint = UIFactory.AddImage(root, "Hint", AssetLoader.GetSprite("ui_panel"), UIFactory.Center,
                                        new Vector2(0f, -150f), new Vector2(800f, 130f), Image.Type.Sliced);
        hint.color = new Color(1f, 1f, 1f, 0.94f);
        UIFactory.AddText(hint.transform, "Line1", "Tekan SPASI atau klik mouse untuk terbang!", 28, GameConfig.Ink,
                          TextAnchor.MiddleCenter, UIFactory.Center, new Vector2(0f, 18f), new Vector2(740f, 50f), false);
        UIFactory.AddText(hint.transform, "Line2", "Ambil koin dan power-up!     P / ESC = Jeda", 24, new Color(0.45f, 0.27f, 0.12f, 1f),
                          TextAnchor.MiddleCenter, UIFactory.Center, new Vector2(0f, -26f), new Vector2(740f, 36f), false);
        hintPanel = hint.gameObject;

        // Kilat putih saat tabrakan
        flash = UIFactory.AddImage(root, "Flash", null, UIFactory.Center, Vector2.zero, Vector2.zero, Image.Type.Simple);
        UIFactory.Stretch(flash.rectTransform);
        flash.color = new Color(1f, 1f, 1f, 0f);

        BuildPausePanel(root);
        BuildGameOverPanel(root);
        settings = SettingsPanel.Create(root, null);
        toast = ToastUI.Create(root);
        toast.transform.SetAsLastSibling();
    }

    void BuildPausePanel(Transform root)
    {
        pauseRoot = UIFactory.CreateOverlay(root, "PauseOverlay", 0.55f);
        Image panel = UIFactory.AddImage(pauseRoot, "Panel", AssetLoader.GetSprite("ui_panel"), UIFactory.Center,
                                         Vector2.zero, new Vector2(560f, 560f), Image.Type.Sliced);
        panel.gameObject.AddComponent<UIPop>();
        Transform p = panel.transform;
        UIFactory.AddText(p, "Title", "JEDA", 78, GameConfig.Gold, TextAnchor.MiddleCenter,
                          UIFactory.Center, new Vector2(0f, 180f), new Vector2(480f, 100f), true);
        UIFactory.AddImage(p, "Divider", AssetLoader.GetSprite("ui_divider"), UIFactory.Center,
                           new Vector2(0f, 120f), new Vector2(420f, 28f), Image.Type.Simple);
        Vector2 size = new Vector2(380f, 88f);
        UIFactory.AddButton(p, "BtnLanjut", "LANJUTKAN", "ui_button_green", UIFactory.Center,
                            new Vector2(0f, 45f), size, 38, true, delegate { SetPaused(false); });
        UIFactory.AddButton(p, "BtnPengaturan", "PENGATURAN", "ui_button_brown", UIFactory.Center,
                            new Vector2(0f, -60f), size, 36, true, delegate { settings.Show(); });
        UIFactory.AddButton(p, "BtnMenu", "MENU UTAMA", "ui_button_red", UIFactory.Center,
                            new Vector2(0f, -165f), size, 38, true, GoToMenu);
        pauseRoot.gameObject.SetActive(false);
    }

    void BuildGameOverPanel(Transform root)
    {
        overRoot = UIFactory.CreateOverlay(root, "GameOverOverlay", 0.5f);
        Image panel = UIFactory.AddImage(overRoot, "Panel", AssetLoader.GetSprite("ui_panel"), UIFactory.Center,
                                         Vector2.zero, new Vector2(680f, 680f), Image.Type.Sliced);
        panel.gameObject.AddComponent<UIPop>();
        Transform p = panel.transform;

        UIFactory.AddText(p, "Title", "GAME OVER", 80, GameConfig.Red, TextAnchor.MiddleCenter,
                          UIFactory.Center, new Vector2(0f, 254f), new Vector2(620f, 100f), true);
        UIFactory.AddImage(p, "Divider", AssetLoader.GetSprite("ui_divider"), UIFactory.Center,
                           new Vector2(0f, 196f), new Vector2(420f, 28f), Image.Type.Simple);

        UIFactory.AddText(p, "LblScore", "SKOR", 30, GameConfig.Ink, TextAnchor.MiddleCenter,
                          UIFactory.Center, new Vector2(-150f, 148f), new Vector2(260f, 40f), false);
        overScore = UIFactory.AddText(p, "Score", "0", 84, GameConfig.Ink, TextAnchor.MiddleCenter,
                                      UIFactory.Center, new Vector2(-150f, 82f), new Vector2(260f, 100f), false);
        UIFactory.AddText(p, "LblBest", "TERBAIK", 30, GameConfig.Ink, TextAnchor.MiddleCenter,
                          UIFactory.Center, new Vector2(150f, 148f), new Vector2(260f, 40f), false);
        overBest = UIFactory.AddText(p, "Best", "0", 84, new Color(0.75f, 0.5f, 0.08f, 1f), TextAnchor.MiddleCenter,
                                     UIFactory.Center, new Vector2(150f, 82f), new Vector2(260f, 100f), false);
        overNew = UIFactory.AddText(p, "NewBest", "REKOR BARU!", 36, GameConfig.Red, TextAnchor.MiddleCenter,
                                    UIFactory.Center, new Vector2(0f, 12f), new Vector2(500f, 50f), false);
        UIFactory.AddImage(p, "CoinIcon", AssetLoader.GetSprite("ui_coin"), UIFactory.Center,
                           new Vector2(-95f, -40f), new Vector2(40f, 40f), Image.Type.Simple);
        overCoins = UIFactory.AddText(p, "Coins", "+0 KOIN", 30, new Color(0.7f, 0.42f, 0.05f, 1f), TextAnchor.MiddleLeft,
                                      UIFactory.Center, new Vector2(40f, -40f), new Vector2(240f, 44f), false);

        Vector2 size = new Vector2(400f, 90f);
        UIFactory.AddButton(p, "BtnUlang", "MAIN LAGI", "ui_button_green", UIFactory.Center,
                            new Vector2(0f, -125f), size, 42, true, Restart);
        UIFactory.AddButton(p, "BtnMenu", "MENU UTAMA", "ui_button_brown", UIFactory.Center,
                            new Vector2(0f, -225f), size, 40, true, GoToMenu);
        overRoot.gameObject.SetActive(false);
    }

    // ------------------------------------------------------------ input helpers
    static bool PointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    static bool FlapPressed()
    {
        if (Input.GetKeyDown(KeyCode.Space)) return true;
        return Input.GetMouseButtonDown(0) && !PointerOverUI();
    }

    // ------------------------------------------------------------ pause / navigasi
    void OnPauseButton()
    {
        if (leaving) return;
        if ((state == State.Ready || state == State.Playing) && !paused) SetPaused(true);
    }

    void SetPaused(bool p)
    {
        paused = p;
        Time.timeScale = p ? 0f : 1f;
        pauseRoot.gameObject.SetActive(p);
        if (p) toast.transform.SetAsLastSibling();
        if (!p) settings.Hide();
    }

    void Restart()
    {
        if (leaving) return;
        leaving = true;
        SaveData.Flush();
        fader.LoadScene(GameConfig.SceneGame);
    }

    void GoToMenu()
    {
        if (leaving) return;
        leaving = true;
        SaveData.Flush();
        fader.LoadScene(GameConfig.SceneMenu);
    }

    // ------------------------------------------------------------ loop
    void Update()
    {
        if (leaving) return;
        float dt = Time.deltaTime;

        if (popT > 0f)
        {
            popT -= Time.unscaledDeltaTime * 4f;
            float s = 1f + 0.3f * Mathf.Max(0f, popT);
            scoreText.transform.localScale = new Vector3(s, s, 1f);
        }

        if ((state == State.Ready || state == State.Playing) &&
            (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape)))
        {
            if (paused && settings.IsOpen) settings.Hide();
            else SetPaused(!paused);
            return;
        }
        if (paused) return;

        UpdateMessage(dt);

        switch (state)
        {
            case State.Ready:
                if (FlapPressed())
                {
                    state = State.Playing;
                    hintPanel.SetActive(false);
                    bird.StartFlying();
                    bird.Flap();
                    SaveData.TotalGames = SaveData.TotalGames + 1;
                    CheckAchievements();
                    distSinceSpawn = Spacing();    // tiang pertama muncul segera
                }
                break;

            case State.Playing:
                if (FlapPressed()) bird.Flap();
                UpdatePowerTimers(dt);
                ApplySpeed(dt);
                distSinceSpawn += PipePair.Speed * dt;
                if (distSinceSpawn >= Spacing())
                {
                    distSinceSpawn = 0f;
                    SpawnPipe();
                }
                UpdatePipes();
                UpdatePickups();
                CheckCollisions();
                break;

            case State.Dying:
                dyingTimer += dt;
                if (!bird.Landed && bird.transform.position.y - GameConfig.GroundHitOffset <= GameConfig.GroundTop) bird.Land();
                if ((bird.Landed && dyingTimer > 0.6f) || dyingTimer > 2.5f) ShowGameOver();
                break;

            case State.Over:
                overTimer += Time.unscaledDeltaTime;
                if (newBest)
                {
                    Color c = overNew.color;
                    c.a = 0.55f + 0.45f * Mathf.Sin(overTimer * 7f);
                    overNew.color = c;
                }
                if (overTimer > 0.6f)
                {
                    if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Return)) Restart();
                    else if (Input.GetKeyDown(KeyCode.Escape)) GoToMenu();
                }
                break;
        }
    }

    // ------------------------------------------------------------ pesan HUD
    void ShowMessage(string m)
    {
        msgText.text = m;
        msgTimer = 2.2f;
    }

    void UpdateMessage(float dt)
    {
        if (msgTimer <= 0f) return;
        msgTimer -= dt;
        float a = Mathf.Clamp01(Mathf.Min(msgTimer / 0.5f, (2.2f - msgTimer) / 0.2f));
        Color c = msgText.color;
        c.a = a;
        msgText.color = c;
    }

    // ------------------------------------------------------------ kesulitan, kecepatan & spawn
    float Difficulty() { return Mathf.Clamp01(score / GameConfig.ScoreForMaxDifficulty); }
    float Spacing() { return Mathf.Lerp(GameConfig.SpacingStart, GameConfig.SpacingMin, Difficulty()); }

    /// <summary>Kecepatan dunia = kecepatan dasar (naik bersama skor) x faktor slow-motion yang dihaluskan.</summary>
    void ApplySpeed(float dt)
    {
        float baseSpeed = Mathf.Lerp(GameConfig.SpeedStart, GameConfig.SpeedMax, Difficulty());
        float tf = slowTimer > 0f ? GameConfig.SlowFactor : 1f;
        slowSmooth = Mathf.MoveTowards(slowSmooth, tf, dt * 2.5f);
        float sp = baseSpeed * slowSmooth;
        PipePair.Speed = sp;
        ScrollingLayer.WorldSpeed = sp;
        float k = (1f - slowSmooth) / (1f - GameConfig.SlowFactor);
        slowOverlay.color = new Color(0.35f, 0.45f, 1f, 0.17f * k);
    }

    void PickNext()
    {
        float d = Difficulty();
        float gap = Mathf.Lerp(GameConfig.GapStart, GameConfig.GapMin, d) + Random.Range(-0.2f, 0.35f);
        gap = Mathf.Max(gap, GameConfig.GapMin - 0.05f);
        float minC = GameConfig.GroundTop + 0.7f + gap * 0.5f;
        float maxC = GameConfig.CeilingY - 0.9f - gap * 0.5f;
        float step = Mathf.Lerp(2.0f, 2.3f, d);
        pendCenter = Mathf.Clamp(lastGapCenter + Random.Range(-step, step), minC, maxC);
        pendGap = gap;
    }

    void SpawnPipe()
    {
        if (!havePending) PickNext();
        float c = pendCenter;
        float gap = pendGap;
        lastGapCenter = c;

        float halfW = cam.orthographicSize * cam.aspect;
        float x = halfW + 1.6f;
        string style = Random.value < 0.5f ? "a" : "b";
        pipes.Add(PipePair.Create(x, c, gap, style));

        PickNext();               // celah tiang berikutnya sudah diketahui, jadi koin bisa mengikuti jalurnya
        havePending = true;
        SpawnSegment(x + Spacing() * 0.5f, c, pendCenter);
        pipesSinceBoost++;
    }

    static float ClampY(float y)
    {
        return Mathf.Clamp(y, GameConfig.GroundTop + 0.9f, GameConfig.CeilingY - 1.0f);
    }

    /// <summary>Koin berbaris (kadang melengkung) atau sebuah power-up di antara dua tiang.</summary>
    void SpawnSegment(float midX, float cA, float cB)
    {
        float spacing = Spacing();
        bool boost = score >= 2 && pipesSinceBoost >= 4 && Random.value < 0.4f;
        if (boost)
        {
            PickupType t = (PickupType)Random.Range(1, 4);
            float y = ClampY(Mathf.Lerp(cA, cB, 0.5f));
            pickups.Add(Pickup.Create(t, new Vector3(midX, y, 0f)));
            pipesSinceBoost = 0;
            return;
        }
        if (Random.value < 0.8f)
        {
            int n = Random.Range(3, 6);
            float width = 2.6f;
            float bump = Random.value < 0.5f ? Random.Range(0.4f, 1.0f) : 0f;
            for (int i = 0; i < n; i++)
            {
                float u = (float)i / (n - 1);
                float x = midX + (u - 0.5f) * width;
                float lineU = 0.5f + (u - 0.5f) * (width / spacing);
                float y = Mathf.Lerp(cA, cB, lineU) + Mathf.Sin(u * Mathf.PI) * bump;
                pickups.Add(Pickup.Create(PickupType.Coin, new Vector3(x, ClampY(y), 0f)));
            }
        }
    }

    void UpdatePipes()
    {
        float halfW = cam.orthographicSize * cam.aspect;
        for (int i = pipes.Count - 1; i >= 0; i--)
        {
            PipePair p = pipes[i];
            if (p == null) { pipes.RemoveAt(i); continue; }
            if (!p.Scored && p.RightEdge < bird.transform.position.x - GameConfig.BirdRadius)
            {
                p.Scored = true;
                AddScore();
            }
            if (p.transform.position.x < -(halfW + 3f))
            {
                Destroy(p.gameObject);
                pipes.RemoveAt(i);
            }
        }
    }

    void AddScore()
    {
        score++;
        scoreText.text = score.ToString();
        popT = 1f;
        AudioManager.Sfx("sfx_score", 1f);
        SaveData.TotalPipes = SaveData.TotalPipes + 1;
        if (score > SaveData.BestScore)
        {
            SaveData.BestScore = score;
            bestText.text = "TERBAIK: " + score;
        }

        int np = GameConfig.PhaseForScore(score);
        if (np != phase)
        {
            phase = np;
            dayNight.SetTarget(np);
            ShowMessage(PhaseMessages[np]);
            string m = np >= 3 ? "bgm_malam" : (np == 2 ? "bgm_senja" : "bgm_game");
            AudioManager.Ensure().PlayMusic(m);
        }
        CheckAchievements();
    }

    void CheckAchievements()
    {
        toast.CheckAchievements();
        coinText.text = SaveData.Coins.ToString();
    }

    // ------------------------------------------------------------ pickup & power-up
    void UpdatePickups()
    {
        float halfW = cam.orthographicSize * cam.aspect;
        Vector3 bp = bird.transform.position;
        for (int i = pickups.Count - 1; i >= 0; i--)
        {
            Pickup pk = pickups[i];
            if (pk == null) { pickups.RemoveAt(i); continue; }
            Vector3 pp = pk.transform.position;
            if (pp.x < -(halfW + 2f))
            {
                Destroy(pk.gameObject);
                pickups.RemoveAt(i);
                continue;
            }
            float r = (pk.Type == PickupType.Coin ? 0.3f : 0.5f) + GameConfig.PickupBirdRadius;
            float dx = pp.x - bp.x;
            float dy = pp.y - bp.y;
            if (dx * dx + dy * dy < r * r)
            {
                pickups.RemoveAt(i);
                Collect(pk);
            }
        }
    }

    void Collect(Pickup pk)
    {
        Vector3 pos = pk.transform.position;
        PickupType type = pk.Type;
        Destroy(pk.gameObject);

        if (type == PickupType.Coin)
        {
            runCoins++;
            SaveData.AddCoins(1);
            SaveData.TotalCoinsCollected = SaveData.TotalCoinsCollected + 1;
            AudioManager.Sfx("sfx_coin", 0.9f);
            ParticleFx.Burst("fx_spark", pos, 5, 1.5f, 3.5f, 0.45f, 0.4f, 0.08f,
                             new Color(1f, 0.9f, 0.4f, 1f), new Color(1f, 0.7f, 0.1f, 0f), 0f);
            CheckAchievements();
            return;
        }
        ActivatePower(type, pos);
    }

    void ActivatePower(PickupType type, Vector3 pos)
    {
        SaveData.TotalPowerUps = SaveData.TotalPowerUps + 1;
        AudioManager.Sfx("sfx_powerup", 1f);
        Color c = Pickup.GlowColor(type);
        c.a = 1f;
        ParticleFx.Burst("fx_spark", pos, 10, 2.5f, 5.5f, 0.6f, 0.5f, 0.1f, c, new Color(c.r, c.g, c.b, 0f), 0f);
        ParticleFx.Emit("fx_ring", pos, Vector2.zero, 0.5f, 0.4f, 3.2f, c, new Color(c.r, c.g, c.b, 0f), 0f, 0f, 0f);

        if (type == PickupType.Shield)
        {
            bird.SetShield(true);
            ShowMessage("PERISAI AKTIF!");
        }
        else if (type == PickupType.Magnet)
        {
            magnetTimer = GameConfig.MagnetDuration;
            Pickup.MagnetOn = true;
            bird.SetMagnet(true);
            ShowMessage("MAGNET AKTIF!");
        }
        else
        {
            slowTimer = GameConfig.SlowDuration;
            AudioManager.Sfx("sfx_slow", 1f);
            AudioManager.Ensure().SetMusicPitch(0.85f);
            ShowMessage("WAKTU MELAMBAT!");
        }
        CheckAchievements();
    }

    void UpdatePowerTimers(float dt)
    {
        if (magnetTimer > 0f)
        {
            magnetTimer -= dt;
            if (magnetTimer <= 0f)
            {
                magnetTimer = 0f;
                Pickup.MagnetOn = false;
                bird.SetMagnet(false);
            }
        }
        if (slowTimer > 0f)
        {
            slowTimer -= dt;
            if (slowTimer <= 0f)
            {
                slowTimer = 0f;
                AudioManager.Ensure().SetMusicPitch(1f);
            }
        }
        shieldSlot.Set(bird.HasShield, 1f);
        magnetSlot.Set(magnetTimer > 0f, magnetTimer / GameConfig.MagnetDuration);
        slowSlot.Set(slowTimer > 0f, slowTimer / GameConfig.SlowDuration);
    }

    // ------------------------------------------------------------ tabrakan
    void CheckCollisions()
    {
        Vector3 bp = bird.transform.position;
        bool invul = bird.Invulnerable > 0f;

        if (bp.y - GameConfig.GroundHitOffset <= GameConfig.GroundTop)
        {
            if (bird.HasShield) { bird.BreakShield(); BounceOffGround(); StartCoroutine(ShakeRoutine(0.12f)); }
            else if (invul) BounceOffGround();
            else Die(true);
            return;
        }
        if (invul) return;

        Vector2 c = new Vector2(bp.x, bp.y);
        for (int i = 0; i < pipes.Count; i++)
        {
            if (pipes[i] != null && pipes[i].Hits(c, GameConfig.BirdRadius))
            {
                if (bird.HasShield)
                {
                    bird.BreakShield();
                    StartCoroutine(ShakeRoutine(0.15f));
                }
                else
                {
                    Die(false);
                }
                return;
            }
        }
    }

    void BounceOffGround()
    {
        Vector3 p = bird.transform.position;
        p.y = GameConfig.GroundTop + GameConfig.GroundHitOffset + 0.05f;
        bird.transform.position = p;
        bird.Velocity = GameConfig.FlapVelocity * 1.05f;
    }

    // ------------------------------------------------------------ mati & game over
    void Die(bool hitGround)
    {
        state = State.Dying;
        dyingTimer = 0f;
        bird.Die(hitGround);
        if (hitGround) bird.Land();
        PipePair.Speed = 0f;
        ScrollingLayer.WorldSpeed = 0f;
        Pickup.MagnetOn = false;
        magnetTimer = 0f;
        slowTimer = 0f;
        slowOverlay.color = new Color(0.35f, 0.45f, 1f, 0f);
        shieldSlot.Set(false, 0f);
        magnetSlot.Set(false, 0f);
        slowSlot.Set(false, 0f);
        AudioManager.Ensure().SetMusicPitch(1f);
        AudioManager.Sfx("sfx_hit", 1f);

        newBest = score > startBest;
        if (score > SaveData.BestScore) SaveData.BestScore = score;
        SaveData.Flush();
        CheckAchievements();
        StartCoroutine(FlashRoutine());
        StartCoroutine(ShakeRoutine(0.25f));
    }

    void ShowGameOver()
    {
        state = State.Over;
        overTimer = 0f;
        overScore.text = score.ToString();
        overBest.text = SaveData.BestScore.ToString();
        overNew.gameObject.SetActive(newBest);
        overCoins.text = "+" + runCoins + " KOIN";
        bestText.text = "TERBAIK: " + SaveData.BestScore;
        overRoot.gameObject.SetActive(true);
        toast.transform.SetAsLastSibling();
        SaveData.Flush();
    }

    IEnumerator FlashRoutine()
    {
        float t = 0f;
        while (t < 0.3f)
        {
            t += Time.unscaledDeltaTime;
            flash.color = new Color(1f, 1f, 1f, 0.75f * (1f - t / 0.3f));
            yield return null;
        }
        flash.color = new Color(1f, 1f, 1f, 0f);
    }

    IEnumerator ShakeRoutine(float strength)
    {
        Vector3 origin = cam.transform.position;
        float t = 0f;
        while (t < 0.3f)
        {
            t += Time.unscaledDeltaTime;
            float m = (1f - t / 0.3f) * strength;
            cam.transform.position = origin + new Vector3(Random.Range(-m, m), Random.Range(-m, m), 0f);
            yield return null;
        }
        cam.transform.position = origin;
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        Pickup.MagnetOn = false;
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicPitch(1f);
    }
}
