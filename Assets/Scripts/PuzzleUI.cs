using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PuzzleUI : MonoBehaviour
{
    [Header("Main Panel")]
    public GameObject puzzlePanel;
    public TextMeshProUGUI puzzleNameText;
    public TextMeshProUGUI puzzleDescriptionText;
    public TextMeshProUGUI difficultyText;
    public Image[] difficultyStars;

    [Header("Feedback")]
    public TextMeshProUGUI feedbackText;
    public GameObject hintPanel;
    public TextMeshProUGUI hintText;

    [Header("Buttons")]
    public Button hintButton;
    public Button resetButton;
    public Button exitButton;

    [Header("Completion")]
    public GameObject completionPanel;
    public TextMeshProUGUI completionTitleText;
    public TextMeshProUGUI completionStatsText;
    public Image[] completionStars;
    public Button nextPuzzleButton;
    public Button backToMenuButton;

    [Header("Selection")]
    public GameObject selectionPanel;
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;
    public Button expertButton;
    public Button backButton;

    [Header("Colors")]
    public Color starActiveColor = Color.yellow;
    public Color starInactiveColor = Color.gray;

    private void Start()
    {
        SetupButtons();
        HideAll();
    }

    private void SetupButtons()
    {
        if (hintButton != null)
            hintButton.onClick.AddListener(OnHintClicked);

        if (resetButton != null)
            resetButton.onClick.AddListener(OnResetClicked);

        if (exitButton != null)
            exitButton.onClick.AddListener(OnExitClicked);

        if (nextPuzzleButton != null)
            nextPuzzleButton.onClick.AddListener(OnNextPuzzleClicked);

        if (backToMenuButton != null)
            backToMenuButton.onClick.AddListener(OnBackToMenuClicked);

        if (easyButton != null)
            easyButton.onClick.AddListener(() => StartRandomPuzzle(PuzzleDifficulty.Easy));

        if (mediumButton != null)
            mediumButton.onClick.AddListener(() => StartRandomPuzzle(PuzzleDifficulty.Medium));

        if (hardButton != null)
            hardButton.onClick.AddListener(() => StartRandomPuzzle(PuzzleDifficulty.Hard));

        if (expertButton != null)
            expertButton.onClick.AddListener(() => StartRandomPuzzle(PuzzleDifficulty.Expert));

        if (backButton != null)
            backButton.onClick.AddListener(OnBackClicked);
    }

    public void ShowSelection()
    {
        HideAll();
        
        // Ativa o container pai primeiro
        if (transform.parent != null)
            transform.parent.gameObject.SetActive(true);
        
        if (selectionPanel != null)
            selectionPanel.SetActive(true);
    }

    public void ShowPuzzle(PuzzleData puzzle)
    {
        HideAll();

        if (puzzlePanel != null)
            puzzlePanel.SetActive(true);

        if (puzzleNameText != null)
            puzzleNameText.text = puzzle.puzzleName;

        if (puzzleDescriptionText != null)
            puzzleDescriptionText.text = puzzle.description;

        if (difficultyText != null)
            difficultyText.text = $"Dificuldade: {GetDifficultyName(puzzle.difficulty)}";

        UpdateStars(difficultyStars, GetDifficultyStars(puzzle.difficulty));

        if (hintPanel != null)
            hintPanel.SetActive(false);

        if (feedbackText != null)
            feedbackText.gameObject.SetActive(false);
    }

    public void ShowFeedback(string message, bool isPositive)
    {
        if (feedbackText != null)
        {
            feedbackText.text = message;
            feedbackText.color = isPositive ? Color.green : Color.red;
            feedbackText.gameObject.SetActive(true);

            StopAllCoroutines();
            StartCoroutine(HideFeedbackAfterDelay(2f));
        }
    }

    public void ShowHint(string hint)
    {
        if (hintPanel != null)
            hintPanel.SetActive(true);

        if (hintText != null)
            hintText.text = hint;

        StartCoroutine(HideHintAfterDelay(5f));
    }

    public void ShowCompletion(int stars, int hintsUsed)
    {
        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);

        if (completionPanel != null)
            completionPanel.SetActive(true);

        if (completionTitleText != null)
            completionTitleText.text = "Puzzle Resolvido!";

        if (completionStatsText != null)
            completionStatsText.text = $"Dicas usadas: {hintsUsed}";

        UpdateStars(completionStars, stars);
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

    private IEnumerator HideFeedbackAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (feedbackText != null)
            feedbackText.gameObject.SetActive(false);
    }

    private IEnumerator HideHintAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (hintPanel != null)
            hintPanel.SetActive(false);
    }

    private void HideAll()
    {
        if (puzzlePanel != null) puzzlePanel.SetActive(false);
        if (completionPanel != null) completionPanel.SetActive(false);
        if (selectionPanel != null) selectionPanel.SetActive(false);
    }

    private void OnHintClicked()
    {
        if (PuzzleManager.Instance != null)
            PuzzleManager.Instance.ShowHint();
    }

    private void OnResetClicked()
    {
        if (PuzzleManager.Instance != null)
            PuzzleManager.Instance.ResetPuzzle();
    }

    private void OnExitClicked()
    {
        HideAll();
        
        // Desativa o container pai
        if (transform.parent != null)
            transform.parent.gameObject.SetActive(false);
        
        ModernMenuUI menuUI = FindFirstObjectByType<ModernMenuUI>();
        if (menuUI != null && menuUI.mainMenuPanel != null)
        {
            menuUI.mainMenuPanel.SetActive(true);
        }
    }

    private void OnNextPuzzleClicked()
    {
        ShowSelection();
    }

    private void OnBackToMenuClicked()
    {
        HideAll();
        
        // Desativa o container pai
        if (transform.parent != null)
            transform.parent.gameObject.SetActive(false);
        
        ModernMenuUI menuUI = FindFirstObjectByType<ModernMenuUI>();
        if (menuUI != null && menuUI.mainMenuPanel != null)
        {
            menuUI.mainMenuPanel.SetActive(true);
        }
    }

    private void OnBackClicked()
    {
        HideAll();
        
        // Desativa o container pai
        if (transform.parent != null)
            transform.parent.gameObject.SetActive(false);
        
        ModernMenuUI menuUI = FindFirstObjectByType<ModernMenuUI>();
        if (menuUI != null && menuUI.mainMenuPanel != null)
        {
            menuUI.mainMenuPanel.SetActive(true);
        }
    }

    private void StartRandomPuzzle(PuzzleDifficulty difficulty)
    {
        if (PuzzleManager.Instance != null)
            PuzzleManager.Instance.StartRandomPuzzle(difficulty);
    }

    private string GetDifficultyName(PuzzleDifficulty difficulty)
    {
        switch (difficulty)
        {
            case PuzzleDifficulty.Easy: return "Fácil";
            case PuzzleDifficulty.Medium: return "Médio";
            case PuzzleDifficulty.Hard: return "Difícil";
            case PuzzleDifficulty.Expert: return "Expert";
            default: return "Desconhecido";
        }
    }

    private int GetDifficultyStars(PuzzleDifficulty difficulty)
    {
        switch (difficulty)
        {
            case PuzzleDifficulty.Easy: return 1;
            case PuzzleDifficulty.Medium: return 2;
            case PuzzleDifficulty.Hard: return 3;
            case PuzzleDifficulty.Expert: return 4;
            default: return 1;
        }
    }
}
