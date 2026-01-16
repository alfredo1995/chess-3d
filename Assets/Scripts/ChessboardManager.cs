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
        Debug.Log($"Loading board from FEN: {fen}");
    }

    public void ResetBoard()
    {
        LoadFromFEN("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1");
    }
}
