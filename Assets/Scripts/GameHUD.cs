using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameHUD : MonoBehaviour
{
    public static GameHUD Instance { get; private set; }

    [Header("Player Info Panels")]
    public GameObject whitePlayerPanel;
    public GameObject blackPlayerPanel;

    [Header("White Player UI")]
    public TextMeshProUGUI whitePlayerNameText;
    public TextMeshProUGUI whitePlayerStatsText;
    public Image whitePlayerTurnIndicator;

    [Header("Black Player UI")]
    public TextMeshProUGUI blackPlayerNameText;
    public TextMeshProUGUI blackPlayerStatsText;
    public Image blackPlayerTurnIndicator;

    [Header("Camera Controls Info")]
    public TextMeshProUGUI cameraControlsText;

    [Header("Turn Indicator Colors")]
    public Color activeTurnColor = Color.green;
    public Color inactiveTurnColor = Color.gray;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        HideHUD();
        SetupCameraControlsText();
    }

    private void SetupCameraControlsText()
    {
        if (cameraControlsText != null)
        {
            cameraControlsText.text = "ROTACIONAR CÂMERA:\n" +
                                      "Botão Direito do Mouse | Q/E Rotação | Scroll Zoom\n" +
                                      "1: Vista Brancas | 2: Vista Pretas | F: Inverter";
            cameraControlsText.fontSize = 22;
        }
    }

    private void Update()
    {
        if (GameStateManager.Instance == null) return;

        if (GameStateManager.Instance.CurrentState == GameState.Playing)
        {
            UpdateTurnIndicators();
        }
    }

    public void ShowHUD()
    {
        if (whitePlayerPanel != null)
            whitePlayerPanel.SetActive(true);
        if (blackPlayerPanel != null)
            blackPlayerPanel.SetActive(true);
    }

    public void HideHUD()
    {
        if (whitePlayerPanel != null)
            whitePlayerPanel.SetActive(false);
        if (blackPlayerPanel != null)
            blackPlayerPanel.SetActive(false);
    }

    public void SetupPlayers(string whiteName, string blackName)
    {
        if (whitePlayerNameText != null)
            whitePlayerNameText.text = whiteName;
        
        if (blackPlayerNameText != null)
            blackPlayerNameText.text = blackName;

        UpdatePlayerStats();
        ShowHUD();
    }

    public void UpdatePlayerStats()
    {
        if (PlayerData.Instance == null) return;

        string stats = PlayerData.Instance.GetStatsString();
        
        if (whitePlayerStatsText != null)
            whitePlayerStatsText.text = stats;
        
        if (blackPlayerStatsText != null)
            blackPlayerStatsText.text = stats;
    }

    private void UpdateTurnIndicators()
    {
        if (BoardManager.Instance == null) return;

        bool isWhiteTurn = BoardManager.Instance.isWhiteTurn;

        if (whitePlayerTurnIndicator != null)
        {
            whitePlayerTurnIndicator.color = isWhiteTurn ? activeTurnColor : inactiveTurnColor;
        }

        if (blackPlayerTurnIndicator != null)
        {
            blackPlayerTurnIndicator.color = !isWhiteTurn ? activeTurnColor : inactiveTurnColor;
        }
    }

    public void SetLocalPlayerIndicator(bool isWhitePlayer)
    {
        Debug.Log($"Você está jogando como: {(isWhitePlayer ? "BRANCAS" : "PRETAS")}");
    }
}
