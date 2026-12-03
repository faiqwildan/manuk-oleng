using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>Transisi scene: tirai batik meluncur menutup dan membuka layar.</summary>
public class ScreenFader : MonoBehaviour
{
    RectTransform curtain;
    RectTransform canvasRect;
    Image img;
    bool busy;

    public static ScreenFader Create()
    {
        Canvas c = UIFactory.CreateCanvas("FaderCanvas", 500);
        ScreenFader f = c.gameObject.AddComponent<ScreenFader>();
        f.canvasRect = c.GetComponent<RectTransform>();
        RectTransform rt = UIFactory.NewRect("Curtain", c.transform);
        UIFactory.Stretch(rt);
        f.img = rt.gameObject.AddComponent<Image>();
        f.img.sprite = AssetLoader.GetSprite("ui_curtain");
        f.img.type = Image.Type.Simple;
        f.img.raycastTarget = true;
        f.curtain = rt;
        f.StartCoroutine(f.Slide(0f, 1f, 0.75f, null));     // buka tirai (geser ke kanan)
        return f;
    }

    public void LoadScene(string sceneName)
    {
        if (busy) return;
        busy = true;
        curtain.gameObject.SetActive(true);
        img.raycastTarget = true;
        StartCoroutine(Slide(-1f, 0f, 0.55f, sceneName));    // tutup tirai (masuk dari kiri)
    }

    IEnumerator Slide(float from, float to, float duration, string sceneName)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duration);
            k = k * k * (3f - 2f * k);
            SetPos(Mathf.Lerp(from, to, k));
            yield return null;
        }
        SetPos(to);
        if (sceneName != null)
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            img.raycastTarget = false;
            curtain.gameObject.SetActive(false);
        }
    }

    void SetPos(float n)
    {
        float w = canvasRect.rect.width;
        curtain.anchoredPosition = new Vector2(n * w, 0f);
    }
}
