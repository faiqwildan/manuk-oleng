using UnityEngine;

public enum PickupType { Coin, Shield, Magnet, Slow }

/// <summary>Koin atau power-up yang bergerak bersama dunia. Pengambilan diproses oleh GameController.</summary>
public class Pickup : MonoBehaviour
{
    public static Transform MagnetTarget;
    public static bool MagnetOn;

    public PickupType Type;

    SpriteRenderer sr;
    SpriteRenderer glow;
    Sprite[] coinFrames;
    float t;
    float baseY;
    bool attracted;

    public static Pickup Create(PickupType type, Vector3 pos)
    {
        GameObject prefab = Resources.Load<GameObject>("Prefabs/Pickup");
        GameObject go;
        if (prefab != null)
        {
            go = (GameObject)Instantiate(prefab);
        }
        else
        {
            go = new GameObject("Pickup");
            go.AddComponent<SpriteRenderer>();
            go.AddComponent<Pickup>();
        }
        go.name = type.ToString();
        Pickup p = go.GetComponent<Pickup>();
        if (p == null) p = go.AddComponent<Pickup>();
        p.Init(type, pos);
        return p;
    }

    void Init(PickupType type, Vector3 pos)
    {
        Type = type;
        transform.position = pos;
        baseY = pos.y;
        t = Random.Range(0f, 6f);
        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 6;

        if (type == PickupType.Coin)
        {
            coinFrames = new Sprite[]
            {
                AssetLoader.GetSprite("coin_0"), AssetLoader.GetSprite("coin_1"),
                AssetLoader.GetSprite("coin_2"), AssetLoader.GetSprite("coin_3")
            };
            sr.sprite = coinFrames[0];
            transform.localScale = new Vector3(0.9f, 0.9f, 1f);
        }
        else
        {
            string icon = type == PickupType.Shield ? "pu_shield" : (type == PickupType.Magnet ? "pu_magnet" : "pu_slow");
            sr.sprite = AssetLoader.GetSprite(icon);
            transform.localScale = new Vector3(0.8f, 0.8f, 1f);

            GameObject g = new GameObject("Glow");
            g.transform.SetParent(transform, false);
            glow = g.AddComponent<SpriteRenderer>();
            glow.sprite = AssetLoader.GetSprite("fx_glow");
            glow.sortingOrder = 5;
            g.transform.localScale = new Vector3(2.4f, 2.4f, 1f);
            glow.color = GlowColor(type);
        }
    }

    public static Color GlowColor(PickupType type)
    {
        if (type == PickupType.Shield) return new Color(0.45f, 0.7f, 1f, 0.8f);
        if (type == PickupType.Magnet) return new Color(1f, 0.4f, 0.4f, 0.8f);
        return new Color(0.7f, 0.5f, 1f, 0.8f);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        t += dt;
        Vector3 p = transform.position;
        p.x -= PipePair.Speed * dt;

        if (Type == PickupType.Coin && MagnetOn && MagnetTarget != null)
        {
            Vector3 d = MagnetTarget.position - p;
            d.z = 0f;
            float dist = d.magnitude;
            if (attracted || dist < GameConfig.MagnetRadius)
            {
                attracted = true;
                float sp = 9f + 16f / (dist + 0.6f);
                p += d.normalized * Mathf.Min(dist, sp * dt);
                baseY = p.y;
            }
        }
        else
        {
            attracted = false;
        }

        if (!attracted) p.y = baseY + Mathf.Sin(t * 3f) * 0.12f;
        transform.position = p;

        if (Type == PickupType.Coin)
        {
            sr.sprite = coinFrames[((int)(t * 10f)) % 4];
        }
        else
        {
            float pulse = 0.8f + 0.07f * Mathf.Sin(t * 5f);
            transform.localScale = new Vector3(pulse, pulse, 1f);
            glow.transform.localScale = new Vector3(2.2f + 0.4f * Mathf.Sin(t * 4f), 2.2f + 0.4f * Mathf.Sin(t * 4f), 1f);
            Color gc = GlowColor(Type);
            gc.a = 0.55f + 0.3f * Mathf.Sin(t * 4f);
            glow.color = gc;
        }
    }
}
