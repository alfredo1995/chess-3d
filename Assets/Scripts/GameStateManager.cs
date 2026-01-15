using UnityEngine;

public enum GameState
{
    MainMenu,
    Playing,
    GameOver
}

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    public GameState CurrentState { get; private set; }
    public string WinnerText { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            CurrentState = GameState.MainMenu;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetState(GameState newState)
    {
        CurrentState = newState;

        switch (newState)
        {
            case GameState.MainMenu:
                Time.timeScale = 0f;
                if (BoardManager.Instance != null)
                {
                    BoardManager.Instance.enabled = false;
                }
                break;

            case GameState.Playing:
                Time.timeScale = 1f;
                if (BoardManager.Instance != null)
                {
                    BoardManager.Instance.enabled = true;
                }
                break;

            case GameState.GameOver:
                Time.timeScale = 0f;
                break;
        }
    }

    public void StartGame(bool aiEnabled, bool aiPlaysWhite, int aiDepth)
    {
        if (ChessAI.Instance != null)
        {
            ChessAI.Instance.isAIEnabled = aiEnabled;
            ChessAI.Instance.isAIWhite = aiPlaysWhite;
            ChessAI.Instance.searchDepth = aiDepth;
        }

        if (BoardManager.Instance != null)
        {
            BoardManager.Instance.ResetGame();
        }

        SetState(GameState.Playing);
    }

    public void EndGame(string winner)
    {
        WinnerText = winner;
        SetState(GameState.GameOver);
    }

    public void ReturnToMainMenu()
    {
        if (BoardManager.Instance != null)
        {
            BoardManager.Instance.ClearBoard();
        }
        SetState(GameState.MainMenu);
    }

    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
