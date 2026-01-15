using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Clips")]
    public AudioClip moveSound;
    public AudioClip captureSound;
    public AudioClip selectSound;

    [Header("Audio Source")]
    private AudioSource audioSource;

    [Header("Settings")]
    private bool isMuted = false;

    private const string MUTE_PREF_KEY = "AudioMuted";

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

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        LoadMutePreference();
    }

    private void LoadMutePreference()
    {
        isMuted = PlayerPrefs.GetInt(MUTE_PREF_KEY, 0) == 1;
        UpdateAudioState();
    }

    private void SaveMutePreference()
    {
        PlayerPrefs.SetInt(MUTE_PREF_KEY, isMuted ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        UpdateAudioState();
        SaveMutePreference();
        Debug.Log($"Audio {(isMuted ? "Desligado" : "Ligado")}");
    }

    public bool IsMuted()
    {
        return isMuted;
    }

    public void SetMute(bool mute)
    {
        isMuted = mute;
        UpdateAudioState();
        SaveMutePreference();
    }

    private void UpdateAudioState()
    {
        if (audioSource != null)
        {
            audioSource.mute = isMuted;
        }
    }

    public void PlayMoveSound()
    {
        if (moveSound != null && !isMuted)
        {
            audioSource.PlayOneShot(moveSound);
        }
    }

    public void PlayCaptureSound()
    {
        if (captureSound != null && !isMuted)
        {
            audioSource.PlayOneShot(captureSound);
        }
    }

    public void PlaySelectSound()
    {
        if (selectSound != null && !isMuted)
        {
            audioSource.PlayOneShot(selectSound);
        }
    }

    public void PlaySound(AudioClip clip)
    {
        if (clip != null && !isMuted)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
