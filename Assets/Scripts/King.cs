using System.Collections;
using UnityEngine;

public class King : Chessman
{
    public bool hasMoved = false;

    public override bool[,] PossibleMoves()
    {
        bool[,] r = new bool[8, 8];

        Move(CurrentX + 1, CurrentY, ref r);
        Move(CurrentX - 1, CurrentY, ref r);
        Move(CurrentX, CurrentY - 1, ref r);
        Move(CurrentX, CurrentY + 1, ref r);
        Move(CurrentX + 1, CurrentY - 1, ref r);
        Move(CurrentX - 1, CurrentY - 1, ref r);
        Move(CurrentX + 1, CurrentY + 1, ref r);
        Move(CurrentX - 1, CurrentY + 1, ref r);

        // Roque (Castling)
        if (!hasMoved)
        {
            // Roque do lado do rei (kingside castling) - curto
            Chessman rightRook = BoardManager.Instance.Chessmans[7, CurrentY];
            if (rightRook != null && rightRook is Rook && !((Rook)rightRook).hasMoved)
            {
                // Verifica se não há peças entre o rei e a torre
                if (BoardManager.Instance.Chessmans[5, CurrentY] == null &&
                    BoardManager.Instance.Chessmans[6, CurrentY] == null)
                {
                    r[6, CurrentY] = true;
                }
            }

            // Roque do lado da dama (queenside castling) - longo
            Chessman leftRook = BoardManager.Instance.Chessmans[0, CurrentY];
            if (leftRook != null && leftRook is Rook && !((Rook)leftRook).hasMoved)
            {
                // Verifica se não há peças entre o rei e a torre
                if (BoardManager.Instance.Chessmans[1, CurrentY] == null &&
                    BoardManager.Instance.Chessmans[2, CurrentY] == null &&
                    BoardManager.Instance.Chessmans[3, CurrentY] == null)
                {
                    r[2, CurrentY] = true;
                }
            }
        }

        return r;
    }
}