using System.Collections.Generic;
using UnityEngine;

public class ChessAI : MonoBehaviour
{
    public static ChessAI Instance { get; set; }

    public int searchDepth = 4;
    public bool isAIEnabled = true;
    public bool isAIWhite = false;

    private System.Diagnostics.Stopwatch stopwatch;
    private int nodesEvaluated;

    private void Awake()
    {
        Instance = this;
        stopwatch = new System.Diagnostics.Stopwatch();
    }

    public void MakeAIMove()
    {
        if (!isAIEnabled) return;

        if (AIInfoPanel.Instance != null)
        {
            AIInfoPanel.Instance.ShowPanel();
            string difficulty = GetDifficultyName();
            AIInfoPanel.Instance.SetAIInfo(true, difficulty, searchDepth);
        }

        stopwatch.Restart();
        nodesEvaluated = 0;

        ChessMove bestMove = FindBestMove();

        stopwatch.Stop();

        if (bestMove != null)
        {
            Debug.Log($"AI jogada: {bestMove} | Avaliação: {bestMove.score} | Nós: {nodesEvaluated} | Tempo: {stopwatch.ElapsedMilliseconds}ms");
            ExecuteMove(bestMove);
        }
        else
        {
            Debug.LogWarning("IA não encontrou nenhuma jogada válida!");
        }

        if (AIInfoPanel.Instance != null)
        {
            string difficulty = GetDifficultyName();
            AIInfoPanel.Instance.SetAIInfo(false, difficulty, searchDepth);
        }
    }

    private string GetDifficultyName()
    {
        if (searchDepth <= 2) return "FÁCIL";
        if (searchDepth <= 4) return "MÉDIO";
        if (searchDepth <= 6) return "DIFÍCIL";
        return "EXPERT";
    }

    private ChessMove FindBestMove()
    {
        List<ChessMove> allMoves = GenerateAllMoves(isAIWhite);

        if (allMoves.Count == 0)
            return null;

        allMoves = MoveOrdering.OrderMoves(allMoves);

        ChessMove bestMove = null;
        float bestScore = isAIWhite ? float.MinValue : float.MaxValue;

        foreach (ChessMove move in allMoves)
        {
            SimulateMove(move);

            float score = Minimax(searchDepth - 1, float.MinValue, float.MaxValue, !isAIWhite);

            UndoMove(move);

            move.score = score;

            if (isAIWhite)
            {
                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = move;
                }
            }
            else
            {
                if (score < bestScore)
                {
                    bestScore = score;
                    bestMove = move;
                }
            }
        }

        return bestMove;
    }

    private float Minimax(int depth, float alpha, float beta, bool isMaximizingPlayer)
    {
        nodesEvaluated++;

        if (depth == 0)
        {
            return BoardEvaluator.EvaluateBoard();
        }

        List<ChessMove> moves = GenerateAllMoves(isMaximizingPlayer);

        if (moves.Count == 0)
        {
            if (IsInCheck(isMaximizingPlayer))
            {
                return isMaximizingPlayer ? -10000 + (searchDepth - depth) : 10000 - (searchDepth - depth);
            }
            else
            {
                return 0;
            }
        }

        moves = MoveOrdering.OrderMoves(moves);

        if (isMaximizingPlayer)
        {
            float maxEval = float.MinValue;

            foreach (ChessMove move in moves)
            {
                SimulateMove(move);
                float eval = Minimax(depth - 1, alpha, beta, false);
                UndoMove(move);

                maxEval = Mathf.Max(maxEval, eval);
                alpha = Mathf.Max(alpha, eval);

                if (beta <= alpha)
                    break;
            }

            return maxEval;
        }
        else
        {
            float minEval = float.MaxValue;

            foreach (ChessMove move in moves)
            {
                SimulateMove(move);
                float eval = Minimax(depth - 1, alpha, beta, true);
                UndoMove(move);

                minEval = Mathf.Min(minEval, eval);
                beta = Mathf.Min(beta, eval);

                if (beta <= alpha)
                    break;
            }

            return minEval;
        }
    }

    private List<ChessMove> GenerateAllMoves(bool isWhite)
    {
        List<ChessMove> moves = new List<ChessMove>();

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Chessman piece = BoardManager.Instance.Chessmans[x, y];

                if (piece != null && piece.isWhite == isWhite)
                {
                    bool[,] possibleMoves = piece.PossibleMoves();

                    for (int i = 0; i < 8; i++)
                    {
                        for (int j = 0; j < 8; j++)
                        {
                            if (possibleMoves[i, j])
                            {
                                ChessMove move = new ChessMove
                                {
                                    fromX = x,
                                    fromY = y,
                                    toX = i,
                                    toY = j,
                                    piece = piece,
                                    capturedPiece = BoardManager.Instance.Chessmans[i, j]
                                };

                                moves.Add(move);
                            }
                        }
                    }
                }
            }
        }

        return moves;
    }

    private void SimulateMove(ChessMove move)
    {
        BoardManager.Instance.Chessmans[move.fromX, move.fromY] = null;
        BoardManager.Instance.Chessmans[move.toX, move.toY] = move.piece;

        move.previousX = move.piece.CurrentX;
        move.previousY = move.piece.CurrentY;

        move.piece.SetPosition(move.toX, move.toY);
    }

    private void UndoMove(ChessMove move)
    {
        BoardManager.Instance.Chessmans[move.toX, move.toY] = move.capturedPiece;
        BoardManager.Instance.Chessmans[move.fromX, move.fromY] = move.piece;

        move.piece.SetPosition(move.previousX, move.previousY);
    }

    private void ExecuteMove(ChessMove move)
    {
        Chessman piece = BoardManager.Instance.Chessmans[move.fromX, move.fromY];

        if (piece != null)
        {
            BoardManager boardManager = BoardManager.Instance;
            boardManager.ExecuteAIMove(move.fromX, move.fromY, move.toX, move.toY);
        }
    }

    private bool IsInCheck(bool isWhite)
    {
        int kingX = -1;
        int kingY = -1;

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Chessman piece = BoardManager.Instance.Chessmans[x, y];
                if (piece != null && piece.isWhite == isWhite && piece.GetType() == typeof(King))
                {
                    kingX = x;
                    kingY = y;
                    break;
                }
            }
            if (kingX != -1) break;
        }

        if (kingX == -1)
            return false;

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Chessman piece = BoardManager.Instance.Chessmans[x, y];
                if (piece != null && piece.isWhite != isWhite)
                {
                    bool[,] moves = piece.PossibleMoves();
                    if (moves[kingX, kingY])
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }
}
