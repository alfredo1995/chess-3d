using UnityEngine;
using Unity.Netcode;

public class AIController : MonoBehaviour
{
    public static AIController Instance { get; private set; }

    [Header("AI Settings")]
    public bool aiEnabledAtStart = true;
    public bool aiPlaysWhite = false;
    
    [Range(1, 6)]
    public int searchDepth = 4;

    private ChessAI chessAI;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        chessAI = ChessAI.Instance;

        if (chessAI != null)
        {
            chessAI.isAIEnabled = aiEnabledAtStart;
            chessAI.isAIWhite = aiPlaysWhite;
            chessAI.searchDepth = searchDepth;

            Debug.Log($"IA Configurada: Ativada={aiEnabledAtStart}, Cor={GetColorName(aiPlaysWhite)}, Profundidade={searchDepth}");

            if (aiEnabledAtStart && aiPlaysWhite)
            {
                StartCoroutine(DelayedFirstMove());
            }
        }
    }

    private System.Collections.IEnumerator DelayedFirstMove()
    {
        yield return new WaitForSeconds(1f);
        chessAI.MakeAIMove();
    }

    private void Update()
    {
        if (GameStateManager.Instance != null && GameStateManager.Instance.CurrentState != GameState.Playing)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ToggleAI();
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            SwapAIColor();
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            IncreaseDepth();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            DecreaseDepth();
        }
    }

    public void ToggleAI()
    {
        if (chessAI != null)
        {
            chessAI.isAIEnabled = !chessAI.isAIEnabled;
            Debug.Log($"IA {(chessAI.isAIEnabled ? "Ativada" : "Desativada")}");
        }
    }

    public void SwapAIColor()
    {
        if (chessAI != null)
        {
            chessAI.isAIWhite = !chessAI.isAIWhite;
            Debug.Log($"IA agora joga com {GetColorName(chessAI.isAIWhite)}");
        }
    }

    public void IncreaseDepth()
    {
        if (chessAI != null && chessAI.searchDepth < 6)
        {
            chessAI.searchDepth++;
            Debug.Log($"Profundidade aumentada para {chessAI.searchDepth}");
        }
    }

    public void DecreaseDepth()
    {
        if (chessAI != null && chessAI.searchDepth > 1)
        {
            chessAI.searchDepth--;
            Debug.Log($"Profundidade reduzida para {chessAI.searchDepth}");
        }
    }

    private string GetColorName(bool isWhite)
    {
        return isWhite ? "Brancas" : "Pretas";
    }

    private void OnGUI()
    {
        if (chessAI == null) return;
        if (GameStateManager.Instance != null && GameStateManager.Instance.CurrentState != GameState.Playing) return;

        if (Unity.Netcode.NetworkManager.Singleton != null && Unity.Netcode.NetworkManager.Singleton.IsClient)
            return;

        float margin = 10f;
        float width = 300f;
        float height = 25f;
        float boxHeight = 150f;
        float yPos = Screen.height - boxHeight - margin;

        GUI.Box(new Rect(margin, yPos, width, boxHeight), "Controles da IA");
        yPos += 30;

        GUI.Label(new Rect(margin + 10, yPos, width - 20, height), 
            $"Status: {(chessAI.isAIEnabled ? "Ativada" : "Desativada")}");
        yPos += height;

        GUI.Label(new Rect(margin + 10, yPos, width - 20, height), 
            $"Cor: {GetColorName(chessAI.isAIWhite)}");
        yPos += height;

        GUI.Label(new Rect(margin + 10, yPos, width - 20, height), 
            $"Profundidade: {chessAI.searchDepth}");
        yPos += height;

        GUI.Label(new Rect(margin + 10, yPos, width - 20, height), 
            "[Espaço] Ativar/Desativar | [C] Trocar Cor");
        yPos += height;

        GUI.Label(new Rect(margin + 10, yPos, width - 20, height), 
            "[↑↓] Ajustar Profundidade | [ESC] Pausar");
    }
}
