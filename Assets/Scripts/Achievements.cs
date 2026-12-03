using System.Collections.Generic;
using UnityEngine;

public enum AchKind { Pipes, Coins, BestScore, Games, Skins, PowerUps }

public class AchievementDef
{
    public string Id;
    public string Title;
    public string Description;
    public AchKind Kind;
    public int Target;
    public int Reward;
}

/// <summary>Daftar achievement/misi. Hadiah koin diberikan otomatis saat misi selesai.</summary>
public static class Achievements
{
    public static readonly AchievementDef[] All = new AchievementDef[]
    {
        D("pipes10", "Langkah Awal", "Lewati 10 rintangan", AchKind.Pipes, 10, 10),
        D("coins20", "Pemburu Koin", "Dapatkan 20 koin", AchKind.Coins, 20, 15),
        D("games10", "Pemain Setia", "Bermain 10 kali", AchKind.Games, 10, 20),
        D("score25", "Terbang Tinggi", "Capai skor 25", AchKind.BestScore, 25, 25),
        D("power5", "Pawang Power-up", "Ambil 5 power-up", AchKind.PowerUps, 5, 25),
        D("skins3", "Kolektor Skin", "Miliki 3 skin burung", AchKind.Skins, 3, 30),
        D("coins100", "Juragan Koin", "Kumpulkan total 100 koin", AchKind.Coins, 100, 40),
        D("pipes100", "Pelintas Ulung", "Lewati total 100 rintangan", AchKind.Pipes, 100, 50),
        D("score50", "Jago Terbang", "Capai skor 50", AchKind.BestScore, 50, 60),
        D("games50", "Legenda Manuk", "Bermain 50 kali", AchKind.Games, 50, 80)
    };

    static AchievementDef D(string id, string title, string desc, AchKind kind, int target, int reward)
    {
        AchievementDef d = new AchievementDef();
        d.Id = id;
        d.Title = title;
        d.Description = desc;
        d.Kind = kind;
        d.Target = target;
        d.Reward = reward;
        return d;
    }

    public static int Progress(AchievementDef d)
    {
        int v = 0;
        switch (d.Kind)
        {
            case AchKind.Pipes: v = SaveData.TotalPipes; break;
            case AchKind.Coins: v = SaveData.TotalCoinsCollected; break;
            case AchKind.BestScore: v = SaveData.BestScore; break;
            case AchKind.Games: v = SaveData.TotalGames; break;
            case AchKind.Skins: v = SaveData.SkinsUnlocked; break;
            case AchKind.PowerUps: v = SaveData.TotalPowerUps; break;
        }
        return Mathf.Min(v, d.Target);
    }

    public static bool IsDone(AchievementDef d) { return SaveData.IsAchievementDone(d.Id); }

    public static int DoneCount
    {
        get
        {
            int n = 0;
            for (int i = 0; i < All.Length; i++) if (IsDone(All[i])) n++;
            return n;
        }
    }

    /// <summary>Periksa semua achievement; yang baru selesai langsung ditandai dan hadiah koinnya diberikan.</summary>
    public static List<AchievementDef> CheckAll()
    {
        List<AchievementDef> unlocked = new List<AchievementDef>();
        for (int i = 0; i < All.Length; i++)
        {
            AchievementDef d = All[i];
            if (IsDone(d)) continue;
            if (Progress(d) >= d.Target)
            {
                SaveData.SetAchievementDone(d.Id);
                SaveData.AddCoins(d.Reward);
                unlocked.Add(d);
            }
        }
        if (unlocked.Count > 0) SaveData.Flush();
        return unlocked;
    }
}
