using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ModernGameOverUI : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI winnerText;
    public Button playAgainButton;
    public Button mainMenuButton;
    public Button quitButton;

    private void Start()
    {
        SetupButtons();
    }

    private void SetupButtons()
    {
        if (playAgainButton != null)
            playAgainButton.onClick.AddListener(OnPlayAgainClicked);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(OnMainMenuClicked);

        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitClicked);
    }

    private void Update()
    {
        if (GameStateManager.Instance == null)
            return;

        if (GameStateManager.Instance.CurrentState == GameState.GameOver)
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            if (winnerText != null)
            {
                winnerText.text = GameStateManager.Instance.WinnerText;
            }
        }
        else
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);
        }
    }

    private void OnPlayAgainClicked()
    {
        if (ChessAI.Instance != null && AIController.Instance != null)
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
