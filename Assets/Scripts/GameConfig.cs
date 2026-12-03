using UnityEngine;

/// <summary>Semua konstanta game MANUK OLENG di satu tempat (mudah diubah untuk tuning).</summary>
public static class GameConfig
{
    public const string SceneMenu = "MainMenu";
    public const string SceneGame = "Gameplay";

    // Kunci PlayerPrefs
    public const string KeyBest = "MO_BestScore";
    public const string KeyMusic = "MO_VolMusic";
    public const string KeySfx = "MO_VolSfx";
    public const string KeyCoins = "MO_Coins";
    public const string KeySkinSelected = "MO_Skin_Selected";
    public const string KeySkinOwnedPrefix = "MO_Skin_";
    public const string KeyGames = "MO_StatGames";
    public const string KeyPipes = "MO_StatPipes";
    public const string KeyCoinsCollected = "MO_StatCoins";
    public const string KeyPowerUps = "MO_StatPowerUps";
    public const string KeyAchPrefix = "MO_Ach_";

    // Dunia (1 unit = 100 piksel sprite)
    public const float CameraSize = 5f;        // tinggi layar = 10 unit
    public const float GroundTop = -3.7f;      // permukaan tanah
    public const float CeilingY = 5f;
    public const float BirdX = -4f;
    public const float BirdRadius = 0.30f;
    public const float GroundHitOffset = 0.46f;

    // Fisika burung
    public const float Gravity = -24f;
    public const float FlapVelocity = 7.8f;
    public const float MaxFall = -13f;

    // Kesulitan (naik bertahap sampai skor ScoreForMaxDifficulty)
    public const float SpeedStart = 3.3f;
    public const float SpeedMax = 5.6f;
    public const float GapStart = 3.6f;
    public const float GapMin = 2.7f;
    public const float SpacingStart = 6.8f;
    public const float SpacingMin = 6.2f;
    public const float ScoreForMaxDifficulty = 35f;

    // Skin
    public const int SkinCount = 6;

    // Koin & power-up
    public const float PickupBirdRadius = 0.42f;
    public const float MagnetDuration = 9f;
    public const float MagnetRadius = 4.2f;
    public const float SlowDuration = 6f;
    public const float SlowFactor = 0.55f;
    public const float ShieldGrace = 1.3f;

    // Latar dinamis: skor minimal untuk tiap fase (0 pagi, 1 siang, 2 senja, 3 malam)
    public const int PhaseCount = 4;
    public static readonly int[] PhaseScores = { 0, 10, 25, 40 };
    public const float PhaseBlendSpeed = 0.3f;     // satuan fase per detik (~3,3 dtk per pergantian)

    public static int PhaseForScore(int score)
    {
        int p = 0;
        for (int i = 0; i < PhaseScores.Length; i++) if (score >= PhaseScores[i]) p = i;
        return p;
    }

    // Warna UI
    public static readonly Color Ink = new Color(0.29f, 0.16f, 0.07f, 1f);
    public static readonly Color Cream = new Color(1f, 0.95f, 0.8f, 1f);
    public static readonly Color Gold = new Color(1f, 0.85f, 0.35f, 1f);
    public static readonly Color Red = new Color(0.82f, 0.22f, 0.15f, 1f);
    public static readonly Color Green = new Color(0.22f, 0.55f, 0.2f, 1f);
}
