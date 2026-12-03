using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Sistem partikel ringan berbasis SpriteRenderer (tanpa material/shader khusus, aman untuk Unity 5.6).
/// Dipakai untuk kepakan sayap, koin, power-up, dan efek tabrakan.
/// </summary>
public class ParticleFx : MonoBehaviour
{
    class P
    {
        public Transform t;
        public SpriteRenderer sr;
        public Vector2 vel;
        public float life;
        public float max;
        public float grav;
        public float s0;
        public float s1;
        public float spin;
        public float scroll;
        public Color c0;
        public Color c1;
    }

    const int MaxParticles = 240;
    static ParticleFx inst;
    List<P> active = new List<P>();
    Stack<P> pool = new Stack<P>();

    static ParticleFx Get()
    {
        if (inst == null)
        {
            GameObject go = new GameObject("ParticleFx");
            inst = go.AddComponent<ParticleFx>();
        }
        return inst;
    }

    /// <summary>Satu partikel. scroll = 1 berarti ikut bergeser ke kiri bersama dunia.</summary>
    public static void Emit(string sprite, Vector3 pos, Vector2 vel, float life, float s0, float s1,
                            Color c0, Color c1, float gravity, float spin, float scroll)
    {
        ParticleFx fx = Get();
        if (fx.active.Count >= MaxParticles) return;
        P p;
        if (fx.pool.Count > 0)
        {
            p = fx.pool.Pop();
        }
        else
        {
            p = new P();
            GameObject go = new GameObject("p");
            go.transform.SetParent(fx.transform, false);
            p.t = go.transform;
            p.sr = go.AddComponent<SpriteRenderer>();
            p.sr.sortingOrder = 20;
        }
        p.sr.sprite = AssetLoader.GetSprite(sprite);
        p.t.position = pos;
        p.t.localScale = new Vector3(s0, s0, 1f);
        p.t.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        p.sr.color = c0;
        p.sr.enabled = true;
        p.vel = vel;
        p.life = life;
        p.max = life;
        p.s0 = s0;
        p.s1 = s1;
        p.c0 = c0;
        p.c1 = c1;
        p.grav = gravity;
        p.spin = spin;
        p.scroll = scroll;
        fx.active.Add(p);
    }

    /// <summary>Semburan partikel ke segala arah.</summary>
    public static void Burst(string sprite, Vector3 pos, int count, float speedMin, float speedMax, float life,
                             float s0, float s1, Color c0, Color c1, float gravity)
    {
        for (int i = 0; i < count; i++)
        {
            float a = Random.Range(0f, Mathf.PI * 2f);
            float sp = Random.Range(speedMin, speedMax);
            Vector2 v = new Vector2(Mathf.Cos(a) * sp, Mathf.Sin(a) * sp);
            Emit(sprite, pos, v, life * Random.Range(0.75f, 1.15f), s0, s1, c0, c1, gravity, Random.Range(-240f, 240f), 0f);
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;
        for (int i = active.Count - 1; i >= 0; i--)
        {
            P p = active[i];
            p.life -= dt;
            if (p.life <= 0f)
            {
                p.sr.enabled = false;
                active.RemoveAt(i);
                pool.Push(p);
                continue;
            }
            float k = 1f - p.life / p.max;
            p.vel.y += p.grav * dt;
            Vector3 pos = p.t.position;
            pos.x += p.vel.x * dt - PipePair.Speed * p.scroll * dt;
            pos.y += p.vel.y * dt;
            p.t.position = pos;
            float sc = Mathf.Lerp(p.s0, p.s1, k);
            p.t.localScale = new Vector3(sc, sc, 1f);
            p.t.Rotate(0f, 0f, p.spin * dt);
            p.sr.color = Color.Lerp(p.c0, p.c1, k);
        }
    }
}
