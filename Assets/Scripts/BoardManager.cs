using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public static BoardManager Instance { get; set; }
    private bool[,] allowedMoves { get; set; }

    private const float TILE_SIZE = 1.0f;
    private const float TILE_OFFSET = 0.5f;

    private int selectionX = -1;
    private int selectionY = -1;

    public List<GameObject> chessmanPrefabs;
    private List<GameObject> activeChessman;

    private Quaternion whiteOrientation = Quaternion.Euler(0, 270, 0);
    private Quaternion blackOrientation = Quaternion.Euler(0, 90, 0);

    public Chessman[,] Chessmans { get; set; }
    private Chessman selectedChessman;

    public bool isWhiteTurn = true;

    private Material previousMat;
    public Material selectedMat;

    public int[] EnPassantMove { set; get; }

    private bool isMultiplayerMode = false;

    public void SetMultiplayerMode(bool enabled)
    {
        isMultiplayerMode = enabled;
        Debug.Log($"Multiplayer mode: {enabled}");
    }

    void Start()
    {
        Instance = this;
        EnPassantMove = new int[2] { -1, -1 };
        
        activeChessman = new List<GameObject>();
        Chessmans = new Chessman[8, 8];
    }

    // Update is called once per frame
    void Update()
    {
        if (GameStateManager.Instance != null && GameStateManager.Instance.CurrentState != GameState.Playing)
            return;

        UpdateSelection();

        if (Input.GetMouseButtonDown(0))
        {
            if (selectionX >= 0 && selectionY >= 0)
            {
                if (selectedChessman == null)
                {
                    SelectChessman(selectionX, selectionY);
                }
                else
                {
                    MoveChessman(selectionX, selectionY);
                }
            }
        }
    }

    private void SelectChessman(int x, int y)
    {
        if (Chessmans[x, y] == null) return;

        if (isMultiplayerMode && ChessNetworkBehaviour.Instance != null)
        {
            bool isMyPiece = IsMyPieceInMultiplayer(Chessmans[x, y].isWhite);
            if (!isMyPiece)
            {
                Debug.Log($"Não é seu turno! Peça é {'w':'b'}, você joga como {GetMyColorInMultiplayer()}");
                return;
            }
        }
        else
        {
            if (Chessmans[x, y].isWhite != isWhiteTurn) return;
        }

        bool hasAtLeastOneMove = false;

        allowedMoves = Chessmans[x, y].PossibleMoves();
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                if (allowedMoves[i, j])
                {
                    hasAtLeastOneMove = true;
                    i = 8;
                    break;
                }
            }
        }

        if (!hasAtLeastOneMove)
            return;

        selectedChessman = Chessmans[x, y];
        previousMat = selectedChessman.GetComponent<MeshRenderer>().material;
        selectedMat.mainTexture = previousMat.mainTexture;
        selectedChessman.GetComponent<MeshRenderer>().material = selectedMat;

        BoardHighlights.Instance.HighLightAllowedMoves(allowedMoves);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySelectSound();
        }
    }

    public void ExecuteAIMove(int fromX, int fromY, int toX, int toY)
    {
        selectedChessman = Chessmans[fromX, fromY];
        if (selectedChessman == null) return;

        previousMat = selectedChessman.GetComponent<MeshRenderer>().material;

        allowedMoves = selectedChessman.PossibleMoves();

        if (allowedMoves[toX, toY])
        {
            MoveChessman(toX, toY);
        }
    }

    private void MoveChessman(int x, int y)
    {
        if (allowedMoves[x, y])
        {
            int fromX = selectedChessman.CurrentX;
            int fromY = selectedChessman.CurrentY;

            if (isMultiplayerMode && ChessNetworkBehaviour.Instance != null)
            {
                ChessNetworkBehaviour.Instance.RequestMoveServerRpc(fromX, fromY, x, y);
                
                if (previousMat != null)
                    selectedChessman.GetComponent<MeshRenderer>().material = previousMat;
                
                BoardHighlights.Instance.HideHighlights();
                selectedChessman = null;
                return;
            }

            Chessman c = Chessmans[x, y];
            bool isCapture = false;

            if (c != null && c.isWhite != isWhiteTurn)
            {
                isCapture = true;

                if (c.GetType() == typeof(King))
                {
                    if (AudioManager.Instance != null)
                    {
                        AudioManager.Instance.PlayCaptureSound();
                    }
                    EndGame();
                    return;
                }

                activeChessman.Remove(c.gameObject);
                Destroy(c.gameObject);
            }
            if (x == EnPassantMove[0] && y == EnPassantMove[1])
            {
                isCapture = true;
                if (isWhiteTurn)
                    c = Chessmans[x, y - 1];
                else
                    c = Chessmans[x, y + 1];

                activeChessman.Remove(c.gameObject);
                Destroy(c.gameObject);
            }
            EnPassantMove[0] = -1;
            EnPassantMove[1] = -1;
            if (selectedChessman.GetType() == typeof(Pawn))
            {
                if(y == 7)
                {
                    activeChessman.Remove(selectedChessman.gameObject);
                    Destroy(selectedChessman.gameObject);
                    SpawnChessman(1, x, y, true);
                    selectedChessman = Chessmans[x, y];
                }
                else if (y == 0)
                {
                    activeChessman.Remove(selectedChessman.gameObject);
                    Destroy(selectedChessman.gameObject);
                    SpawnChessman(7, x, y, false);
                    selectedChessman = Chessmans[x, y];
                }
                EnPassantMove[0] = x;
                if (selectedChessman.CurrentY == 1 && y == 3)
                    EnPassantMove[1] = y - 1;
                else if (selectedChessman.CurrentY == 6 && y == 4)
                    EnPassantMove[1] = y + 1;
            }

            // Roque (Castling)
            if (selectedChessman.GetType() == typeof(King) && !((King)selectedChessman).hasMoved)
            {
                // Roque do lado do rei (kingside - curto)
                if (x == 6 && fromX == 4)
                {
                    Chessman rook = Chessmans[7, y];
                    if (rook != null && rook is Rook)
                    {
                        Chessmans[7, y] = null;
                        rook.transform.position = GetTileCenter(5, y);
                        rook.SetPosition(5, y);
                        Chessmans[5, y] = rook;
                        ((Rook)rook).hasMoved = true;
                    }
                }
                // Roque do lado da dama (queenside - longo)
                else if (x == 2 && fromX == 4)
                {
                    Chessman rook = Chessmans[0, y];
                    if (rook != null && rook is Rook)
                    {
                        Chessmans[0, y] = null;
                        rook.transform.position = GetTileCenter(3, y);
                        rook.SetPosition(3, y);
                        Chessmans[3, y] = rook;
                        ((Rook)rook).hasMoved = true;
                    }
                }
            }

            // Marca que o rei ou torre se moveu
            if (selectedChessman.GetType() == typeof(King))
                ((King)selectedChessman).hasMoved = true;
            else if (selectedChessman.GetType() == typeof(Rook))
                ((Rook)selectedChessman).hasMoved = true;

            Chessmans[selectedChessman.CurrentX, selectedChessman.CurrentY] = null;
            selectedChessman.transform.position = GetTileCenter(x, y);
            selectedChessman.SetPosition(x, y);
            Chessmans[x, y] = selectedChessman;
            isWhiteTurn = !isWhiteTurn;

            if (AudioManager.Instance != null)
            {
                if (isCapture)
                {
                    AudioManager.Instance.PlayCaptureSound();
                }
                else
                {
                    AudioManager.Instance.PlayMoveSound();
                }
            }

            NotifyMoveToManagers(fromX, fromY, x, y);
        }

        if (previousMat != null)
            selectedChessman.GetComponent<MeshRenderer>().material = previousMat;

        BoardHighlights.Instance.HideHighlights();
        selectedChessman = null;

        if (ChessAI.Instance != null && ChessAI.Instance.isAIEnabled && ChessAI.Instance.isAIWhite == isWhiteTurn)
        {
            StartCoroutine(DelayedAIMove());
        }
    }

    private IEnumerator DelayedAIMove()
    {
        yield return new WaitForSeconds(0.5f);
        ChessAI.Instance.MakeAIMove();
    }

    private void UpdateSelection()
    {
        if (!Camera.main) return;

        RaycastHit hit;
        if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hit, 50.0f, LayerMask.GetMask("ChessPlane")))
        {
            selectionX = (int)hit.point.x;
            selectionY = (int)hit.point.z;
        }
        else
        {
            selectionX = -1;
            selectionY = -1;
        }
    }

    public void SpawnChessman(int index, int x, int y, bool isWhite)
    {
        if (chessmanPrefabs == null || chessmanPrefabs.Count == 0)
        {
            Debug.LogError("chessmanPrefabs está vazio ou nulo!");
            return;
        }

        if (index < 0 || index >= chessmanPrefabs.Count)
        {
            Debug.LogError($"Índice {index} fora do range! Total de prefabs: {chessmanPrefabs.Count}");
            return;
        }

        if (chessmanPrefabs[index] == null)
        {
            Debug.LogError($"Prefab no índice {index} é nulo!");
            return;
        }

        Vector3 position = GetTileCenter(x, y);
        GameObject go;

        if (isWhite)
        {
            go = Instantiate(chessmanPrefabs[index], position, whiteOrientation) as GameObject;
        }
        else
        {
            go = Instantiate(chessmanPrefabs[index], position, blackOrientation) as GameObject;
        }

        go.transform.SetParent(transform);
        Chessmans[x, y] = go.GetComponent<Chessman>();
        Chessmans[x, y].SetPosition(x, y);
        activeChessman.Add(go);
        
        Debug.Log($"Peça criada: {go.name} em ({x}, {y})");
    }

    private Vector3 GetTileCenter(int x, int y)
    {
        Vector3 origin = Vector3.zero;
        origin.x += (TILE_SIZE * x) + TILE_OFFSET;
        origin.z += (TILE_SIZE * y) + TILE_OFFSET;

        return origin;
    }

    private void SpawnAllChessmans()
    {
        activeChessman = new List<GameObject>();
        Chessmans = new Chessman[8, 8];

        /////// White ///////

        // Queen (d1 - coluna 3)
        SpawnChessman(1, 3, 0, true);

        // King (e1 - coluna 4)
        SpawnChessman(0, 4, 0, true);

        // Rooks
        SpawnChessman(2, 0, 0, true);
        SpawnChessman(2, 7, 0, true);

        // Bishops
        SpawnChessman(3, 2, 0, true);
        SpawnChessman(3, 5, 0, true);

        // Knights
        SpawnChessman(4, 1, 0, true);
        SpawnChessman(4, 6, 0, true);

        // Pawns
        for (int i = 0; i < 8; i++)
        {
            SpawnChessman(5, i, 1, true);
        }


        /////// Black ///////

        // Queen (d8 - coluna 3)
        SpawnChessman(7, 3, 7, false);

        // King (e8 - coluna 4)
        SpawnChessman(6, 4, 7, false);

        // Rooks
        SpawnChessman(8, 0, 7, false);
        SpawnChessman(8, 7, 7, false);

        // Bishops
        SpawnChessman(9, 2, 7, false);
        SpawnChessman(9, 5, 7, false);

        // Knights
        SpawnChessman(10, 1, 7, false);
        SpawnChessman(10, 6, 7, false);

        // Pawns
        for (int i = 0; i < 8; i++)
        {
            SpawnChessman(11, i, 6, false);
        }
    }

    private void EndGame()
    {
        bool whiteWon = !isWhiteTurn;
        string winnerName = GetWinnerName(whiteWon);
        string winnerMessage = $"{winnerName} VENCE!";
        
        Debug.Log($"{winnerName} venceu!");

        if (isMultiplayerMode && ChessNetworkBehaviour.Instance != null)
        {
#if UNITY_NETCODE_GAMEOBJECTS
            if (Unity.Netcode.NetworkManager.Singleton.IsServer)
            {
                ChessNetworkBehaviour.Instance.EndGameServerRpc(whiteWon);
            }
#endif
        }
        else
        {
            if (PlayerData.Instance != null && ChessAI.Instance != null)
            {
                bool playerIsWhite = !ChessAI.Instance.isAIWhite;
                bool playerWon = (playerIsWhite && whiteWon) || (!playerIsWhite && !whiteWon);
                
                if (playerWon)
                    PlayerData.Instance.AddWin();
                else
                    PlayerData.Instance.AddLoss();
            }
        }

        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.EndGame(winnerMessage);
        }
    }

    private string GetWinnerName(bool whiteWon)
    {
        if (isMultiplayerMode && ChessNetworkBehaviour.Instance != null)
        {
            return whiteWon ? ChessNetworkBehaviour.Instance.WhitePlayerName : ChessNetworkBehaviour.Instance.BlackPlayerName;
        }
        else if (ChessAI.Instance != null)
        {
            bool aiIsWhite = ChessAI.Instance.isAIWhite;
            bool aiWon = (aiIsWhite && whiteWon) || (!aiIsWhite && !whiteWon);
            
            if (aiWon)
            {
                return "IA";
            }
            else
            {
                return PlayerData.Instance != null ? PlayerData.Instance.PlayerName : "Jogador";
            }
        }
        else
        {
            return whiteWon ? "Brancas" : "Pretas";
        }
    }

    public void ResetGame()
    {
        Debug.Log("BoardManager.ResetGame() chamado!");
        ClearBoard();
        SpawnAllChessmans();
        Debug.Log($"SpawnAllChessmans() executado. Total de peças ativas: {activeChessman?.Count ?? 0}");
        isWhiteTurn = true;
        EnPassantMove = new int[2] { -1, -1 };
        selectedChessman = null;
        
        if (BoardHighlights.Instance != null)
            BoardHighlights.Instance.HideHighlights();

        if (ChessAI.Instance != null && ChessAI.Instance.isAIEnabled && ChessAI.Instance.isAIWhite)
        {
            StartCoroutine(DelayedAIMove());
        }
    }

    public void ClearBoard()
    {
        if (activeChessman != null)
        {
            foreach (GameObject go in activeChessman)
            {
                if (go != null)
                    Destroy(go);
            }
            activeChessman.Clear();
        }

        if (Chessmans != null)
        {
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    Chessmans[x, y] = null;
                }
            }
        }
    }

    public bool NetworkMove(int fromX, int fromY, int toX, int toY)
    {
        Chessman movingPiece = Chessmans[fromX, fromY];
        
        if (movingPiece == null)
        {
            Debug.LogError($"No piece at ({fromX}, {fromY})");
            return false;
        }

        bool isCapture = false;

        if (Chessmans[toX, toY] != null)
        {
            isCapture = true;
            Chessman capturedPiece = Chessmans[toX, toY];
            
            if (capturedPiece.GetType() == typeof(King))
            {
                activeChessman.Remove(capturedPiece.gameObject);
                Destroy(capturedPiece.gameObject);
                Chessmans[toX, toY] = null;
                
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayCaptureSound();
                }
                
                EndGame();
                return true;
            }
            
            activeChessman.Remove(capturedPiece.gameObject);
            Destroy(capturedPiece.gameObject);
        }

        Chessmans[toX, toY] = movingPiece;
        Chessmans[fromX, fromY] = null;

        movingPiece.transform.position = GetTileCenter(toX, toY);
        movingPiece.SetPosition(toX, toY);

        isWhiteTurn = !isWhiteTurn;

        if (selectedChessman == movingPiece)
        {
            selectedChessman = null;
            if (BoardHighlights.Instance != null)
                BoardHighlights.Instance.HideHighlights();
        }

        if (AudioManager.Instance != null)
        {
            if (isCapture)
            {
                AudioManager.Instance.PlayCaptureSound();
            }
            else
            {
                AudioManager.Instance.PlayMoveSound();
            }
        }

        return true;
    }

    private bool IsMyPieceInMultiplayer(bool pieceIsWhite)
    {
#if UNITY_NETCODE_GAMEOBJECTS
        if (Unity.Netcode.NetworkManager.Singleton == null) return true;
        
        bool isHost = Unity.Netcode.NetworkManager.Singleton.IsHost;
        
        return pieceIsWhite == isHost;
#else
        return true;
#endif
    }

    private string GetMyColorInMultiplayer()
    {
#if UNITY_NETCODE_GAMEOBJECTS
        if (Unity.Netcode.NetworkManager.Singleton == null) return "unknown";
        
        bool isHost = Unity.Netcode.NetworkManager.Singleton.IsHost;
        
        return isHost ? "WHITE" : "BLACK";
#else
        return "unknown";
#endif
    }

    private void NotifyMoveToManagers(int fromX, int fromY, int toX, int toY)
    {
        Vector2Int from = new Vector2Int(fromX, fromY);
        Vector2Int to = new Vector2Int(toX, toY);

        if (TutorialManager.Instance != null && TutorialManager.Instance.isActiveAndEnabled)
        {
            TutorialManager.Instance.ValidateMove(from, to);
        }

        if (PuzzleManager.Instance != null && PuzzleManager.Instance.isActiveAndEnabled)
        {
            PuzzleManager.Instance.ValidateMove(from, to);
        }

        if (CampaignManager.Instance != null && CampaignManager.Instance.isActiveAndEnabled)
        {
            CampaignManager.Instance.ValidateMove(from, to);
        }
    }
}


