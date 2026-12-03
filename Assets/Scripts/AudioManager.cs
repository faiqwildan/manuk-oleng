using UnityEngine;

/// <summary>Singleton audio: musik latar dengan crossfade, pitch musik (slow-motion), dan efek suara.</summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    AudioSource[] music = new AudioSource[2];
    float[] mv = new float[2];
    int cur;
    AudioSource sfx;
    string currentMusic = "";
    float pitch = 1f;
    float pitchTarget = 1f;

    public static AudioManager Ensure()
    {
        if (Instance == null)
        {
            GameObject go = new GameObject("AudioManager");
            go.AddComponent<AudioManager>();   // Awake mengisi Instance
            DontDestroyOnLoad(go);
        }
        return Instance;
    }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        for (int i = 0; i < 2; i++)
        {
            music[i] = gameObject.AddComponent<AudioSource>();
            music[i].loop = true;
            music[i].playOnAwake = false;
            music[i].volume = 0f;
        }
        sfx = gameObject.AddComponent<AudioSource>();
        sfx.loop = false;
        sfx.playOnAwake = false;
        sfx.volume = SaveData.SfxVolume;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        pitch = Mathf.MoveTowards(pitch, pitchTarget, dt * 1.5f);
        for (int i = 0; i < 2; i++)
        {
            float target = (i == cur) ? 1f : 0f;
            mv[i] = Mathf.MoveTowards(mv[i], target, dt / 1.4f);
            music[i].volume = mv[i] * SaveData.MusicVolume;
            music[i].pitch = pitch;
            if (i != cur && mv[i] <= 0f && music[i].isPlaying) music[i].Stop();
        }
    }

    /// <summary>Putar musik; bila sudah ada musik lain, terjadi crossfade.</summary>
    public void PlayMusic(string clipName)
    {
        if (currentMusic == clipName && music[cur].isPlaying) return;
        AudioClip c = AssetLoader.GetClip(clipName);
        if (c == null) return;
        int next = 1 - cur;
        music[next].clip = c;
        music[next].loop = true;
        mv[next] = 0f;
        music[next].volume = 0f;
        music[next].Play();
        cur = next;
        currentMusic = clipName;
    }

    public void SetMusicPitch(float p) { pitchTarget = p; }

    public void SetMusicVolume(float v) { SaveData.MusicVolume = v; }

    public void SetSfxVolume(float v)
    {
        SaveData.SfxVolume = v;
        sfx.volume = SaveData.SfxVolume;
    }

    /// <summary>Mainkan efek suara; aman dipanggil walau AudioManager belum ada.</summary>
    public static void Sfx(string clipName, float volume)
    {
        if (Instance == null) return;
        AudioClip c = AssetLoader.GetClip(clipName);
        if (c != null) Instance.sfx.PlayOneShot(c, volume);
    }
}
