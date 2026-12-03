using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

/// <summary>
/// Memuat sprite, audio, dan font dari folder Resources.
/// Sprite diambil dari hasil import Unity (lihat Assets/Editor). Jika import belum
/// terkonfigurasi sebagai Sprite, sprite dibuat dari Texture2D memakai data manifest.txt.
/// </summary>
public static class AssetLoader
{
    class Info
    {
        public int w;
        public int h;
        public Vector2 pivot = new Vector2(0.5f, 0.5f);
        public Vector4 border = Vector4.zero;
    }

    static Dictionary<string, Info> infos;
    static Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
    static Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    static Font font;

    static void LoadManifest()
    {
        if (infos != null) return;
        infos = new Dictionary<string, Info>();
        TextAsset ta = Resources.Load<TextAsset>("Sprites/manifest");
        if (ta == null) return;
        string[] lines = ta.text.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length == 0) continue;
            string[] p = line.Split(' ');
            if (p.Length < 9) continue;
            Info inf = new Info();
            inf.w = int.Parse(p[1], CultureInfo.InvariantCulture);
            inf.h = int.Parse(p[2], CultureInfo.InvariantCulture);
            inf.pivot = new Vector2(float.Parse(p[3], CultureInfo.InvariantCulture), float.Parse(p[4], CultureInfo.InvariantCulture));
            inf.border = new Vector4(
                float.Parse(p[5], CultureInfo.InvariantCulture), float.Parse(p[6], CultureInfo.InvariantCulture),
                float.Parse(p[7], CultureInfo.InvariantCulture), float.Parse(p[8], CultureInfo.InvariantCulture));
            infos[p[0]] = inf;
        }
    }

    public static Sprite GetSprite(string name)
    {
        Sprite s;
        if (sprites.TryGetValue(name, out s) && s != null) return s;
        LoadManifest();
        s = Resources.Load<Sprite>("Sprites/" + name);
        if (s == null) s = BuildFromTexture(name);
        sprites[name] = s;
        return s;
    }

    static Sprite BuildFromTexture(string name)
    {
        Texture2D tex = Resources.Load<Texture2D>("Sprites/" + name);
        if (tex == null)
        {
            Debug.LogWarning("[MANUK OLENG] Sprite tidak ditemukan: " + name);
            tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            Color[] px = new Color[16];
            for (int i = 0; i < px.Length; i++) px[i] = Color.magenta;
            tex.SetPixels(px);
            tex.Apply();
        }
        Info inf;
        Vector2 pivot = new Vector2(0.5f, 0.5f);
        Vector4 border = Vector4.zero;
        float ratio = 1f;
        if (infos.TryGetValue(name, out inf))
        {
            pivot = inf.pivot;
            if (inf.w > 0) ratio = (float)tex.width / inf.w;
            border = inf.border * ratio;
        }
        tex.wrapMode = TextureWrapMode.Clamp;
        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot, 100f * ratio, 0, SpriteMeshType.FullRect, border);
    }

    public static AudioClip GetClip(string name)
    {
        AudioClip c;
        if (clips.TryGetValue(name, out c) && c != null) return c;
        c = Resources.Load<AudioClip>("Audio/" + name);
        if (c == null) Debug.LogWarning("[MANUK OLENG] Audio tidak ditemukan: " + name);
        clips[name] = c;
        return c;
    }

    public static Font GetFont()
    {
        if (font != null) return font;
        font = Resources.Load<Font>("Fonts/FredokaOne-Regular");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return font;
    }
}
