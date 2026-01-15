using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class MoveOrdering
{
    private const float MVV_LVA_MULTIPLIER = 1000f;

    public static List<ChessMove> OrderMoves(List<ChessMove> moves)
    {
        foreach (ChessMove move in moves)
        {
            move.score = ScoreMove(move);
        }

        return moves.OrderByDescending(m => m.score).ToList();
    }

    private static float ScoreMove(ChessMove move)
    {
        float score = 0f;

        if (move.capturedPiece != null)
        {
            float victimValue = GetPieceValue(move.capturedPiece);
            float attackerValue = GetPieceValue(move.piece);

            score = (victimValue - attackerValue / 10f) * MVV_LVA_MULTIPLIER;
        }

        if (IsCenterMove(move.toX, move.toY))
        {
            score += 50f;
        }

        if (IsDevelopmentMove(move))
        {
            score += 30f;
        }

        if (IsPromotionMove(move))
        {
            score += 900f;
        }

        return score;
    }

    private static float GetPieceValue(Chessman piece)
    {
        System.Type pieceType = piece.GetType();

        if (pieceType == typeof(Pawn)) return 100f;
        if (pieceType == typeof(Knight)) return 320f;
        if (pieceType == typeof(Bishop)) return 330f;
        if (pieceType == typeof(Rook)) return 500f;
        if (pieceType == typeof(Queen)) return 900f;
        if (pieceType == typeof(King)) return 20000f;

        return 0f;
    }

    private static bool IsCenterMove(int x, int y)
    {
        return (x == 3 || x == 4) && (y == 3 || y == 4);
    }

    private static bool IsDevelopmentMove(ChessMove move)
    {
        if (move.piece.GetType() == typeof(Knight) || move.piece.GetType() == typeof(Bishop))
        {
            if (move.piece.isWhite)
            {
                return move.fromY == 0 && move.toY > 0;
            }
            else
            {
                return move.fromY == 7 && move.toY < 7;
            }
        }

        return false;
    }

    private static bool IsPromotionMove(ChessMove move)
    {
        if (move.piece.GetType() == typeof(Pawn))
        {
            return (move.piece.isWhite && move.toY == 7) || (!move.piece.isWhite && move.toY == 0);
        }

        return false;
    }
}
