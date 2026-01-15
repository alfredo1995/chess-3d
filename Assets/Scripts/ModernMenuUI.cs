using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ModernMenuUI : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;

    [Header("Main Menu Buttons")]
    public Button playButton;
    public Button multiplayerButton;
    public Button settingsButton;
    public Button quitButton;

    [Header("Settings UI")]
    public Toggle aiEnabledToggle;
    public Toggle aiColorToggle;
    public Slider difficultySlider;
    public TextMeshProUGUI difficultyText;
    public TextMeshProUGUI aiColorText;
    public Button backButton;

    [Header("Audio Settings")]
    public Toggle sfxToggle;
    public Toggle musicToggle;
    public Slider musicVolumeSlider;
    public TextMeshProUGUI musicVolumeText;

    private bool aiEnabled = true;
    private bool aiPlaysWhite = false;
    private int aiDepth = 4;

    private void Start()
    {
        SetupButtons();
        SetupSettings();
        SetupAudioControls();
        ShowMainMenu();

        if (AudioManager.Instance != null && GameStateManager.Instance != null && 
            GameStateManager.Instance.CurrentState == GameState.MainMenu)
        {
            AudioManager.Instance.PlayMenuMusic();
        }
    }

    private void Update()
    {
        if (GameStateManager.Instance == null) return;

        if (GameStateManager.Instance.CurrentState == GameState.MainMenu)
        {
            if (mainMenuPanel != null && !mainMenuPanel.activeSelf && !settingsPanel.activeSelf)
                ShowMainMenu();
        }
        else if (GameStateManager.Instance.CurrentState == GameState.Playing)
        {
            if (mainMenuPanel != null && mainMenuPanel.activeSelf)
                mainMenuPanel.SetActive(false);
            if (settingsPanel != null && settingsPanel.activeSelf)
                settingsPanel.SetActive(false);
        }
    }

    private void SetupButtons()
    {
        if (playButton != null)
            playButton.onClick.AddListener(OnPlayClicked);

        if (multiplayerButton != null)
            multiplayerButton.onClick.AddListener(OnMultiplayerClicked);

        if (settingsButton != null)
            settingsButton.onClick.AddListener(OnSettingsClicked);

        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitClicked);

        if (backButton != null)
            backButton.onClick.AddListener(OnBackClicked);
    }

    private void SetupSettings()
    {
        if (aiEnabledToggle != null)
        {
            aiEnabledToggle.isOn = aiEnabled;
            aiEnabledToggle.onValueChanged.AddListener(OnAIEnabledChanged);
        }

        if (aiColorToggle != null)
        {
            aiColorToggle.isOn = aiPlaysWhite;
            aiColorToggle.onValueChanged.AddListener(OnAIColorChanged);
            UpdateAIColorText();
        }

        if (difficultySlider != null)
        {
            difficultySlider.minValue = 1;
            difficultySlider.maxValue = 6;
            difficultySlider.value = aiDepth;
            difficultySlider.onValueChanged.AddListener(OnDifficultyChanged);
            UpdateDifficultyText();
        }
    }

    private void SetupAudioControls()
    {
        if (AudioManager.Instance == null) return;

        if (sfxToggle != null)
        {
            sfxToggle.isOn = !AudioManager.Instance.IsMuted();
            sfxToggle.onValueChanged.AddListener(OnSFXToggleChanged);
        }

        if (musicToggle != null)
        {
            musicToggle.isOn = !AudioManager.Instance.IsMusicMuted();
            musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);
        }

        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.minValue = 0f;
            musicVolumeSlider.maxValue = 1f;
            musicVolumeSlider.value = AudioManager.Instance.GetMusicVolume();
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            UpdateMusicVolumeText();
        }
    }

    private void ShowMainMenu()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    private void ShowSettings()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    private void OnPlayClicked()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.StartGame(aiEnabled, aiPlaysWhite, aiDepth);
            
            if (aiEnabled && AIInfoPanel.Instance != null)
            {
                AIInfoPanel.Instance.ShowPanel();
                string difficulty = GetDifficultyName(aiDepth);
                AIInfoPanel.Instance.UpdateWithDifficulty(difficulty, aiDepth);
            }
        }
    }

    private void OnMultiplayerClicked()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        
        MultiplayerMenuUI multiplayerUI = FindFirstObjectByType<MultiplayerMenuUI>();
        if (multiplayerUI != null)
        {
            multiplayerUI.ShowMultiplayerMenu();
        }
    }

    private void OnSettingsClicked()
    {
        ShowSettings();
    }

    private void OnQuitClicked()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.QuitGame();
        }
    }

    private void OnBackClicked()
    {
        ShowMainMenu();
    }

    private void OnAIEnabledChanged(bool value)
    {
        aiEnabled = value;
    }

    private void OnAIColorChanged(bool value)
    {
        aiPlaysWhite = value;
        UpdateAIColorText();
    }

    private void OnDifficultyChanged(float value)
    {
        aiDepth = Mathf.RoundToInt(value);
        UpdateDifficultyText();
    }

    private void UpdateAIColorText()
    {
        if (aiColorText != null)
        {
            aiColorText.text = aiPlaysWhite ? "BRANCAS" : "PRETAS";
        }
    }

    private void UpdateDifficultyText()
    {
        if (difficultyText != null)
        {
            string difficulty = GetDifficultyName(aiDepth);
            difficultyText.text = $"{difficulty} (Profundidade: {aiDepth})";
        }
    }

    private void OnSFXToggleChanged(bool value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMute(!value);
        }
    }

    private void OnMusicToggleChanged(bool value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicMute(!value);
        }
    }

    private void OnMusicVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(value);
            UpdateMusicVolumeText();
        }
    }

    private void UpdateMusicVolumeText()
    {
        if (musicVolumeText != null && AudioManager.Instance != null)
        {
            int volumePercent = Mathf.RoundToInt(AudioManager.Instance.GetMusicVolume() * 100);
            musicVolumeText.text = $"{volumePercent}%";
        }
    }

    private string GetDifficultyName(int depth)
    {
        if (depth <= 2) return "FÁCIL";
        if (depth <= 4) return "MÉDIO";
        return "DIFÍCIL";
    }
}
