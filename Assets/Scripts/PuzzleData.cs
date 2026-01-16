using UnityEngine;

[CreateAssetMenu(fileName = "Puzzle", menuName = "Chess/Puzzle")]
public class PuzzleData : ScriptableObject
{
    [Header("Puzzle Info")]
    public string puzzleName;
    public string puzzleId;
    [TextArea(2, 4)]
    public string description;
    public PuzzleDifficulty difficulty;
    public PuzzleType puzzleType;

    [Header("Board Setup")]
    public string fenPosition;
    public bool whiteToMove = true;

    [Header("Solution")]
    public PuzzleMove[] solutionMoves;
    public int movesToMate;

    [Header("Hints")]
    [TextArea(2, 3)]
    public string hint1;
    [TextArea(2, 3)]
    public string hint2;
    [TextArea(2, 3)]
    public string hint3;

    [Header("Rewards")]
    public int starsForCompletion = 3;
    public int baseScore = 100;
}

[System.Serializable]
public struct PuzzleMove
{
    public Vector2Int from;
    public Vector2Int to;
    public bool isPlayerMove;
}

public enum PuzzleDifficulty
{
    Easy,
    Medium,
    Hard,
    Expert
}

public enum PuzzleType
{
    MateInOne,
    MateInTwo,
    MateInThree,
    SaveThePiece,
    ForkTactic,
    PinTactic,
    Endgame
}
