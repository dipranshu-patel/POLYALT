using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioClip backgroundMusic;
    [Range(0f, 1f)]
    public float volume = 0.1f;

    [HideInInspector] public float sfxVolume = 1f;
    [HideInInspector] public bool sfxMuted = false;

    private AudioSource bgmSource;
    private AudioSource sfxSource;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (PlayerPrefs.HasKey("Setting_BGM"))
            volume = PlayerPrefs.GetFloat("Setting_BGM");

        sfxVolume = PlayerPrefs.GetFloat("Setting_SFX", 1f);
        sfxMuted = PlayerPrefs.GetInt("Setting_SFXMuted", 0) == 1;

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.clip = backgroundMusic;
        bgmSource.loop = true;
        bgmSource.spatialBlend = 0f;
        bgmSource.volume = volume;
        if (backgroundMusic != null)
            bgmSource.Play();

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.spatialBlend = 0f;
    }

    public static void PlaySFX(AudioClip clip, Vector3 position)
    {
        if (clip == null) return;

        if (Instance != null)
        {
            if (Instance.sfxMuted || Instance.sfxVolume <= 0f) return;
            Instance.sfxSource.PlayOneShot(clip, Instance.sfxVolume);
        }
        else
        {
            if (PlayerPrefs.GetInt("Setting_SFXMuted", 0) == 1) return;
            float vol = PlayerPrefs.GetFloat("Setting_SFX", 1f);
            Vector3 listenerPos = Camera.main != null ? Camera.main.transform.position : position;
            AudioSource.PlayClipAtPoint(clip, listenerPos, vol);
        }
    }

    public void SetBGMVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        if (bgmSource != null)
            bgmSource.volume = volume;
    }

    public void SetSFXVolume(float newVolume)
    {
        sfxVolume = Mathf.Clamp01(newVolume);
    }

    public void SetSFXMuted(bool muted)
    {
        sfxMuted = muted;
    }
}
