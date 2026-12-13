using UnityEngine;

// Plays the sounds and the night music.
// Other scripts call the static methods, for example AudioManager.PlayClick().
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioClip sheepLost;
    public AudioClip oilPickup;
    public AudioClip click;
    public AudioClip win;
    public AudioClip lose;
    public AudioClip nightMusic;
    
    [Range(0f, 1f)]
    public float musicVolume = 0.3f;
    AudioSource sfx;
    AudioSource music;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // the volume is saved by the settings screen (key "volume")
        AudioListener.volume = PlayerPrefs.GetFloat("volume", 1f);

        sfx = gameObject.AddComponent<AudioSource>();
        music = gameObject.AddComponent<AudioSource>();
        music.clip = nightMusic;
        music.loop = true;
        music.volume = musicVolume;
        if (nightMusic != null) music.Play();
    }

    void Play(AudioClip clip)
    {
        if (clip != null && sfx != null) sfx.PlayOneShot(clip);
    }

    // static helpers, they do nothing if there is no AudioManager in the scene
    public static void PlaySheepLost() { if (Instance != null) Instance.Play(Instance.sheepLost); }
    public static void PlayOil()       { if (Instance != null) Instance.Play(Instance.oilPickup); }
    public static void PlayClick()     { if (Instance != null) Instance.Play(Instance.click); }
    public static void PlayWin()       { if (Instance != null) Instance.Play(Instance.win); }
    public static void PlayLose()      { if (Instance != null) Instance.Play(Instance.lose); }
}
