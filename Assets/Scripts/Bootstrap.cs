using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Titik masuk setiap scene. Scene MainMenu dan Gameplay hanya berisi objek "Bootstrap" ini;
/// seluruh dunia, UI, dan logika dibangun dari kode. Jika objek ini hilang dari scene,
/// hook RuntimeInitializeOnLoadMethod akan membuatnya otomatis.
/// </summary>
public class Bootstrap : MonoBehaviour
{
    bool built;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Hook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        EnsureForCurrentScene();
    }

    static void OnSceneLoaded(Scene s, LoadSceneMode m)
    {
        EnsureForCurrentScene();
    }

    static void EnsureForCurrentScene()
    {
        string n = SceneManager.GetActiveScene().name;
        if (n != GameConfig.SceneMenu && n != GameConfig.SceneGame) return;
        if (FindObjectOfType<Bootstrap>() != null) return;
        new GameObject("Bootstrap").AddComponent<Bootstrap>();
    }

    void Awake()
    {
        if (built) return;
        built = true;
        Time.timeScale = 1f;
        AudioManager.Ensure();
        SetupCamera();

        if (SceneManager.GetActiveScene().name == GameConfig.SceneGame)
            gameObject.AddComponent<GameController>().Build();
        else
            gameObject.AddComponent<MenuController>().Build();
    }

    static Camera SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
            if (Object.FindObjectOfType<AudioListener>() == null) go.AddComponent<AudioListener>();
        }
        cam.orthographic = true;
        cam.orthographicSize = GameConfig.CameraSize;
        cam.transform.position = new Vector3(0f, 0f, -10f);
        cam.transform.rotation = Quaternion.identity;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.55f, 0.78f, 0.9f, 1f);
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 50f;
        return cam;
    }
}
