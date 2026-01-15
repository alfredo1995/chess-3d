using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Sound Effects")]
    public AudioClip moveSound;
    public AudioClip captureSound;
    public AudioClip selectSound;

    [Header("Background Music")]
    public AudioClip menuMusic;

    [Header("Audio Sources")]
    private AudioSource sfxSource;
    private AudioSource musicSource;

    [Header("Settings")]
    private bool isSfxMuted = false;
    private bool isMusicMuted = false;
    private float musicVolume = 0.7f;

    private const string SFX_MUTE_PREF_KEY = "SfxMuted";
    private const string MUSIC_MUTE_PREF_KEY = "MusicMuted";
    private const string MUSIC_VOLUME_PREF_KEY = "MusicVolume";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.spatialBlend = 0f;
        musicSource.loop = true;

        LoadMutePreferences();
    }

    private void Start()
    {
        Debug.Log($"AudioManager Start - Estado: {(GameStateManager.Instance != null ? GameStateManager.Instance.CurrentState.ToString() : "GameStateManager null")}");
        if (GameStateManager.Instance != null && GameStateManager.Instance.CurrentState == GameState.MainMenu)
        {
            PlayMenuMusic();
        }
    }

    private void LoadMutePreferences()
    {
        isSfxMuted = PlayerPrefs.GetInt(SFX_MUTE_PREF_KEY, 0) == 1;
        isMusicMuted = PlayerPrefs.GetInt(MUSIC_MUTE_PREF_KEY, 0) == 1;
        musicVolume = PlayerPrefs.GetFloat(MUSIC_VOLUME_PREF_KEY, 0.7f);
        UpdateAudioState();
    }

    private void SaveMutePreferences()
    {
        PlayerPrefs.SetInt(SFX_MUTE_PREF_KEY, isSfxMuted ? 1 : 0);
        PlayerPrefs.SetInt(MUSIC_MUTE_PREF_KEY, isMusicMuted ? 1 : 0);
        PlayerPrefs.SetFloat(MUSIC_VOLUME_PREF_KEY, musicVolume);
        PlayerPrefs.Save();
    }

    public void ToggleMute()
    {
        isSfxMuted = !isSfxMuted;
        UpdateAudioState();
        SaveMutePreferences();
        Debug.Log($"Efeitos Sonoros {(isSfxMuted ? "Desligado" : "Ligado")}");
    }

    public void ToggleMusicMute()
    {
        isMusicMuted = !isMusicMuted;
        UpdateAudioState();
        SaveMutePreferences();
        Debug.Log($"Música {(isMusicMuted ? "Desligada" : "Ligada")}");
    }

    public bool IsMuted()
    {
        return isSfxMuted;
    }

    public bool IsMusicMuted()
    {
        return isMusicMuted;
    }

    public void SetMute(bool mute)
    {
        isSfxMuted = mute;
        UpdateAudioState();
        SaveMutePreferences();
    }

    public void SetMusicMute(bool mute)
    {
        isMusicMuted = mute;
        UpdateAudioState();
        SaveMutePreferences();
    }

    public float GetMusicVolume()
    {
        return musicVolume;
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        UpdateAudioState();
        SaveMutePreferences();
    }

    private void UpdateAudioState()
    {
        if (sfxSource != null)
        {
            sfxSource.mute = isSfxMuted;
        }
        
        if (musicSource != null)
        {
            musicSource.mute = isMusicMuted;
            musicSource.volume = musicVolume;
        }
    }

    public void PlayMoveSound()
    {
        if (moveSound != null && !isSfxMuted)
        {
            sfxSource.PlayOneShot(moveSound);
        }
    }

    public void PlayCaptureSound()
    {
        if (captureSound != null && !isSfxMuted)
        {
            sfxSource.PlayOneShot(captureSound);
        }
    }

    public void PlaySelectSound()
    {
        if (selectSound != null && !isSfxMuted)
        {
            sfxSource.PlayOneShot(selectSound);
        }
    }

    public void PlaySound(AudioClip clip)
    {
        if (clip != null && !isSfxMuted)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayMenuMusic()
    {
        if (menuMusic != null && musicSource != null)
        {
            if (!musicSource.isPlaying || musicSource.clip != menuMusic)
            {
                musicSource.clip = menuMusic;
                musicSource.Play();
                Debug.Log($"Música do menu iniciada: {menuMusic.name}, Muted: {isMusicMuted}");
            }
        }
        else
        {
            if (menuMusic == null) Debug.LogWarning("Menu music clip não está atribuído!");
            if (musicSource == null) Debug.LogWarning("Music source é null!");
        }
    }

    public void StopMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }
}
