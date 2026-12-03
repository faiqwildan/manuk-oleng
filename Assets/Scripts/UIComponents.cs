using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Animasi tombol: membesar saat disorot, mengecil saat ditekan, memantul (spring) saat dilepas.</summary>
public class UIButtonFx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    bool over;
    bool down;
    float s = 1f;
    float v;

    public void OnPointerEnter(PointerEventData e) { over = true; }
    public void OnPointerExit(PointerEventData e) { over = false; down = false; }
    public void OnPointerDown(PointerEventData e) { down = true; }
    public void OnPointerUp(PointerEventData e) { down = false; }

    void OnEnable()
    {
        s = 1f;
        v = 0f;
        transform.localScale = Vector3.one;
    }

    void OnDisable()
    {
        over = false;
        down = false;
        transform.localScale = Vector3.one;
    }

    void Update()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.033f);
        float target = down ? 0.9f : (over ? 1.06f : 1f);
        v += (target - s) * 420f * dt;
        v *= Mathf.Max(0f, 1f - 14f * dt);
        s += v * dt;
        transform.localScale = new Vector3(s, s, 1f);
    }
}

/// <summary>Animasi muncul (pop + fade) untuk panel setiap kali diaktifkan. Memakai waktu tak-terskala.</summary>
public class UIPop : MonoBehaviour
{
    float t = 1f;
    CanvasGroup cg;

    void OnEnable()
    {
        t = 0f;
        cg = GetComponent<CanvasGroup>();
        if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        transform.localScale = new Vector3(0.05f, 0.05f, 1f);
    }

    void Update()
    {
        if (t >= 1f) return;
        t += Time.unscaledDeltaTime / 0.3f;
        float k = Mathf.Clamp01(t) - 1f;
        float e = 1f + 2.2f * k * k * k + 1.2f * k * k;
        transform.localScale = new Vector3(e, e, 1f);
        cg.alpha = Mathf.Clamp01(t * 3f);
    }
}

/// <summary>Elemen UI meluncur masuk dari offset tertentu dengan jeda (untuk transisi menu).</summary>
public class UISlideIn : MonoBehaviour
{
    public Vector2 offset = new Vector2(500f, 0f);
    public float delay;
    RectTransform rt;
    Vector2 target;
    bool init;
    float t;

    void OnEnable()
    {
        rt = GetComponent<RectTransform>();
        if (!init) { target = rt.anchoredPosition; init = true; }
        t = -delay;
        rt.anchoredPosition = target + offset;
    }

    void Update()
    {
        if (t >= 0.45f) return;
        t += Time.unscaledDeltaTime;
        if (t < 0f) return;
        float k = Mathf.Clamp01(t / 0.45f) - 1f;
        float e = 1f + 1.9f * k * k * k + 0.9f * k * k;
        rt.anchoredPosition = target + offset * (1f - e);
    }
}
