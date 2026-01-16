using UnityEngine;

[CreateAssetMenu(fileName = "TutorialStep", menuName = "Chess/Tutorial Step")]
public class TutorialStep : ScriptableObject
{
    [Header("Step Info")]
    public string stepTitle;
    [TextArea(3, 6)]
    public string stepDescription;
    public int stepIndex;

    [Header("Visual Highlight")]
    public bool highlightPiece;
    public string pieceToHighlight;
    public Vector2Int highlightPosition;

    [Header("Board State")]
    public bool usesCustomBoard;
    public string fenPosition;

    [Header("Validation")]
    public bool requiresMove;
    public Vector2Int requiredFrom;
    public Vector2Int requiredTo;
    public bool allowAnyMove;

    [Header("Completion")]
    public string completionMessage;
    public float autoCompleteDelay;
}
