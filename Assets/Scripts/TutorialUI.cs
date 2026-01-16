using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class TutorialUI : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject tutorialPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI feedbackText;
    public TextMeshProUGUI progressText;
    public Button nextButton;
    public Button skipButton;
    public GameObject completionPanel;
    public TextMeshProUGUI completionText;

    [Header("Animation")]
    public float feedbackDuration = 2f;

    private void Start()
    {
        if (nextButton != null)
            nextButton.onClick.AddListener(OnNextClicked);

        if (skipButton != null)
            skipButton.onClick.AddListener(OnSkipClicked);

        Hide();
    }

    public void ShowStep(TutorialStep step)
    {
        Debug.Log($"TutorialUI.ShowStep() chamado para: {step?.stepTitle ?? "NULL"}");
        
        if (tutorialPanel != null)
        {
            Debug.Log("Ativando tutorialPanel");
            tutorialPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("tutorialPanel é null!");
        }

        if (titleText != null)
            titleText.text = step.stepTitle;

        if (descriptionText != null)
            descriptionText.text = step.stepDescription;

        if (progressText != null && TutorialManager.Instance != null)
        {
            int current = step.stepIndex + 1;
            int total = TutorialManager.Instance.tutorialSteps.Length;
            progressText.text = $"Passo {current}/{total}";
        }

        if (nextButton != null)
            nextButton.gameObject.SetActive(step.autoCompleteDelay > 0 || !step.requiresMove);

        if (feedbackText != null)
            feedbackText.gameObject.SetActive(false);

        if (completionPanel != null)
            completionPanel.SetActive(false);
            
        Debug.Log("ShowStep concluído!");
    }

    public void ShowFeedback(string message, bool isPositive)
    {
        if (feedbackText != null)
        {
            feedbackText.text = message;
            feedbackText.color = isPositive ? Color.green : Color.red;
            feedbackText.gameObject.SetActive(true);

            StopAllCoroutines();
            StartCoroutine(HideFeedbackAfterDelay());
        }
    }

    private IEnumerator HideFeedbackAfterDelay()
    {
        yield return new WaitForSeconds(feedbackDuration);
        if (feedbackText != null)
            feedbackText.gameObject.SetActive(false);
    }

    public void ShowCompletion()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);

        if (completionPanel != null)
        {
            completionPanel.SetActive(true);
            
            if (completionText != null)
                completionText.text = "Parabéns! Você completou o tutorial!\n\nAgora você está pronto para jogar!";
        }
    }

    public void Hide()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);

        if (completionPanel != null)
            completionPanel.SetActive(false);
    }

    private void OnNextClicked()
    {
        if (TutorialManager.Instance != null)
            TutorialManager.Instance.CompleteCurrentStep();
    }

    private void OnSkipClicked()
    {
        if (TutorialManager.Instance != null)
            TutorialManager.Instance.StopTutorial();

        Hide();
    }
}
