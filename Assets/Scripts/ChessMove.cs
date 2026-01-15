using UnityEngine;

public class ChessMove
{
    public int fromX;
    public int fromY;
    public int toX;
    public int toY;

    public Chessman piece;
    public Chessman capturedPiece;

    public int previousX;
    public int previousY;

    public float score;

    public override string ToString()
    {
        string pieceType = piece != null ? piece.GetType().Name : "Unknown";
        string captureText = capturedPiece != null ? $" captura {capturedPiece.GetType().Name}" : "";
        
        return $"{pieceType} de ({fromX},{fromY}) para ({toX},{toY}){captureText}";
    }
}
