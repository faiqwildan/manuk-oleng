using UnityEngine;

/// <summary>Sepasang tiang batik (atas + bawah) dengan celah. Tabrakan dihitung manual (lingkaran vs kotak).</summary>
public class PipePair : MonoBehaviour
{
    public static float Speed;

    public float GapCenter;
    public float GapSize;
    public bool Scored;

    const float CapH = 0.8f;
    const float CapHalf = 0.82f;
    const float BodyHalf = 0.60f;

    Transform lower;
    Transform upper;
    SpriteRenderer[] rends;
    Color lastTint = new Color(0f, 0f, 0f, 0f);

    public static PipePair Create(float x, float gapCenter, float gapSize, string style)
    {
        GameObject prefab = Resources.Load<GameObject>("Prefabs/PipePair");
        GameObject go;
        if (prefab != null)
        {
            go = (GameObject)Instantiate(prefab);
        }
        else
        {
            go = new GameObject("PipePair");
            BuildHierarchy(go.transform);
        }
        go.name = "PipePair";
        PipePair p = go.GetComponent<PipePair>();
        if (p == null) p = go.AddComponent<PipePair>();
        p.Setup(x, gapCenter, gapSize, style);
        return p;
    }

    /// <summary>Struktur: PipePair/{Lower,Upper}/{Cap,Body}. Dipakai juga oleh Editor untuk membuat prefab.</summary>
    public static void BuildHierarchy(Transform root)
    {
        MakePipe(root, "Lower", 1f);
        MakePipe(root, "Upper", -1f);   // skala Y negatif = tiang terbalik
    }

    static void MakePipe(Transform root, string name, float sy)
    {
        GameObject g = new GameObject(name);
        g.transform.SetParent(root, false);
        g.transform.localScale = new Vector3(1f, sy, 1f);

        GameObject cap = new GameObject("Cap");
        cap.transform.SetParent(g.transform, false);
        cap.AddComponent<SpriteRenderer>().sortingOrder = 2;

        GameObject body = new GameObject("Body");
        body.transform.SetParent(g.transform, false);
        body.transform.localPosition = new Vector3(0f, -(CapH - 0.04f), 0f);
        body.AddComponent<SpriteRenderer>().sortingOrder = 1;
    }

    static void ApplyStyle(Transform pipe, string style)
    {
        pipe.Find("Cap").GetComponent<SpriteRenderer>().sprite = AssetLoader.GetSprite("pipe_cap_" + style);
        pipe.Find("Body").GetComponent<SpriteRenderer>().sprite = AssetLoader.GetSprite("pipe_body_" + style);
    }

    void Setup(float x, float gapCenter, float gapSize, string style)
    {
        lower = transform.Find("Lower");
        upper = transform.Find("Upper");
        if (lower == null || upper == null)
        {
            BuildHierarchy(transform);
            lower = transform.Find("Lower");
            upper = transform.Find("Upper");
        }
        GapCenter = gapCenter;
        GapSize = gapSize;
        Scored = false;
        ApplyStyle(lower, style);
        ApplyStyle(upper, style);
        rends = GetComponentsInChildren<SpriteRenderer>();
        lastTint = new Color(0f, 0f, 0f, 0f);
        lower.localPosition = new Vector3(0f, gapCenter - gapSize * 0.5f, 0f);
        upper.localPosition = new Vector3(0f, gapCenter + gapSize * 0.5f, 0f);
        transform.position = new Vector3(x, 0f, 0f);
    }

    public float RightEdge { get { return transform.position.x + CapHalf; } }

    void Update()
    {
        Vector3 p = transform.position;
        p.x -= Speed * Time.deltaTime;
        transform.position = p;
        Color tint = DayNight.PipeTint;
        if (rends != null && tint != lastTint)
        {
            lastTint = tint;
            for (int i = 0; i < rends.Length; i++) rends[i].color = tint;
        }
    }

    public bool Hits(Vector2 c, float r)
    {
        float x = transform.position.x;
        float gb = GapCenter - GapSize * 0.5f;
        float gt = GapCenter + GapSize * 0.5f;
        if (CircleHitsRect(c, r, x - CapHalf, gb - CapH, x + CapHalf, gb)) return true;
        if (CircleHitsRect(c, r, x - BodyHalf, gb - 30f, x + BodyHalf, gb - CapH)) return true;
        if (CircleHitsRect(c, r, x - CapHalf, gt, x + CapHalf, gt + CapH)) return true;
        if (CircleHitsRect(c, r, x - BodyHalf, gt + CapH, x + BodyHalf, gt + 30f)) return true;
        return false;
    }

    static bool CircleHitsRect(Vector2 c, float r, float minX, float minY, float maxX, float maxY)
    {
        float cx = Mathf.Clamp(c.x, minX, maxX);
        float cy = Mathf.Clamp(c.y, minY, maxY);
        float dx = c.x - cx;
        float dy = c.y - cy;
        return dx * dx + dy * dy < r * r;
    }
}
