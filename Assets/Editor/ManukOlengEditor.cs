using System.Collections.Generic;
using System.IO;
using System.Globalization;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Otomatisasi editor untuk MANUK OLENG:
/// 1) Semua PNG di Resources/Sprites diimpor sebagai Sprite (pivot & 9-slice dari manifest.txt).
/// 2) Pengaturan Player (nama, resolusi 1280x720) diterapkan otomatis.
/// 3) Prefab Bird dan PipePair dibuat di Assets/Resources/Prefabs jika belum ada.
/// 4) Scene MainMenu dibuka saat project pertama kali dibuka.
/// </summary>
public class ManukOlengTextureProcessor : AssetPostprocessor
{
    const string SpriteFolder = "Assets/Resources/Sprites/";

    static Dictionary<string, float[]> ReadManifest()
    {
        Dictionary<string, float[]> d = new Dictionary<string, float[]>();
        string path = SpriteFolder + "manifest.txt";
        if (!File.Exists(path)) return d;
        string[] lines = File.ReadAllLines(path);
        for (int i = 0; i < lines.Length; i++)
        {
            string[] p = lines[i].Trim().Split(' ');
            if (p.Length < 9) continue;
            float[] v = new float[8];
            for (int k = 0; k < 8; k++) v[k] = float.Parse(p[k + 1], CultureInfo.InvariantCulture);
            d[p[0]] = v;      // w, h, pivotX, pivotY, borderL, borderB, borderR, borderT
        }
        return d;
    }

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(SpriteFolder)) return;
        string name = Path.GetFileNameWithoutExtension(assetPath);
        float[] info;
        Vector2 pivot = new Vector2(0.5f, 0.5f);
        Vector4 border = Vector4.zero;
        Dictionary<string, float[]> m = ReadManifest();
        if (m.TryGetValue(name, out info))
        {
            pivot = new Vector2(info[2], info[3]);
            border = new Vector4(info[4], info[5], info[6], info[7]);
        }

        TextureImporter ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 100f;
        ti.mipmapEnabled = false;
        ti.filterMode = FilterMode.Bilinear;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.alphaIsTransparency = true;
        ti.maxTextureSize = 2048;
        ti.textureCompression = TextureImporterCompression.Uncompressed;

        TextureImporterSettings st = new TextureImporterSettings();
        ti.ReadTextureSettings(st);
        st.spriteAlignment = (int)SpriteAlignment.Custom;
        ti.SetTextureSettings(st);
        ti.spritePivot = pivot;
        ti.spriteBorder = border;
    }

    static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
    {
        for (int i = 0; i < imported.Length; i++)
        {
            if (imported[i].EndsWith("Sprites/bird_1.png") || imported[i].EndsWith("Sprites/pipe_cap_a.png") || imported[i].EndsWith("Sprites/coin_0.png"))
            {
                EditorApplication.delayCall += ManukOlengSetup.EnsurePrefabs;
                return;
            }
        }
    }
}

[InitializeOnLoad]
public static class ManukOlengSetup
{
    const string PrefabDir = "Assets/Resources/Prefabs";

    static ManukOlengSetup()
    {
        EditorApplication.delayCall += Run;
    }

    static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        ApplyPlayerSettings();
        EnsurePrefabs();
        OpenMainMenuOnce();
    }

    static void ApplyPlayerSettings()
    {
        if (PlayerSettings.productName != "Manuk Oleng") PlayerSettings.productName = "Manuk Oleng";
        if (PlayerSettings.companyName != "Manuk Oleng Studio") PlayerSettings.companyName = "Manuk Oleng Studio";
        if (PlayerSettings.defaultScreenWidth != 1280) PlayerSettings.defaultScreenWidth = 1280;
        if (PlayerSettings.defaultScreenHeight != 720) PlayerSettings.defaultScreenHeight = 720;
        if (PlayerSettings.defaultIsFullScreen) PlayerSettings.defaultIsFullScreen = false;
        if (!PlayerSettings.resizableWindow) PlayerSettings.resizableWindow = true;
        if (!PlayerSettings.runInBackground) PlayerSettings.runInBackground = true;
        if (PlayerSettings.displayResolutionDialog != ResolutionDialogSetting.Disabled)
            PlayerSettings.displayResolutionDialog = ResolutionDialogSetting.Disabled;
    }

    static void OpenMainMenuOnce()
    {
        string key = "ManukOleng_Opened_" + Application.dataPath.GetHashCode();
        if (EditorPrefs.GetBool(key, false)) return;
        EditorPrefs.SetBool(key, true);
        OpenScene("Assets/Scenes/MainMenu.unity");
    }

    static void OpenScene(string path)
    {
        if (!File.Exists(path)) return;
        UnityEngine.SceneManagement.Scene active = EditorSceneManager.GetActiveScene();
        if (active.isDirty)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        }
        EditorSceneManager.OpenScene(path);
    }

    static Sprite LoadSprite(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprites/" + name + ".png");
    }

    /// <summary>Membuat prefab Bird dan PipePair bila belum ada dan sprite sudah terimpor.</summary>
    public static void EnsurePrefabs()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        bool haveBird = File.Exists(PrefabDir + "/Bird.prefab");
        bool havePipe = File.Exists(PrefabDir + "/PipePair.prefab");
        bool havePickup = File.Exists(PrefabDir + "/Pickup.prefab");
        if (haveBird && havePipe && havePickup) return;
        BuildPrefabs();
    }

    [MenuItem("Manuk Oleng/Buat Ulang Prefab")]
    public static void BuildPrefabs()
    {
        Sprite bird = LoadSprite("bird_1");
        Sprite cap = LoadSprite("pipe_cap_a");
        Sprite body = LoadSprite("pipe_body_a");
        Sprite coin = LoadSprite("coin_0");
        if (bird == null || cap == null || body == null || coin == null)
        {
            Debug.LogWarning("[MANUK OLENG] Sprite belum selesai diimpor; prefab ditunda. Gunakan menu Manuk Oleng > Buat Ulang Prefab.");
            return;
        }
        if (!AssetDatabase.IsValidFolder(PrefabDir)) AssetDatabase.CreateFolder("Assets/Resources", "Prefabs");

        // Bird
        GameObject b = new GameObject("Bird");
        SpriteRenderer sr = b.AddComponent<SpriteRenderer>();
        sr.sprite = bird;
        sr.sortingOrder = 10;
        b.AddComponent<BirdController>();
        PrefabUtility.CreatePrefab(PrefabDir + "/Bird.prefab", b);
        Object.DestroyImmediate(b);

        // PipePair
        GameObject p = new GameObject("PipePair");
        p.AddComponent<PipePair>();
        PipePair.BuildHierarchy(p.transform);
        string[] parts = { "Lower", "Upper" };
        for (int i = 0; i < parts.Length; i++)
        {
            Transform t = p.transform.Find(parts[i]);
            t.Find("Cap").GetComponent<SpriteRenderer>().sprite = cap;
            t.Find("Body").GetComponent<SpriteRenderer>().sprite = body;
        }
        PrefabUtility.CreatePrefab(PrefabDir + "/PipePair.prefab", p);
        Object.DestroyImmediate(p);

        // Pickup (koin / power-up; tipe diatur saat runtime)
        GameObject k = new GameObject("Pickup");
        SpriteRenderer ksr = k.AddComponent<SpriteRenderer>();
        ksr.sprite = coin;
        ksr.sortingOrder = 6;
        k.AddComponent<Pickup>();
        PrefabUtility.CreatePrefab(PrefabDir + "/Pickup.prefab", k);
        Object.DestroyImmediate(k);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MANUK OLENG] Prefab Bird, PipePair, dan Pickup dibuat di " + PrefabDir);
    }

    [MenuItem("Manuk Oleng/Buka Scene MainMenu")]
    public static void OpenMenuScene() { OpenScene("Assets/Scenes/MainMenu.unity"); }

    [MenuItem("Manuk Oleng/Buka Scene Gameplay")]
    public static void OpenGameScene() { OpenScene("Assets/Scenes/Gameplay.unity"); }

    [MenuItem("Manuk Oleng/Reset Skor Terbaik")]
    public static void ResetBest()
    {
        PlayerPrefs.DeleteKey(GameConfig.KeyBest);
        PlayerPrefs.Save();
        Debug.Log("[MANUK OLENG] Skor terbaik direset.");
    }

    [MenuItem("Manuk Oleng/Reset SEMUA Data (koin, skin, statistik, prestasi)")]
    public static void ResetAll()
    {
        if (!EditorUtility.DisplayDialog("Reset semua data", "Hapus semua PlayerPrefs (skor, koin, skin, statistik, prestasi, volume)?", "Hapus", "Batal")) return;
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("[MANUK OLENG] Semua data pemain direset.");
    }

    [MenuItem("Manuk Oleng/Tambah 500 Koin (uji coba)")]
    public static void CheatCoins()
    {
        SaveData.AddCoins(500);
        SaveData.Flush();
        Debug.Log("[MANUK OLENG] Koin sekarang: " + SaveData.Coins);
    }
}
