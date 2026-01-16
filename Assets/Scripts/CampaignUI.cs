using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class CampaignUI : MonoBehaviour
{
    [Header("Level Selection")]
    public GameObject levelSelectionPanel;
    public Transform levelButtonContainer;
    public GameObject levelButtonPrefab;

    [Header("Dialogue")]
    public GameObject dialoguePanel;
    public Image portraitImage;
    public TextMeshProUGUI speakerText;
    public TextMeshProUGUI dialogueText;
    public Button continueButton;

    [Header("Completion")]
    public GameObject levelCompletionPanel;
    public TextMeshProUGUI completionTitleText;
    public TextMeshProUGUI completionStatsText;
    public Image[] completionStars;
    public Button retryButton;
    public Button nextLevelButton;
    public Button backButton;

    [Header("Campaign Complete")]
    public GameObject campaignCompletePanel;
    public TextMeshProUGUI campaignCompleteText;

    [Header("Locked Level")]
    public GameObject lockedLevelPanel;
    public TextMeshProUGUI lockedRequirementsText;
    public Button lockedOkButton;

    [Header("Colors")]
    public Color starActiveColor = Color.yellow;
    public Color starInactiveColor = Color.gray;

    private CampaignLevel currentLevel;
    private int dialogueIndex = 0;
    private LevelDialogue[] currentDialogue;

    private void Start()
    {
        SetupButtons();
        HideAll();
    }

    private void SetupButtons()
    {
        if (continueButton != null)
            continueButton.onClick.AddListener(OnContinueDialogue);

        if (retryButton != null)
            retryButton.onClick.AddListener(OnRetryClicked);

        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(OnNextLevelClicked);

        if (backButton != null)
            backButton.onClick.AddListener(OnBackClicked);

        if (lockedOkButton != null)
            lockedOkButton.onClick.AddListener(HideLockedPanel);
    }

    public void ShowLevelSelection()
    {
        HideAll();
        
        // Ativa o container pai primeiro
        if (transform.parent != null)
            transform.parent.gameObject.SetActive(true);

        if (levelSelectionPanel != null)
            levelSelectionPanel.SetActive(true);

        PopulateLevelButtons();
    }

    private void PopulateLevelButtons()
    {
        if (levelButtonContainer == null || CampaignManager.Instance == null) return;

        foreach (Transform child in levelButtonContainer)
            Destroy(child.gameObject);

        for (int i = 0; i < CampaignManager.Instance.campaignLevels.Length; i++)
        {
            CampaignLevel level = CampaignManager.Instance.campaignLevels[i];
            CreateLevelButton(level, i);
        }
    }

    private void CreateLevelButton(CampaignLevel level, int index)
    {
        if (levelButtonPrefab == null) return;

        GameObject buttonObj = Instantiate(levelButtonPrefab, levelButtonContainer);
        
        Button button = buttonObj.GetComponent<Button>();
        if (button != null)
        {
            bool isUnlocked = CampaignManager.Instance.IsLevelUnlocked(level);
            button.interactable = isUnlocked;
            button.onClick.AddListener(() => CampaignManager.Instance.StartLevel(index));
        }

        TextMeshProUGUI[] texts = buttonObj.GetComponentsInChildren<TextMeshProUGUI>();
        if (texts.Length > 0)
            texts[0].text = level.levelName;

        Image[] stars = buttonObj.GetComponentsInChildren<Image>();
        int earnedStars = CampaignManager.Instance.GetLevelStars(index);
        UpdateStars(stars, earnedStars);
    }

    public void ShowPreGameDialogue(CampaignLevel level)
    {
        currentLevel = level;
        currentDialogue = level.preGameDialogue;
        dialogueIndex = 0;

        if (currentDialogue != null && currentDialogue.Length > 0)
        {
            ShowDialogue();
        }
        else
        {
            StartLevel();
        }
    }

    public void ShowPostGameDialogue(CampaignLevel level, bool victory, int stars)
    {
        currentLevel = level;
        currentDialogue = victory ? level.postWinDialogue : level.postLoseDialogue;
        dialogueIndex = 0;

        if (currentDialogue != null && currentDialogue.Length > 0)
        {
            ShowDialogue();
        }
        else
        {
            ShowLevelCompletion(victory, stars);
        }
    }

    private void ShowDialogue()
    {
        HideAll();

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        if (dialogueIndex < currentDialogue.Length)
        {
            LevelDialogue dialogue = currentDialogue[dialogueIndex];

            if (speakerText != null)
                speakerText.text = dialogue.speaker;

            if (dialogueText != null)
                dialogueText.text = dialogue.text;

            if (portraitImage != null && dialogue.portrait != null)
                portraitImage.sprite = dialogue.portrait;
        }
    }

    private void OnContinueDialogue()
    {
        dialogueIndex++;

        if (dialogueIndex < currentDialogue.Length)
        {
            ShowDialogue();
        }
        else
        {
            if (dialoguePanel != null)
                dialoguePanel.SetActive(false);

            if (currentDialogue == currentLevel.preGameDialogue)
            {
                StartLevel();
            }
            else
            {
                int stars = CampaignManager.Instance.GetLevelStars(currentLevel.levelNumber);
                bool victory = currentDialogue == currentLevel.postWinDialogue;
                ShowLevelCompletion(victory, stars);
            }
        }
    }

    private void StartLevel()
    {
        if (CampaignManager.Instance != null)
            CampaignManager.Instance.BeginLevelGameplay();
    }

    public void ShowLevelCompletion(bool victory, int stars)
    {
        HideAll();

        if (levelCompletionPanel != null)
            levelCompletionPanel.SetActive(true);

        if (completionTitleText != null)
            completionTitleText.text = victory ? "VITÓRIA!" : "DERROTA";

        if (completionStatsText != null)
        {
            if (victory)
                completionStatsText.text = $"Você completou {currentLevel.levelName}!";
            else
                completionStatsText.text = "Tente novamente!";
        }

        if (victory)
            UpdateStars(completionStars, stars);

        if (nextLevelButton != null)
            nextLevelButton.gameObject.SetActive(victory);

        if (retryButton != null)
            retryButton.gameObject.SetActive(!victory);
    }

    public void ShowCampaignComplete()
    {
        HideAll();

        if (campaignCompletePanel != null)
            campaignCompletePanel.SetActive(true);

        if (campaignCompleteText != null)
        {
            int totalStars = CampaignManager.Instance.GetTotalStars();
            int experience = CampaignManager.Instance.GetPlayerExperience();
            campaignCompleteText.text = $"Parabéns!\n\nVocê completou toda a campanha!\n\nEstrelas totais: {totalStars}\nExperiência: {experience}";
        }
    }

    public void ShowLevelLocked(CampaignLevel level)
    {
        HideAll();

        if (lockedLevelPanel != null)
            lockedLevelPanel.SetActive(true);

        if (lockedRequirementsText != null)
        {
            string requirements = $"Requisitos para {level.levelName}:\n\n";
            
            if (level.requiredLevel > 0)
                requirements += $"• Complete o nível {level.requiredLevel}\n";
            
            if (level.requiredStars > 0)
                requirements += $"• Tenha {level.requiredStars} estrelas\n";

            int currentStars = CampaignManager.Instance.GetTotalStars();
            requirements += $"\nSuas estrelas: {currentStars}";

            lockedRequirementsText.text = requirements;
        }
    }

    private void HideLockedPanel()
    {
        if (lockedLevelPanel != null)
            lockedLevelPanel.SetActive(false);

        ShowLevelSelection();
    }

    private void UpdateStars(Image[] stars, int count)
    {
        if (stars == null) return;

        for (int i = 0; i < stars.Length; i++)
        {
            if (stars[i] != null)
                stars[i].color = i < count ? starActiveColor : starInactiveColor;
        }
    }

    private void HideAll()
    {
        if (levelSelectionPanel != null) levelSelectionPanel.SetActive(false);
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (levelCompletionPanel != null) levelCompletionPanel.SetActive(false);
        if (campaignCompletePanel != null) campaignCompletePanel.SetActive(false);
        if (lockedLevelPanel != null) lockedLevelPanel.SetActive(false);
    }

    private void OnRetryClicked()
    {
        if (CampaignManager.Instance != null)
            CampaignManager.Instance.RetryLevel();
    }

    private void OnNextLevelClicked()
    {
        if (CampaignManager.Instance != null)
            CampaignManager.Instance.NextLevel();
    }

    private void OnBackClicked()
    {
        ShowLevelSelection();
    }
}
