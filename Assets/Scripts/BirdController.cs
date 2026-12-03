using UnityEngine;

/// <summary>Burung Manuk Oleng: gravitasi, kepakan, animasi frame, skin, perisai, aura magnet, dan efek partikel.</summary>
public class BirdController : MonoBehaviour
{
    public bool Flying;     // fisika aktif
    public bool Alive = true;
    public bool Landed;
    public float Velocity;
    public float Invulnerable;     // detik kebal tersisa (setelah perisai pecah)
    public bool HasShield;
    public bool HasMagnet;

    SpriteRenderer sr;
    Sprite[] frames;
    int skin;
    float animT;
    float hoverT;
    float baseY;
    float fxT;
    SpriteRenderer shieldSr;
    SpriteRenderer magnetSr;
    static readonly int[] sequence = { 0, 1, 2, 1 };

    public static BirdController Create(Vector3 pos, float scale)
    {
        GameObject prefab = Resources.Load<GameObject>("Prefabs/Bird");
        GameObject go;
        if (prefab != null)
        {
            go = (GameObject)Instantiate(prefab);
        }
        else
        {
            go = new GameObject("Bird");
            go.AddComponent<SpriteRenderer>();
            go.AddComponent<BirdController>();
        }
        go.name = "Bird";
        BirdController b = go.GetComponent<BirdController>();
        if (b == null) b = go.AddComponent<BirdController>();
        b.Init(pos, scale);
        return b;
    }

    void Init(Vector3 pos, float scale)
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 10;
        transform.position = pos;
        transform.localScale = new Vector3(scale, scale, 1f);
        baseY = pos.y;
        SetSkin(SaveData.SelectedSkin);
    }

    /// <summary>Ganti tampilan burung (3 frame animasi sayap dari katalog skin).</summary>
    public void SetSkin(int id)
    {
        skin = id;
        frames = new Sprite[]
        {
            SkinCatalog.Frame(id, 0), SkinCatalog.Frame(id, 1), SkinCatalog.Frame(id, 2)
        };
        if (sr != null) sr.sprite = frames[1];
    }

    public void StartFlying() { Flying = true; }

    public void Flap()
    {
        if (!Alive) return;
        Velocity = GameConfig.FlapVelocity;
        animT = 0f;
        AudioManager.Sfx("sfx_flap", 0.9f);
        // partikel kepakan: embusan kecil di belakang burung + bulu sesekali
        Vector3 p = transform.position + new Vector3(-0.45f, -0.18f, 0f);
        for (int i = 0; i < 3; i++)
        {
            Vector2 v = new Vector2(Random.Range(-1.6f, -0.4f), Random.Range(-1.4f, 0.2f));
            ParticleFx.Emit("fx_puff", p, v, 0.45f, 0.35f, 0.9f, new Color(1f, 1f, 1f, 0.7f), new Color(1f, 1f, 1f, 0f), 0f, 0f, 0.6f);
        }
        if (Random.value < 0.35f)
            ParticleFx.Emit("fx_feather", p, new Vector2(Random.Range(-1.5f, -0.5f), Random.Range(-2f, -0.5f)), 0.8f, 0.35f, 0.3f,
                            new Color(1f, 0.95f, 0.75f, 0.9f), new Color(1f, 0.95f, 0.75f, 0f), -2f, Random.Range(-180f, 180f), 0.6f);
    }

    public void Die(bool hitGround)
    {
        Alive = false;
        sr.color = Color.white;
        sr.sprite = frames[1];
        Velocity = hitGround ? 0f : 3.2f;   // memantul kecil saat menabrak tiang
        SetShield(false);
        SetMagnet(false);
        Vector3 p = transform.position;
        ParticleFx.Burst("fx_feather", p, 10, 2f, 5.5f, 1.0f, 0.5f, 0.35f, new Color(1f, 0.95f, 0.7f, 1f), new Color(1f, 0.95f, 0.7f, 0f), -7f);
        ParticleFx.Burst("fx_spark", p, 8, 2.5f, 6f, 0.55f, 0.6f, 0.1f, new Color(1f, 0.85f, 0.3f, 1f), new Color(1f, 0.3f, 0.1f, 0f), 0f);
        ParticleFx.Emit("fx_ring", p, Vector2.zero, 0.5f, 0.4f, 3.6f, new Color(1f, 1f, 1f, 0.9f), new Color(1f, 0.8f, 0.4f, 0f), 0f, 0f, 0f);
    }

    public void Land()
    {
        Landed = true;
        Velocity = 0f;
        Vector3 p = transform.position;
        p.y = GameConfig.GroundTop + 0.42f;
        transform.position = p;
        transform.rotation = Quaternion.Euler(0f, 0f, -80f);
    }

    public void SetShield(bool on)
    {
        HasShield = on;
        if (on && shieldSr == null) shieldSr = MakeAura("Shield", "fx_shield", 0.66f, 11);
        if (shieldSr != null) shieldSr.gameObject.SetActive(on);
    }

    public void SetMagnet(bool on)
    {
        HasMagnet = on;
        if (on && magnetSr == null) magnetSr = MakeAura("MagnetAura", "fx_magnet", 0.95f, 9);
        if (magnetSr != null) magnetSr.gameObject.SetActive(on);
    }

    SpriteRenderer MakeAura(string name, string sprite, float scale, int order)
    {
        GameObject g = new GameObject(name);
        g.transform.SetParent(transform, false);
        g.transform.localScale = new Vector3(scale, scale, 1f);
        SpriteRenderer s = g.AddComponent<SpriteRenderer>();
        s.sprite = AssetLoader.GetSprite(sprite);
        s.sortingOrder = order;
        return s;
    }

    /// <summary>Perisai pecah: efek visual + suara, burung kebal sesaat.</summary>
    public void BreakShield()
    {
        SetShield(false);
        Invulnerable = GameConfig.ShieldGrace;
        AudioManager.Sfx("sfx_shield", 1f);
        Vector3 p = transform.position;
        ParticleFx.Burst("fx_spark", p, 12, 3f, 7f, 0.6f, 0.55f, 0.1f, new Color(0.6f, 0.85f, 1f, 1f), new Color(1f, 0.9f, 0.4f, 0f), 0f);
        ParticleFx.Emit("fx_ring", p, Vector2.zero, 0.45f, 0.5f, 4f, new Color(0.6f, 0.85f, 1f, 0.95f), new Color(0.6f, 0.85f, 1f, 0f), 0f, 0f, 0f);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        fxT += dt;

        if (Alive)
        {
            animT += dt * (Flying ? 14f : 9f);
            sr.sprite = frames[sequence[((int)animT) % 4]];
        }

        // kebal: berkedip
        if (Invulnerable > 0f)
        {
            Invulnerable -= dt;
            float a = (Mathf.Sin(fxT * 38f) > 0f) ? 0.4f : 1f;
            sr.color = new Color(1f, 1f, 1f, Invulnerable > 0f ? a : 1f);
        }
        else if (sr.color.a < 1f && Alive)
        {
            sr.color = Color.white;
        }

        // aura
        if (shieldSr != null && HasShield)
        {
            float s = 0.66f + 0.03f * Mathf.Sin(fxT * 6f);
            shieldSr.transform.localScale = new Vector3(s, s, 1f);
            shieldSr.transform.rotation = Quaternion.identity;
        }
        if (magnetSr != null && HasMagnet)
        {
            magnetSr.transform.Rotate(0f, 0f, -140f * dt);
            float s2 = 0.95f + 0.05f * Mathf.Sin(fxT * 5f);
            magnetSr.transform.localScale = new Vector3(s2, s2, 1f);
        }

        if (!Flying)
        {
            hoverT += dt;
            Vector3 hp = transform.position;
            hp.y = baseY + Mathf.Sin(hoverT * 4f) * 0.14f * transform.localScale.y;
            transform.position = hp;
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(hoverT * 4f + 1f) * 5f);
            return;
        }
        if (Landed) return;

        Velocity += GameConfig.Gravity * dt;
        if (Velocity < GameConfig.MaxFall) Velocity = GameConfig.MaxFall;
        Vector3 pos = transform.position;
        pos.y += Velocity * dt;
        float top = GameConfig.CeilingY - 0.4f;
        if (pos.y > top) { pos.y = top; if (Velocity > 0f) Velocity = 0f; }
        transform.position = pos;

        float target = Alive ? Mathf.Clamp(Velocity * 5f, -65f, 30f) : -90f;
        float z = Mathf.LerpAngle(transform.eulerAngles.z, target, Mathf.Clamp01(dt * (Alive ? 10f : 6f)));
        transform.rotation = Quaternion.Euler(0f, 0f, z);
    }
}
