using UnityEngine;

/// <summary>Layer latar yang bergulir tanpa putus (parallax). Kecepatan = WorldSpeed * factor.</summary>
public class ScrollingLayer : MonoBehaviour
{
    public static float WorldSpeed = 2f;

    float factor = 1f;
    float spacing = 19f;
    float offset;
    float bottomY;
    Transform[] tiles;
    public SpriteRenderer[] Renderers;

    public static ScrollingLayer Create(Transform parent, string spriteName, float bottomY, float factor, int order)
    {
        GameObject go = new GameObject("Layer_" + spriteName);
        go.transform.SetParent(parent, false);
        ScrollingLayer l = go.AddComponent<ScrollingLayer>();
        l.factor = factor;
        l.bottomY = bottomY;
        Sprite sp = AssetLoader.GetSprite(spriteName);
        float w = sp.bounds.size.x;
        l.spacing = w - 0.01f;      // sedikit tumpang tindih agar tidak ada garis celah
        l.tiles = new Transform[4];
        l.Renderers = new SpriteRenderer[4];
        for (int i = 0; i < l.tiles.Length; i++)
        {
            GameObject t = new GameObject("Tile" + i);
            t.transform.SetParent(go.transform, false);
            SpriteRenderer sr = t.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sortingOrder = order;
            l.tiles[i] = t.transform;
            l.Renderers[i] = sr;
        }
        l.Layout();
        return l;
    }

    void Layout()
    {
        for (int i = 0; i < tiles.Length; i++)
            tiles[i].localPosition = new Vector3((i - 1) * spacing - offset, bottomY, 0f);
    }

    void Update()
    {
        offset += WorldSpeed * factor * Time.deltaTime;
        if (offset >= spacing) offset -= spacing;
        Layout();
    }
}
