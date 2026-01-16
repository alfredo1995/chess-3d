using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance { get; private set; }

    [Header("Puzzle Collection")]
    public PuzzleData[] allPuzzles;
    private PuzzleData currentPuzzle;
    private int currentMoveIndex = 0;
    private int hintsUsed = 0;

    [Header("References")]
    public ChessboardManager chessboardManager;
    public PuzzleUI puzzleUI;

    [Header("Events")]
    public UnityEvent<PuzzleData> onPuzzleStarted;
    public UnityEvent<int> onPuzzleCompleted;
    public UnityEvent onPuzzleFailed;

    private bool isActive = false;
    private List<string> completedPuzzleIds = new List<string>();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        LoadProgress();
    }

    public void StartPuzzle(PuzzleData puzzle)
    {
        if (puzzle == null)
        {
            Debug.LogWarning("Puzzle is null!");
            return;
        }

        currentPuzzle = puzzle;
        currentMoveIndex = 0;
        hintsUsed = 0;
        isActive = true;

        LoadBoardFromFEN(puzzle.fenPosition);

        if (puzzleUI != null)
            puzzleUI.ShowPuzzle(puzzle);

        onPuzzleStarted?.Invoke(puzzle);
    }

    public void StartRandomPuzzle(PuzzleDifficulty difficulty)
    {
        List<PuzzleData> puzzlesOfDifficulty = new List<PuzzleData>();

        foreach (var puzzle in allPuzzles)
        {
            if (puzzle.difficulty == difficulty && !completedPuzzleIds.Contains(puzzle.puzzleId))
            {
                puzzlesOfDifficulty.Add(puzzle);
            }
        }

        if (puzzlesOfDifficulty.Count == 0)
        {
            foreach (var puzzle in allPuzzles)
            {
                if (puzzle.difficulty == difficulty)
                {
                    puzzlesOfDifficulty.Add(puzzle);
                }
            }
        }

        if (puzzlesOfDifficulty.Count > 0)
        {
            int randomIndex = Random.Range(0, puzzlesOfDifficulty.Count);
            StartPuzzle(puzzlesOfDifficulty[randomIndex]);
        }
        else
        {
            Debug.LogWarning($"No puzzles found for difficulty: {difficulty}");
        }
    }

    public void ValidateMove(Vector2Int from, Vector2Int to)
    {
        if (!isActive || currentPuzzle == null) return;

        if (currentMoveIndex >= currentPuzzle.solutionMoves.Length)
        {
            OnPuzzleFailed();
            return;
        }

        PuzzleMove expectedMove = currentPuzzle.solutionMoves[currentMoveIndex];

        if (!expectedMove.isPlayerMove)
        {
            OnPuzzleFailed();
            return;
        }

        if (from == expectedMove.from && to == expectedMove.to)
        {
            currentMoveIndex++;

            if (puzzleUI != null)
                puzzleUI.ShowFeedback("Movimento correto!", true);

            if (currentMoveIndex < currentPuzzle.solutionMoves.Length)
            {
                PuzzleMove nextMove = currentPuzzle.solutionMoves[currentMoveIndex];
                if (!nextMove.isPlayerMove)
                {
                    ExecuteAIMove(nextMove);
                }
            }
            else
            {
                OnPuzzleCompleted();
            }
        }
        else
        {
            OnPuzzleFailed();
        }
    }

    private void ExecuteAIMove(PuzzleMove move)
    {
        if (chessboardManager != null)
        {
            Debug.Log($"AI moves from {move.from} to {move.to}");
        }

        currentMoveIndex++;
    }

    public void ShowHint()
    {
        if (!isActive || currentPuzzle == null) return;

        string hint = "";
        hintsUsed++;

        if (hintsUsed == 1 && !string.IsNullOrEmpty(currentPuzzle.hint1))
            hint = currentPuzzle.hint1;
        else if (hintsUsed == 2 && !string.IsNullOrEmpty(currentPuzzle.hint2))
            hint = currentPuzzle.hint2;
        else if (hintsUsed >= 3 && !string.IsNullOrEmpty(currentPuzzle.hint3))
            hint = currentPuzzle.hint3;

        if (puzzleUI != null && !string.IsNullOrEmpty(hint))
        {
            puzzleUI.ShowHint(hint);
        }
    }

    public void ResetPuzzle()
    {
        if (currentPuzzle != null)
        {
            StartPuzzle(currentPuzzle);
        }
    }

    private void OnPuzzleCompleted()
    {
        isActive = false;

        if (!completedPuzzleIds.Contains(currentPuzzle.puzzleId))
        {
            completedPuzzleIds.Add(currentPuzzle.puzzleId);
            SaveProgress();
        }

        int stars = CalculateStars();
        onPuzzleCompleted?.Invoke(stars);

        if (puzzleUI != null)
            puzzleUI.ShowCompletion(stars, hintsUsed);
    }

    private void OnPuzzleFailed()
    {
        if (puzzleUI != null)
            puzzleUI.ShowFeedback("Movimento incorreto! Tente novamente.", false);

        onPuzzleFailed?.Invoke();
    }

    private int CalculateStars()
    {
        int stars = currentPuzzle.starsForCompletion;

        if (hintsUsed >= 3) stars = Mathf.Max(1, stars - 2);
        else if (hintsUsed >= 1) stars = Mathf.Max(2, stars - 1);

        return stars;
    }

    private void LoadBoardFromFEN(string fen)
    {
        if (chessboardManager != null)
        {
            Debug.Log($"Loading FEN for puzzle: {fen}");
            chessboardManager.LoadFromFEN(fen);
        }
        else
        {
            Debug.LogError("ChessboardManager not assigned to PuzzleManager!");
        }
    }

    private void LoadProgress()
    {
        string saved = PlayerPrefs.GetString("CompletedPuzzles", "");
        if (!string.IsNullOrEmpty(saved))
        {
            completedPuzzleIds = new List<string>(saved.Split(','));
        }
    }

    private void SaveProgress()
    {
        string toSave = string.Join(",", completedPuzzleIds);
        PlayerPrefs.SetString("CompletedPuzzles", toSave);
        PlayerPrefs.Save();
    }

    public bool IsPuzzleCompleted(string puzzleId)
    {
        return completedPuzzleIds.Contains(puzzleId);
    }

    public int GetCompletedPuzzleCount()
    {
        return completedPuzzleIds.Count;
    }

    public bool IsActive()
    {
        return isActive;
    }
}
