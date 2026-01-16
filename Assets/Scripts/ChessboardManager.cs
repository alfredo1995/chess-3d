using UnityEngine;

public class ChessboardManager : MonoBehaviour
{
    public static ChessboardManager Instance { get; private set; }

    [Header("Board Settings")]
    public float tileSize = 1f;
    public Vector3 boardOrigin = Vector3.zero;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public Vector3 GetWorldPositionFromBoard(Vector2Int boardPosition)
    {
        float x = boardOrigin.x + (boardPosition.x * tileSize);
        float z = boardOrigin.z + (boardPosition.y * tileSize);
        return new Vector3(x, boardOrigin.y, z);
    }

    public Vector2Int GetBoardPositionFromWorld(Vector3 worldPosition)
    {
        int x = Mathf.RoundToInt((worldPosition.x - boardOrigin.x) / tileSize);
        int y = Mathf.RoundToInt((worldPosition.z - boardOrigin.z) / tileSize);
        return new Vector2Int(x, y);
    }

    public void LoadFromFEN(string fen)
    {
        if (string.IsNullOrEmpty(fen))
        {
            Debug.LogError("FEN string is null or empty!");
            return;
        }

        Debug.Log($"Loading board from FEN: {fen}");

        if (BoardManager.Instance == null)
        {
            Debug.LogError("BoardManager.Instance is null!");
            return;
        }

        BoardManager.Instance.ClearBoard();

        string[] fenParts = fen.Split(' ');
        if (fenParts.Length < 1)
        {
            Debug.LogError($"Invalid FEN format: {fen}");
            return;
        }

        string boardLayout = fenParts[0];
        string[] ranks = boardLayout.Split('/');

        if (ranks.Length != 8)
        {
            Debug.LogError($"Invalid FEN board layout. Expected 8 ranks, got {ranks.Length}");
            return;
        }

        for (int rank = 0; rank < 8; rank++)
        {
            int file = 0;
            int y = 7 - rank;

            foreach (char c in ranks[rank])
            {
                if (char.IsDigit(c))
                {
                    file += (c - '0');
                }
                else
                {
                    bool isWhite = char.IsUpper(c);
                    int pieceType = GetPieceTypeFromChar(char.ToLower(c), isWhite);

                    if (pieceType >= 0 && file < 8)
                    {
                        BoardManager.Instance.SpawnChessman(pieceType, file, y, isWhite);
                    }

                    file++;
                }
            }
        }

        if (fenParts.Length >= 2)
        {
            BoardManager.Instance.isWhiteTurn = (fenParts[1] == "w");
        }

        Debug.Log($"Board loaded from FEN. Turn: {(BoardManager.Instance.isWhiteTurn ? "White" : "Black")}");
    }

    private int GetPieceTypeFromChar(char c, bool isWhite)
    {
        int baseIndex = -1;
        
        switch (c)
        {
            case 'k': baseIndex = 0; break;
            case 'q': baseIndex = 1; break;
            case 'r': baseIndex = 2; break;
            case 'b': baseIndex = 3; break;
            case 'n': baseIndex = 4; break;
            case 'p': baseIndex = 5; break;
            default:
                Debug.LogWarning($"Unknown piece character: {c}");
                return -1;
        }

        return isWhite ? baseIndex : baseIndex + 6;
    }

    public void ResetBoard()
    {
        LoadFromFEN("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1");
    }
}
