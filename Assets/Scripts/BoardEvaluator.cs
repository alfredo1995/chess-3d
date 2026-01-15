using UnityEngine;

public static class BoardEvaluator
{
    private const float PAWN_VALUE = 100f;
    private const float KNIGHT_VALUE = 320f;
    private const float BISHOP_VALUE = 330f;
    private const float ROOK_VALUE = 500f;
    private const float QUEEN_VALUE = 900f;
    private const float KING_VALUE = 20000f;

    private const float MOBILITY_WEIGHT = 0.1f;
    private const float CENTER_CONTROL_WEIGHT = 0.5f;
    private const float PIECE_DEVELOPMENT_WEIGHT = 0.3f;

    private static readonly int[,] PAWN_POSITION_TABLE = new int[8, 8]
    {
        { 0,  0,  0,  0,  0,  0,  0,  0 },
        { 50, 50, 50, 50, 50, 50, 50, 50 },
        { 10, 10, 20, 30, 30, 20, 10, 10 },
        { 5,  5, 10, 25, 25, 10,  5,  5 },
        { 0,  0,  0, 20, 20,  0,  0,  0 },
        { 5, -5,-10,  0,  0,-10, -5,  5 },
        { 5, 10, 10,-20,-20, 10, 10,  5 },
        { 0,  0,  0,  0,  0,  0,  0,  0 }
    };

    private static readonly int[,] KNIGHT_POSITION_TABLE = new int[8, 8]
    {
        { -50,-40,-30,-30,-30,-30,-40,-50 },
        { -40,-20,  0,  0,  0,  0,-20,-40 },
        { -30,  0, 10, 15, 15, 10,  0,-30 },
        { -30,  5, 15, 20, 20, 15,  5,-30 },
        { -30,  0, 15, 20, 20, 15,  0,-30 },
        { -30,  5, 10, 15, 15, 10,  5,-30 },
        { -40,-20,  0,  5,  5,  0,-20,-40 },
        { -50,-40,-30,-30,-30,-30,-40,-50 }
    };

    private static readonly int[,] BISHOP_POSITION_TABLE = new int[8, 8]
    {
        { -20,-10,-10,-10,-10,-10,-10,-20 },
        { -10,  0,  0,  0,  0,  0,  0,-10 },
        { -10,  0,  5, 10, 10,  5,  0,-10 },
        { -10,  5,  5, 10, 10,  5,  5,-10 },
        { -10,  0, 10, 10, 10, 10,  0,-10 },
        { -10, 10, 10, 10, 10, 10, 10,-10 },
        { -10,  5,  0,  0,  0,  0,  5,-10 },
        { -20,-10,-10,-10,-10,-10,-10,-20 }
    };

    private static readonly int[,] KING_MIDDLE_GAME_TABLE = new int[8, 8]
    {
        { -30,-40,-40,-50,-50,-40,-40,-30 },
        { -30,-40,-40,-50,-50,-40,-40,-30 },
        { -30,-40,-40,-50,-50,-40,-40,-30 },
        { -30,-40,-40,-50,-50,-40,-40,-30 },
        { -20,-30,-30,-40,-40,-30,-30,-20 },
        { -10,-20,-20,-20,-20,-20,-20,-10 },
        {  20, 20,  0,  0,  0,  0, 20, 20 },
        {  20, 30, 10,  0,  0, 10, 30, 20 }
    };

    public static float EvaluateBoard()
    {
        float score = 0f;

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Chessman piece = BoardManager.Instance.Chessmans[x, y];

                if (piece != null)
                {
                    float pieceValue = GetPieceValue(piece, x, y);

                    if (piece.isWhite)
                        score += pieceValue;
                    else
                        score -= pieceValue;
                }
            }
        }

        score += EvaluateMobility() * MOBILITY_WEIGHT;
        score += EvaluateCenterControl() * CENTER_CONTROL_WEIGHT;
        score += EvaluatePieceDevelopment() * PIECE_DEVELOPMENT_WEIGHT;

        return score;
    }

    private static float GetPieceValue(Chessman piece, int x, int y)
    {
        float baseValue = 0f;
        float positionBonus = 0f;

        System.Type pieceType = piece.GetType();

        if (pieceType == typeof(Pawn))
        {
            baseValue = PAWN_VALUE;
            positionBonus = GetPositionValue(PAWN_POSITION_TABLE, x, y, piece.isWhite);
        }
        else if (pieceType == typeof(Knight))
        {
            baseValue = KNIGHT_VALUE;
            positionBonus = GetPositionValue(KNIGHT_POSITION_TABLE, x, y, piece.isWhite);
        }
        else if (pieceType == typeof(Bishop))
        {
            baseValue = BISHOP_VALUE;
            positionBonus = GetPositionValue(BISHOP_POSITION_TABLE, x, y, piece.isWhite);
        }
        else if (pieceType == typeof(Rook))
        {
            baseValue = ROOK_VALUE;
        }
        else if (pieceType == typeof(Queen))
        {
            baseValue = QUEEN_VALUE;
        }
        else if (pieceType == typeof(King))
        {
            baseValue = KING_VALUE;
            positionBonus = GetPositionValue(KING_MIDDLE_GAME_TABLE, x, y, piece.isWhite);
        }

        return baseValue + positionBonus;
    }

    private static float GetPositionValue(int[,] table, int x, int y, bool isWhite)
    {
        if (isWhite)
            return table[y, x];
        else
            return table[7 - y, x];
    }

    private static float EvaluateMobility()
    {
        int whiteMobility = 0;
        int blackMobility = 0;

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Chessman piece = BoardManager.Instance.Chessmans[x, y];

                if (piece != null)
                {
                    bool[,] moves = piece.PossibleMoves();
                    int moveCount = CountMoves(moves);

                    if (piece.isWhite)
                        whiteMobility += moveCount;
                    else
                        blackMobility += moveCount;
                }
            }
        }

        return (whiteMobility - blackMobility) * 10f;
    }

    private static float EvaluateCenterControl()
    {
        float score = 0f;

        int[] centerSquaresX = { 3, 3, 4, 4 };
        int[] centerSquaresY = { 3, 4, 3, 4 };

        for (int i = 0; i < 4; i++)
        {
            int x = centerSquaresX[i];
            int y = centerSquaresY[i];

            Chessman piece = BoardManager.Instance.Chessmans[x, y];

            if (piece != null)
            {
                if (piece.isWhite)
                    score += 30f;
                else
                    score -= 30f;
            }

            score += EvaluateSquareControl(x, y);
        }

        return score;
    }

    private static float EvaluateSquareControl(int targetX, int targetY)
    {
        int whiteControl = 0;
        int blackControl = 0;

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Chessman piece = BoardManager.Instance.Chessmans[x, y];

                if (piece != null)
                {
                    bool[,] moves = piece.PossibleMoves();

                    if (moves[targetX, targetY])
                    {
                        if (piece.isWhite)
                            whiteControl++;
                        else
                            blackControl++;
                    }
                }
            }
        }

        return (whiteControl - blackControl) * 5f;
    }

    private static float EvaluatePieceDevelopment()
    {
        float score = 0f;

        if (BoardManager.Instance.Chessmans[1, 0] == null || BoardManager.Instance.Chessmans[1, 0].GetType() != typeof(Knight))
            score += 10f;
        if (BoardManager.Instance.Chessmans[6, 0] == null || BoardManager.Instance.Chessmans[6, 0].GetType() != typeof(Knight))
            score += 10f;

        if (BoardManager.Instance.Chessmans[1, 7] == null || BoardManager.Instance.Chessmans[1, 7].GetType() != typeof(Knight))
            score -= 10f;
        if (BoardManager.Instance.Chessmans[6, 7] == null || BoardManager.Instance.Chessmans[6, 7].GetType() != typeof(Knight))
            score -= 10f;

        return score;
    }

    private static int CountMoves(bool[,] moves)
    {
        int count = 0;

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                if (moves[x, y])
                    count++;
            }
        }

        return count;
    }
}
