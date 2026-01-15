using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    private GUIStyle titleStyle;
    private GUIStyle winnerStyle;
    private GUIStyle buttonStyle;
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

        winnerStyle = new GUIStyle(GUI.skin.label);
        winnerStyle.fontSize = 36;
        winnerStyle.fontStyle = FontStyle.Bold;
        winnerStyle.alignment = TextAnchor.MiddleCenter;
        winnerStyle.normal.textColor = new Color(1f, 0.8f, 0f);

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 24;
        buttonStyle.fontStyle = FontStyle.Bold;
        buttonStyle.alignment = TextAnchor.MiddleCenter;
        buttonStyle.normal.textColor = Color.white;

        boxStyle = new GUIStyle(GUI.skin.box);
        boxStyle.normal.background = MakeTex(2, 2, new Color(0f, 0f, 0f, 0.9f));

        stylesInitialized = true;
    }

    private void OnGUI()
    {
        if (GameStateManager.Instance == null || GameStateManager.Instance.CurrentState != GameState.GameOver)
            return;

        InitializeStyles();

        float screenWidth = Screen.width;
        float screenHeight = Screen.height;

        GUI.Box(new Rect(0, 0, screenWidth, screenHeight), "", boxStyle);

        float centerX = screenWidth / 2f;
        float centerY = screenHeight / 2f;

        GUI.Label(new Rect(centerX - 300, centerY - 200, 600, 70), "FIM DE JOGO", titleStyle);

        GUI.Label(new Rect(centerX - 300, centerY - 100, 600, 60), GameStateManager.Instance.WinnerText, winnerStyle);

        float buttonWidth = 300f;
        float buttonHeight = 60f;
        float buttonX = centerX - buttonWidth / 2f;

        if (GUI.Button(new Rect(buttonX, centerY + 20, buttonWidth, buttonHeight), "JOGAR NOVAMENTE", buttonStyle))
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

        if (GUI.Button(new Rect(buttonX, centerY + 100, buttonWidth, buttonHeight), "MENU PRINCIPAL", buttonStyle))
        {
            GameStateManager.Instance.ReturnToMainMenu();
        }

        if (GUI.Button(new Rect(buttonX, centerY + 180, buttonWidth, buttonHeight), "SAIR", buttonStyle))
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
