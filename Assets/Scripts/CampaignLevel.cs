using UnityEngine;

[CreateAssetMenu(fileName = "CampaignLevel", menuName = "Chess/Campaign Level")]
public class CampaignLevel : ScriptableObject
{
    [Header("Level Info")]
    public string levelName;
    public int levelNumber;
    [TextArea(3, 5)]
    public string storyText;
    public Sprite levelIcon;

    [Header("Unlock Requirements")]
    public int requiredLevel;
    public int requiredStars;

    [Header("AI Configuration")]
    public int aiDepth = 3;
    public bool aiPlaysWhite;
    public AIPersonality aiPersonality;
    [TextArea(2, 4)]
    public string bossDescription;

    [Header("Special Rules")]
    public bool hasTimeLimit;
    public float timeLimitSeconds = 300f;
    public bool hasMoveLimit;
    public int moveLimit = 50;
    public string specialRule;

    [Header("Board Setup")]
    public bool useCustomStartPosition;
    public string customFenPosition;

    [Header("Rewards")]
    public int starsForWin = 3;
    public int starsForTimeBonus = 1;
    public int baseExperience = 50;

    [Header("Dialogue")]
    public LevelDialogue[] preGameDialogue;
    public LevelDialogue[] postWinDialogue;
    public LevelDialogue[] postLoseDialogue;
}

[System.Serializable]
public struct LevelDialogue
{
    public string speaker;
    [TextArea(2, 4)]
    public string text;
    public Sprite portrait;
}

public enum AIPersonality
{
    Aggressive,
    Defensive,
    Balanced,
    Tactical,
    Endgame,
    Boss
}
