using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ModernMenuUI : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject tutorialPanel;
    public GameObject puzzleUIContainer;
    public GameObject campaignUIContainer;

    [Header("UI Elements")]
    public GameObject cameraControlsText;

    [Header("Main Menu Buttons")]
    public Button playButton;
    public Button tutorialButton;
    public Button multiplayerButton;
    public Button settingsButton;
    public Button quitButton;
    
    [Header("Tutorial UI")]
    public Button tutorialCloseButton;
    public Button startInteractiveTutorialButton;
    
    [Header("Game Mode Buttons")]
    public Button puzzleModeButton;
    public Button campaignModeButton;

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
            // Só volta ao menu principal se NENHUM painel estiver ativo
            bool puzzleActive = puzzleUIContainer != null && puzzleUIContainer.activeSelf;
            bool campaignActive = campaignUIContainer != null && campaignUIContainer.activeSelf;
            bool tutorialActive = tutorialPanel != null && tutorialPanel.activeSelf;
            bool settingsActive = settingsPanel != null && settingsPanel.activeSelf;
            
            // Se nenhum UI especial está ativo, mostra o menu principal
            if (mainMenuPanel != null && !mainMenuPanel.activeSelf && 
                !settingsActive && !tutorialActive && !puzzleActive && !campaignActive)
            {
                ShowMainMenu();
            }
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
        Debug.Log("ModernMenuUI.SetupButtons() iniciado");
        
        if (playButton != null)
            playButton.onClick.AddListener(OnPlayClicked);

        if (tutorialButton != null)
        {
            Debug.Log("Tutorial button encontrado, adicionando listener");
            tutorialButton.onClick.AddListener(OnTutorialClicked);
        }
        else
        {
            Debug.LogError("Tutorial button é NULL!");
        }

        if (multiplayerButton != null)
            multiplayerButton.onClick.AddListener(OnMultiplayerClicked);

        if (settingsButton != null)
            settingsButton.onClick.AddListener(OnSettingsClicked);

        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitClicked);

        if (backButton != null)
            backButton.onClick.AddListener(OnBackClicked);

        if (tutorialCloseButton != null)
            tutorialCloseButton.onClick.AddListener(OnTutorialCloseClicked);

        if (startInteractiveTutorialButton != null)
            startInteractiveTutorialButton.onClick.AddListener(OnStartInteractiveTutorialClicked);

        if (puzzleModeButton != null)
            puzzleModeButton.onClick.AddListener(OnPuzzleModeClicked);

        if (campaignModeButton != null)
            campaignModeButton.onClick.AddListener(OnCampaignModeClicked);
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
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        if (cameraControlsText != null) cameraControlsText.SetActive(true);
    }

    private void ShowSettings()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
        if (tutorialPanel != null) tutorialPanel.SetActive(false);
        if (cameraControlsText != null) cameraControlsText.SetActive(false);
    }

    private void ShowTutorial()
    {
        Debug.Log("ShowTutorial() iniciado");
        
        if (mainMenuPanel != null)
        {
            Debug.Log("Desativando mainMenuPanel");
            mainMenuPanel.SetActive(false);
        }
        
        if (settingsPanel != null)
        {
            Debug.Log("Desativando settingsPanel");
            settingsPanel.SetActive(false);
        }
        
        if (tutorialPanel != null)
        {
            Debug.Log("Ativando tutorialPanel");
            tutorialPanel.SetActive(true);
            Debug.Log($"tutorialPanel.activeSelf = {tutorialPanel.activeSelf}");
        }
        else
        {
            Debug.LogError("tutorialPanel é NULL!");
        }
        
        if (cameraControlsText != null) cameraControlsText.SetActive(false);
        
        Debug.Log("ShowTutorial() concluído");
    }

    private void OnPlayClicked()
    {
        if (cameraControlsText != null) cameraControlsText.SetActive(false);
        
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
        if (cameraControlsText != null) cameraControlsText.SetActive(false);
        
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

    private void OnTutorialClicked()
    {
        Debug.Log("OnTutorialClicked chamado! Abrindo painel de tutorial.");
        ShowTutorial();
    }

    private void OnTutorialCloseClicked()
    {
        ShowMainMenu();
    }

    private void OnStartInteractiveTutorialClicked()
    {
        Debug.Log("OnStartInteractiveTutorialClicked chamado!");
        
        if (TutorialManager.Instance != null)
        {
            Debug.Log("TutorialManager.Instance encontrado, chamando StartTutorial()");
            TutorialManager.Instance.StartTutorial();
        }
        else
        {
            Debug.LogError("TutorialManager.Instance é NULL!");
        }

        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
    }

    private void OnPuzzleModeClicked()
    {
        Debug.Log("Modo Puzzles clicado");
        
        PuzzleUI puzzleUI = FindFirstObjectByType<PuzzleUI>();
        if (puzzleUI != null)
        {
            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(false);
            
            if (tutorialPanel != null)
                tutorialPanel.SetActive(false);
            
            if (cameraControlsText != null)
                cameraControlsText.SetActive(false);
            
            puzzleUI.ShowSelection();
            Debug.Log("PuzzleUI.ShowSelection() chamado");
        }
        else
        {
            Debug.LogError("PuzzleUI não encontrado na cena!");
        }
    }

    private void OnCampaignModeClicked()
    {
        Debug.Log("Modo Campanha clicado");
        
        CampaignUI campaignUI = FindFirstObjectByType<CampaignUI>();
        if (campaignUI != null)
        {
            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(false);
            
            if (tutorialPanel != null)
                tutorialPanel.SetActive(false);
            
            if (cameraControlsText != null)
                cameraControlsText.SetActive(false);
            
            campaignUI.ShowLevelSelection();
            Debug.Log("CampaignUI.ShowLevelSelection() chamado");
        }
        else
        {
            Debug.LogError("CampaignUI não encontrado na cena!");
        }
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
