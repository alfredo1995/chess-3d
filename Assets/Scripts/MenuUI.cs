using UnityEngine;

public class MenuUI : MonoBehaviour
{
    private bool aiEnabled = true;
    private bool aiPlaysWhite = false;
    private int aiDepth = 4;

    private GUIStyle titleStyle;
    private GUIStyle buttonStyle;
    private GUIStyle labelStyle;
    private GUIStyle boxStyle;
    private GUIStyle instructionsStyle;
    private GUIStyle toggleStyle;
    private bool stylesInitialized = false;

    private void InitializeStyles()
    {
        if (stylesInitialized) return;

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 48;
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

        instructionsStyle = new GUIStyle(GUI.skin.label);
        instructionsStyle.fontSize = 16;
        instructionsStyle.alignment = TextAnchor.MiddleLeft;
        instructionsStyle.normal.textColor = new Color(0.8f, 0.8f, 0.8f);

        toggleStyle = new GUIStyle(GUI.skin.toggle);
        toggleStyle.fontSize = 18;
        toggleStyle.fontStyle = FontStyle.Bold;
        toggleStyle.normal.textColor = Color.white;
        toggleStyle.onNormal.textColor = Color.green;

        boxStyle = new GUIStyle(GUI.skin.box);
        boxStyle.normal.background = MakeTex(2, 2, new Color(0f, 0f, 0f, 0.8f));

        stylesInitialized = true;
    }

    private void OnGUI()
    {
        if (GameStateManager.Instance == null || GameStateManager.Instance.CurrentState != GameState.MainMenu)
            return;

        InitializeStyles();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMenuMusic();
        }

        float screenWidth = Screen.width;
        float screenHeight = Screen.height;

        GUI.Box(new Rect(0, 0, screenWidth, screenHeight), "", boxStyle);

        float centerX = screenWidth / 2f;
        float centerY = screenHeight / 2f;

        GUI.Label(new Rect(centerX - 300, centerY - 250, 600, 80), "XADREZ 3D", titleStyle);

        float menuWidth = 400f;
        float menuHeight = 500f;
        float menuX = centerX - menuWidth / 2f;
        float menuY = centerY - 120;

        GUILayout.BeginArea(new Rect(menuX, menuY, menuWidth, menuHeight));

        GUILayout.Space(20);

        if (GUILayout.Button("JOGAR", buttonStyle, GUILayout.Height(60)))
        {
            GameStateManager.Instance.StartGame(aiEnabled, aiPlaysWhite, aiDepth);
        }

        GUILayout.Space(30);

        GUILayout.Label("CONFIGURAÇÕES", labelStyle);
        GUILayout.Space(10);

        GUILayout.BeginHorizontal();
        GUILayout.Label("IA Ativada:", labelStyle, GUILayout.Width(200));
        aiEnabled = GUILayout.Toggle(aiEnabled, aiEnabled ? "Sim" : "Não", GUILayout.Width(100));
        GUILayout.EndHorizontal();

        if (aiEnabled)
        {
            GUILayout.Space(10);

            GUILayout.BeginHorizontal();
            GUILayout.Label("IA Joga com:", labelStyle, GUILayout.Width(200));
            aiPlaysWhite = GUILayout.Toggle(aiPlaysWhite, aiPlaysWhite ? "Brancas" : "Pretas", GUILayout.Width(100));
            GUILayout.EndHorizontal();

            GUILayout.Space(10);

            GUILayout.BeginHorizontal();
            GUILayout.Label($"Dificuldade: {GetDifficultyName(aiDepth)}", labelStyle, GUILayout.Width(300));
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            aiDepth = (int)GUILayout.HorizontalSlider(aiDepth, 1, 6, GUILayout.Width(menuWidth - 20));
            GUILayout.EndHorizontal();

            GUILayout.Space(5);
            GUILayout.Label($"Profundidade de busca: {aiDepth}", labelStyle);
        }

        GUILayout.Space(20);

        GUILayout.Label("ÁUDIO", labelStyle);
        GUILayout.Space(10);

        GUILayout.BeginHorizontal();
        GUILayout.Label("Efeitos Sonoros:", labelStyle, GUILayout.Width(200));
        bool currentMuteState = AudioManager.Instance != null && AudioManager.Instance.IsMuted();
        bool newMuteState = GUILayout.Toggle(!currentMuteState, !currentMuteState ? "Ligado" : "Desligado", toggleStyle, GUILayout.Width(100));
        if (newMuteState != !currentMuteState && AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMute(!newMuteState);
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(10);

        GUILayout.BeginHorizontal();
        GUILayout.Label("Música:", labelStyle, GUILayout.Width(200));
        bool currentMusicMuteState = AudioManager.Instance != null && AudioManager.Instance.IsMusicMuted();
        bool newMusicMuteState = GUILayout.Toggle(!currentMusicMuteState, !currentMusicMuteState ? "Ligada" : "Desligada", toggleStyle, GUILayout.Width(100));
        if (newMusicMuteState != !currentMusicMuteState && AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicMute(!newMusicMuteState);
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(10);

        if (AudioManager.Instance != null)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Volume da Música: {Mathf.RoundToInt(AudioManager.Instance.GetMusicVolume() * 100)}%", labelStyle, GUILayout.Width(menuWidth - 20));
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            float currentVolume = AudioManager.Instance.GetMusicVolume();
            float newVolume = GUILayout.HorizontalSlider(currentVolume, 0f, 1f, GUILayout.Width(menuWidth - 20));
            if (!Mathf.Approximately(newVolume, currentVolume))
            {
                AudioManager.Instance.SetMusicVolume(newVolume);
            }
            GUILayout.EndHorizontal();
        }

        GUILayout.Space(30);

        if (GUILayout.Button("SAIR", buttonStyle, GUILayout.Height(50)))
        {
            GameStateManager.Instance.QuitGame();
        }

        GUILayout.EndArea();

        float instructionsY = screenHeight - 120;
        GUI.Label(new Rect(10, instructionsY, screenWidth - 20, 110), 
            "CONTROLES DO JOGO:\n" +
            "Mouse: Selecionar e mover peças | ESC: Pausar\n\n" +
            "CONTROLES DA CÂMERA:\n" +
            "Botão Direito: Rotacionar | Scroll: Zoom | Q/E: Rotação\n" +
            "1: Vista Brancas | 2: Vista Pretas | F: Inverter | T: Vista Superior", 
            instructionsStyle);
    }

    private string GetDifficultyName(int depth)
    {
        switch (depth)
        {
            case 1:
            case 2:
                return "Fácil";
            case 3:
            case 4:
                return "Médio";
            case 5:
            case 6:
                return "Difícil";
            default:
                return "Médio";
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
