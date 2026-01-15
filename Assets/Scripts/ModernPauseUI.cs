using UnityEngine;
using UnityEngine.UI;

public class ModernPauseUI : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject pausePanel;
    public Button continueButton;
    public Button restartButton;
    public Button mainMenuButton;
    public Button quitButton;

    private bool isPaused = false;

    private void Start()
    {
        SetupButtons();
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    private void SetupButtons()
    {
        if (continueButton != null)
            continueButton.onClick.AddListener(OnContinueClicked);

        if (restartButton != null)
            restartButton.onClick.AddListener(OnRestartClicked);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(OnMainMenuClicked);

        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitClicked);
    }

    private void Update()
    {
        if (GameStateManager.Instance == null || GameStateManager.Instance.CurrentState != GameState.Playing)
        {
            if (isPaused)
            {
                isPaused = false;
                Time.timeScale = 1f;
                if (pausePanel != null)
                    pausePanel.SetActive(false);
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    private void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;

        if (pausePanel != null)
            pausePanel.SetActive(isPaused);
    }

    private void OnContinueClicked()
    {
        TogglePause();
    }

    private void OnRestartClicked()
    {
        TogglePause();
        if (ChessAI.Instance != null)
        {
            GameStateManager.Instance.StartGame(
                ChessAI.Instance.isAIEnabled,
                ChessAI.Instance.isAIWhite,
                ChessAI.Instance.searchDepth
            );
        }
        else
        {
            GameStateManager.Instance.StartGame(true, false, 4);
        }
    }

    private void OnMainMenuClicked()
    {
        TogglePause();
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.ReturnToMainMenu();
        }
    }

    private void OnQuitClicked()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.QuitGame();
        }
    }
}
