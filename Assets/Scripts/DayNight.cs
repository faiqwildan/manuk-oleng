using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Latar dinamis: pagi, siang, senja, malam. Perpindahan fase dilakukan halus (crossfade langit + tint layer),
/// malam menampilkan bintang berkelip dan kunang-kunang.
/// </summary>
public class DayNight : MonoBehaviour
{
    public static DayNight Instance;
    public static Color PipeTint = Color.white;

    static readonly Color[] tints =
    {
        new Color(0.97f, 0.92f, 0.84f, 1f),   // pagi
        new Color(1f, 1f, 1f, 1f),            // siang
        new Color(1f, 0.66f, 0.56f, 1f),      // senja
        new Color(0.34f, 0.39f, 0.64f, 1f)    // malam
    };

    SpriteRenderer[] skies = new SpriteRenderer[4];
    SpriteRenderer stars;
    List<SpriteRenderer> tinted = new List<SpriteRenderer>();
    SpriteRenderer[] flies = new SpriteRenderer[16];
    float[] seed = new float[16];
    Vector2[] home = new Vector2[16];
    float phase;
    int target;

    public int Target { get { return target; } }

    public static DayNight Create(Transform parent, Camera cam, int startPhase)
    {
        GameObject go = new GameObject("DayNight");
        go.transform.SetParent(parent, false);
        DayNight d = go.AddComponent<DayNight>();
        Instance = d;

        string[] names = { "bg_sky", "bg_sky_day", "bg_sky_sunset", "bg_sky_night" };
        for (int i = 0; i < 4; i++)
        {
            GameObject s = new GameObject("Sky" + i);
            s.transform.SetParent(go.transform, false);
            SpriteRenderer sr = s.AddComponent<SpriteRenderer>();
            sr.sprite = AssetLoader.GetSprite(names[i]);
            sr.sortingOrder = -100 + i;
            s.AddComponent<SkyFitter>().Init(cam, sr.sprite.bounds.size.x);
            d.skies[i] = sr;
        }

        GameObject st = new GameObject("Stars");
        st.transform.SetParent(go.transform, false);
        d.stars = st.AddComponent<SpriteRenderer>();
        d.stars.sprite = AssetLoader.GetSprite("bg_stars");
        d.stars.sortingOrder = -95;
        st.AddComponent<SkyFitter>().Init(cam, d.stars.sprite.bounds.size.x);

        Sprite glow = AssetLoader.GetSprite("fx_glow");
        for (int i = 0; i < d.flies.Length; i++)
        {
            GameObject f = new GameObject("Firefly" + i);
            f.transform.SetParent(go.transform, false);
            SpriteRenderer sr = f.AddComponent<SpriteRenderer>();
            sr.sprite = glow;
            sr.sortingOrder = -65;
            f.transform.localScale = new Vector3(0.22f, 0.22f, 1f);
            d.flies[i] = sr;
            d.seed[i] = Random.Range(0f, 20f);
            d.home[i] = new Vector2(Random.Range(-9f, 9f), Random.Range(-3.3f, 0.6f));
        }

        d.Snap(startPhase);
        return d;
    }

    public void Register(SpriteRenderer[] rs)
    {
        for (int i = 0; i < rs.Length; i++) tinted.Add(rs[i]);
    }

    public void SetTarget(int p) { target = Mathf.Clamp(p, 0, GameConfig.PhaseCount - 1); }

    public void Snap(int p)
    {
        target = Mathf.Clamp(p, 0, GameConfig.PhaseCount - 1);
        phase = target;
        Apply();
    }

    void Update()
    {
        phase = Mathf.MoveTowards(phase, target, GameConfig.PhaseBlendSpeed * Time.deltaTime);
        Apply();
    }

    void Apply()
    {
        int k = Mathf.Min(GameConfig.PhaseCount - 1, Mathf.FloorToInt(phase));
        float f = Mathf.Clamp01(phase - k);
        for (int i = 0; i < skies.Length; i++)
        {
            float a = 0f;
            if (i == k) a = 1f;
            else if (i == k + 1) a = f;
            skies[i].color = new Color(1f, 1f, 1f, a);
        }

        Color tint = Color.Lerp(tints[k], tints[Mathf.Min(k + 1, GameConfig.PhaseCount - 1)], f);
        for (int i = 0; i < tinted.Count; i++)
        {
            if (tinted[i] != null) tinted[i].color = tint;
        }
        PipeTint = Color.Lerp(tint, Color.white, 0.3f);

        float night = Mathf.Clamp01(phase - 2f);
        float t = Time.time;
        stars.color = new Color(1f, 1f, 1f, night * (0.55f + 0.45f * Mathf.Sin(t * 2.2f)));
        for (int i = 0; i < flies.Length; i++)
        {
            bool on = night > 0.01f;
            flies[i].enabled = on;
            if (!on) continue;
            float s = seed[i];
            Vector3 p = new Vector3(home[i].x + Mathf.Sin(t * 0.7f + s) * 0.7f, home[i].y + Mathf.Cos(t * 0.9f + s * 1.3f) * 0.45f, 0f);
            flies[i].transform.position = p;
            float blink = 0.35f + 0.65f * (0.5f + 0.5f * Mathf.Sin(t * 3f + s * 7f));
            flies[i].color = new Color(0.82f, 1f, 0.45f, night * blink);
        }
    }
}
