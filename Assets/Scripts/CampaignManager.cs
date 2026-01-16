using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class CampaignManager : MonoBehaviour
{
    public static CampaignManager Instance { get; private set; }

    [Header("Campaign Levels")]
    public CampaignLevel[] campaignLevels;
    private CampaignLevel currentLevel;

    [Header("References")]
    public CampaignUI campaignUI;

    [Header("Events")]
    public UnityEvent<CampaignLevel> onLevelStarted;
    public UnityEvent<int> onLevelCompleted;
    public UnityEvent onCampaignCompleted;

    private int currentLevelIndex = 0;
    private int totalStars = 0;
    private int playerExperience = 0;
    private Dictionary<int, int> levelStars = new Dictionary<int, int>();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        LoadProgress();
    }

    public void StartLevel(int levelNumber)
    {
        if (levelNumber < 0 || levelNumber >= campaignLevels.Length)
        {
            Debug.LogWarning($"Invalid level number: {levelNumber}");
            return;
        }

        CampaignLevel level = campaignLevels[levelNumber];

        if (!IsLevelUnlocked(level))
        {
            Debug.LogWarning($"Level {levelNumber} is locked!");
            if (campaignUI != null)
                campaignUI.ShowLevelLocked(level);
            return;
        }

        currentLevel = level;
        currentLevelIndex = levelNumber;

        if (campaignUI != null)
            campaignUI.ShowPreGameDialogue(level);

        onLevelStarted?.Invoke(level);
    }

    public void BeginLevelGameplay()
    {
        if (currentLevel == null) return;

        if (GameStateManager.Instance != null)
        {
            bool aiPlaysWhite = currentLevel.aiPlaysWhite;
            int aiDepth = currentLevel.aiDepth;

            GameStateManager.Instance.StartGame(true, aiPlaysWhite, aiDepth);
        }
    }

    public void OnLevelWin(bool timeBonus = false)
    {
        if (currentLevel == null) return;

        int starsEarned = currentLevel.starsForWin;
        if (timeBonus)
            starsEarned += currentLevel.starsForTimeBonus;

        if (!levelStars.ContainsKey(currentLevelIndex) || levelStars[currentLevelIndex] < starsEarned)
        {
            int previousStars = levelStars.ContainsKey(currentLevelIndex) ? levelStars[currentLevelIndex] : 0;
            int starDifference = starsEarned - previousStars;

            levelStars[currentLevelIndex] = starsEarned;
            totalStars += starDifference;
        }

        playerExperience += currentLevel.baseExperience;
        SaveProgress();

        onLevelCompleted?.Invoke(starsEarned);

        if (campaignUI != null)
            campaignUI.ShowPostGameDialogue(currentLevel, true, starsEarned);

        if (currentLevelIndex == campaignLevels.Length - 1)
        {
            onCampaignCompleted?.Invoke();
        }
    }

    public void OnLevelLose()
    {
        if (currentLevel == null) return;

        if (campaignUI != null)
            campaignUI.ShowPostGameDialogue(currentLevel, false, 0);
    }

    public void RetryLevel()
    {
        if (currentLevel != null)
        {
            StartLevel(currentLevelIndex);
        }
    }

    public void NextLevel()
    {
        int next = currentLevelIndex + 1;
        if (next < campaignLevels.Length)
        {
            StartLevel(next);
        }
        else
        {
            if (campaignUI != null)
                campaignUI.ShowCampaignComplete();
        }
    }

    public bool IsLevelUnlocked(CampaignLevel level)
    {
        if (level.levelNumber == 0) return true;

        if (level.requiredLevel > 0 && !levelStars.ContainsKey(level.requiredLevel - 1))
            return false;

        if (level.requiredStars > 0 && totalStars < level.requiredStars)
            return false;

        return true;
    }

    public int GetLevelStars(int levelNumber)
    {
        return levelStars.ContainsKey(levelNumber) ? levelStars[levelNumber] : 0;
    }

    public int GetTotalStars()
    {
        return totalStars;
    }

    public int GetPlayerExperience()
    {
        return playerExperience;
    }

    public int GetPlayerLevel()
    {
        return 1 + (playerExperience / 100);
    }

    public void ValidateMove(Vector2Int from, Vector2Int to)
    {
        if (currentLevel == null) return;

        Debug.Log($"Movimento detectado na campanha: {from} -> {to}");
    }

    private void LoadProgress()
    {
        totalStars = PlayerPrefs.GetInt("CampaignTotalStars", 0);
        playerExperience = PlayerPrefs.GetInt("CampaignExperience", 0);

        for (int i = 0; i < campaignLevels.Length; i++)
        {
            int stars = PlayerPrefs.GetInt($"CampaignLevel_{i}_Stars", 0);
            if (stars > 0)
                levelStars[i] = stars;
        }
    }

    private void SaveProgress()
    {
        PlayerPrefs.SetInt("CampaignTotalStars", totalStars);
        PlayerPrefs.SetInt("CampaignExperience", playerExperience);

        foreach (var kvp in levelStars)
        {
            PlayerPrefs.SetInt($"CampaignLevel_{kvp.Key}_Stars", kvp.Value);
        }

        PlayerPrefs.Save();
    }
}
