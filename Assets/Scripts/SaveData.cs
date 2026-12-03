using UnityEngine;

/// <summary>Penyimpanan lokal (PlayerPrefs): skor, volume, koin, skin, statistik, dan achievement.</summary>
public static class SaveData
{
    // ---- skor & volume
    public static int BestScore
    {
        get { return PlayerPrefs.GetInt(GameConfig.KeyBest, 0); }
        set { PlayerPrefs.SetInt(GameConfig.KeyBest, value); }
    }

    public static float MusicVolume
    {
        get { return PlayerPrefs.GetFloat(GameConfig.KeyMusic, 0.6f); }
        set { PlayerPrefs.SetFloat(GameConfig.KeyMusic, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
    }

    public static float SfxVolume
    {
        get { return PlayerPrefs.GetFloat(GameConfig.KeySfx, 0.8f); }
        set { PlayerPrefs.SetFloat(GameConfig.KeySfx, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
    }

    // ---- koin
    public static int Coins
    {
        get { return PlayerPrefs.GetInt(GameConfig.KeyCoins, 0); }
        set { PlayerPrefs.SetInt(GameConfig.KeyCoins, Mathf.Max(0, value)); }
    }

    public static void AddCoins(int n) { Coins = Coins + n; }

    public static bool TrySpend(int n)
    {
        if (Coins < n) return false;
        Coins = Coins - n;
        return true;
    }

    // ---- skin
    public static bool IsSkinOwned(int id)
    {
        if (id == 0) return true;
        return PlayerPrefs.GetInt(GameConfig.KeySkinOwnedPrefix + id, 0) == 1;
    }

    public static void UnlockSkin(int id)
    {
        PlayerPrefs.SetInt(GameConfig.KeySkinOwnedPrefix + id, 1);
    }

    public static int SelectedSkin
    {
        get
        {
            int s = PlayerPrefs.GetInt(GameConfig.KeySkinSelected, 0);
            if (s < 0 || s >= GameConfig.SkinCount || !IsSkinOwned(s)) return 0;
            return s;
        }
        set { PlayerPrefs.SetInt(GameConfig.KeySkinSelected, value); }
    }

    public static int SkinsUnlocked
    {
        get
        {
            int n = 0;
            for (int i = 0; i < GameConfig.SkinCount; i++) if (IsSkinOwned(i)) n++;
            return n;
        }
    }

    // ---- statistik
    public static int TotalGames
    {
        get { return PlayerPrefs.GetInt(GameConfig.KeyGames, 0); }
        set { PlayerPrefs.SetInt(GameConfig.KeyGames, value); }
    }

    public static int TotalPipes
    {
        get { return PlayerPrefs.GetInt(GameConfig.KeyPipes, 0); }
        set { PlayerPrefs.SetInt(GameConfig.KeyPipes, value); }
    }

    public static int TotalCoinsCollected
    {
        get { return PlayerPrefs.GetInt(GameConfig.KeyCoinsCollected, 0); }
        set { PlayerPrefs.SetInt(GameConfig.KeyCoinsCollected, value); }
    }

    public static int TotalPowerUps
    {
        get { return PlayerPrefs.GetInt(GameConfig.KeyPowerUps, 0); }
        set { PlayerPrefs.SetInt(GameConfig.KeyPowerUps, value); }
    }

    // ---- achievement
    public static bool IsAchievementDone(string id)
    {
        return PlayerPrefs.GetInt(GameConfig.KeyAchPrefix + id, 0) == 1;
    }

    public static void SetAchievementDone(string id)
    {
        PlayerPrefs.SetInt(GameConfig.KeyAchPrefix + id, 1);
    }

    /// <summary>Tulis semua perubahan ke disk (dipanggil saat mati, beli skin, achievement, dsb).</summary>
    public static void Flush() { PlayerPrefs.Save(); }
}
