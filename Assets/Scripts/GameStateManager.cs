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

    private void Start()
    {
        Debug.Log($"GameStateManager Start - Estado Atual: {CurrentState}");
        if (CurrentState == GameState.MainMenu && AudioManager.Instance != null)
        {
            Debug.Log("Iniciando música do menu pelo GameStateManager");
            AudioManager.Instance.PlayMenuMusic();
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
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayMenuMusic();
                }
                break;

            case GameState.Playing:
                Time.timeScale = 1f;
                if (BoardManager.Instance != null)
                {
                    BoardManager.Instance.enabled = true;
                }
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.StopMusic();
                }
                break;

            case GameState.GameOver:
                Time.timeScale = 0f;
                break;
        }
    }

    public void StartGame(bool aiEnabled, bool aiPlaysWhite, int aiDepth)
    {
        StartGame(aiEnabled, aiPlaysWhite, aiDepth, false);
    }

    public void StartGame(bool aiEnabled, bool aiPlaysWhite, int aiDepth, bool isMultiplayer)
    {
        Debug.Log($"GameStateManager.StartGame() chamado! AI={aiEnabled}, Brancas={aiPlaysWhite}, Depth={aiDepth}, Multiplayer={isMultiplayer}");
        
        if (ChessAI.Instance != null)
        {
            ChessAI.Instance.isAIEnabled = aiEnabled && !isMultiplayer;
            ChessAI.Instance.isAIWhite = aiPlaysWhite;
            ChessAI.Instance.searchDepth = aiDepth;
        }

        if (BoardManager.Instance != null)
        {
            Debug.Log("Chamando BoardManager.ResetGame()...");
            BoardManager.Instance.SetMultiplayerMode(isMultiplayer);
            BoardManager.Instance.ResetGame();
        }
        else
        {
            Debug.LogError("BoardManager.Instance é nulo!");
        }

        SetState(GameState.Playing);
        Debug.Log("Estado mudado para Playing");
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
        
        if (AIInfoPanel.Instance != null)
        {
            AIInfoPanel.Instance.HidePanel();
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
