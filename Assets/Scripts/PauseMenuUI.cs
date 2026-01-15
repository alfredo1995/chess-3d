using UnityEngine;

public class PauseMenuUI : MonoBehaviour
{
    private bool isPaused = false;

    private GUIStyle titleStyle;
    private GUIStyle buttonStyle;
    private GUIStyle labelStyle;
    private GUIStyle boxStyle;
    private bool stylesInitialized = false;

    private void InitializeStyles()
    {
        if (stylesInitialized) return;

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 42;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.white;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 24;
        buttonStyle.fontStyle = FontStyle.Bold;
        buttonStyle.alignment = TextAnchor.MiddleCenter;
        buttonStyle.normal.textColor = Color.white;

        labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.fontSize = 20;
        labelStyle.alignment = TextAnchor.MiddleLeft;
        labelStyle.normal.textColor = Color.white;

        boxStyle = new GUIStyle(GUI.skin.box);
        boxStyle.normal.background = MakeTex(2, 2, new Color(0f, 0f, 0f, 0.9f));

        stylesInitialized = true;
    }

    private void Update()
    {
        if (GameStateManager.Instance == null || GameStateManager.Instance.CurrentState != GameState.Playing)
        {
            if (isPaused)
            {
                isPaused = false;
                Time.timeScale = 1f;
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
    }

    private void OnGUI()
    {
        if (!isPaused || GameStateManager.Instance == null || GameStateManager.Instance.CurrentState != GameState.Playing)
            return;

        InitializeStyles();

        float screenWidth = Screen.width;
        float screenHeight = Screen.height;

        GUI.Box(new Rect(0, 0, screenWidth, screenHeight), "", boxStyle);

        float centerX = screenWidth / 2f;
        float centerY = screenHeight / 2f;

        GUI.Label(new Rect(centerX - 300, centerY - 200, 600, 70), "PAUSADO", titleStyle);

        float buttonWidth = 300f;
        float buttonHeight = 60f;
        float buttonX = centerX - buttonWidth / 2f;

        if (GUI.Button(new Rect(buttonX, centerY - 80, buttonWidth, buttonHeight), "CONTINUAR", buttonStyle))
        {
            TogglePause();
        }

        float toggleY = centerY + 10;
        GUI.Label(new Rect(buttonX, toggleY, 150, 30), "Áudio:", labelStyle);
        bool currentMuteState = AudioManager.Instance != null && AudioManager.Instance.IsMuted();
        bool newMuteState = GUI.Toggle(new Rect(buttonX + 160, toggleY, 140, 30), !currentMuteState, !currentMuteState ? "Ligado" : "Desligado");
        if (newMuteState != !currentMuteState && AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMute(!newMuteState);
        }

        if (GUI.Button(new Rect(buttonX, centerY + 60, buttonWidth, buttonHeight), "REINICIAR PARTIDA", buttonStyle))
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

        if (GUI.Button(new Rect(buttonX, centerY + 140, buttonWidth, buttonHeight), "MENU PRINCIPAL", buttonStyle))
        {
            TogglePause();
            GameStateManager.Instance.ReturnToMainMenu();
        }

        if (GUI.Button(new Rect(buttonX, centerY + 220, buttonWidth, buttonHeight), "SAIR", buttonStyle))
        {
            GameStateManager.Instance.QuitGame();
        }
    }

    private Texture2D MakeTex(int width, int height, Color col)
    {
        Color[] pix = new Color[width * height];
        for (int i = 0; i < pix.Length; i++)
        {
            pix[i] = col;
        }

        Texture2D result = new Texture2D(width, height);
        result.SetPixels(pix);
        result.Apply();
        return result;
    }
}
