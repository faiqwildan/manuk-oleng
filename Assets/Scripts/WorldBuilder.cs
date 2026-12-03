using UnityEngine;

/// <summary>Menjaga langit selalu menutupi layar untuk berbagai rasio aspek.</summary>
public class SkyFitter : MonoBehaviour
{
    public Camera cam;
    float spriteW = 19.2f;

    public void Init(Camera c, float width) { cam = c; spriteW = width; }

    void LateUpdate()
    {
        if (cam == null) return;
        float needW = cam.orthographicSize * 2f * cam.aspect;
        float s = Mathf.Max(needW / spriteW, 1f);
        transform.localScale = new Vector3(s, s, 1f);
    }
}

/// <summary>Membangun latar pedesaan Jawa: langit dinamis, awan, gunung, desa + joglo, sawah, dan tanah.</summary>
public static class WorldBuilder
{
    public static DayNight Build(Camera cam, int startPhase)
    {
        GameObject root = new GameObject("World");
        DayNight dn = DayNight.Create(root.transform, cam, startPhase);

        dn.Register(ScrollingLayer.Create(root.transform, "bg_clouds", 1.7f, 0.05f, -90).Renderers);
        dn.Register(ScrollingLayer.Create(root.transform, "bg_mountains", -2.1f, 0.10f, -80).Renderers);
        dn.Register(ScrollingLayer.Create(root.transform, "bg_village", -2.55f, 0.25f, -70).Renderers);
        dn.Register(ScrollingLayer.Create(root.transform, "bg_sawah", -3.9f, 0.55f, -60).Renderers);
        dn.Register(ScrollingLayer.Create(root.transform, "bg_ground", -5f, 1.0f, 5).Renderers);
        dn.Snap(startPhase);
        return dn;
    }
}
