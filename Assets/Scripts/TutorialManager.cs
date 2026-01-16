using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    [Header("Tutorial Steps")]
    public TutorialStep[] tutorialSteps;
    private int currentStepIndex = 0;

    [Header("References")]
    public ChessboardManager chessboardManager;
    public TutorialUI tutorialUI;

    [Header("Highlight Settings")]
    public Material highlightMaterial;
    public Color highlightColor = Color.yellow;
    private GameObject currentHighlight;

    [Header("Events")]
    public UnityEvent<TutorialStep> onStepStarted;
    public UnityEvent<TutorialStep> onStepCompleted;
    public UnityEvent onTutorialCompleted;

    private bool isActive = false;
    private bool waitingForMove = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void StartTutorial()
    {
        Debug.Log("TutorialManager.StartTutorial() chamado!");
        
        if (tutorialSteps == null || tutorialSteps.Length == 0)
        {
            Debug.LogWarning("No tutorial steps configured!");
            return;
        }

        if (tutorialUI == null)
        {
            Debug.LogError("TutorialUI não está configurado no TutorialManager!");
            return;
        }

        Debug.Log($"Iniciando tutorial com {tutorialSteps.Length} passos");
        isActive = true;
        currentStepIndex = 0;
        ShowStep(tutorialSteps[0]);
    }

    public void StopTutorial()
    {
        isActive = false;
        ClearHighlight();
        if (tutorialUI != null)
            tutorialUI.Hide();
    }

    private void ShowStep(TutorialStep step)
    {
        if (step == null)
        {
            Debug.LogError("TutorialStep é null!");
            return;
        }

        Debug.Log($"Mostrando passo {currentStepIndex + 1}/{tutorialSteps.Length}: {step.stepTitle}");
        ClearHighlight();

        if (tutorialUI != null)
        {
            Debug.Log("Chamando tutorialUI.ShowStep()");
            tutorialUI.ShowStep(step);
        }
        else
        {
            Debug.LogError("tutorialUI é null em ShowStep!");
        }

        if (step.usesCustomBoard && !string.IsNullOrEmpty(step.fenPosition))
        {
            LoadBoardFromFEN(step.fenPosition);
        }

        if (step.highlightPiece)
        {
            HighlightPosition(step.highlightPosition);
        }

        if (step.requiresMove)
        {
            waitingForMove = true;
            Debug.Log("Passo requer movimento do jogador");
        }
        else if (step.autoCompleteDelay > 0)
        {
            Debug.Log($"Passo será auto-completado em {step.autoCompleteDelay}s");
            StartCoroutine(AutoCompleteStep(step.autoCompleteDelay));
        }
        else
        {
            Debug.LogWarning("Passo não requer movimento nem tem auto-complete. Use o botão 'PULAR'.");
        }

        onStepStarted?.Invoke(step);
    }

    public void ValidateMove(Vector2Int from, Vector2Int to)
    {
        if (!isActive || !waitingForMove) return;

        TutorialStep currentStep = tutorialSteps[currentStepIndex];

        if (currentStep.allowAnyMove || 
            (from == currentStep.requiredFrom && to == currentStep.requiredTo))
        {
            CompleteCurrentStep();
        }
        else
        {
            if (tutorialUI != null)
                tutorialUI.ShowFeedback("Tente novamente! Siga a instrução.", false);
        }
    }

    public void CompleteCurrentStep()
    {
        if (!isActive) return;

        waitingForMove = false;
        TutorialStep currentStep = tutorialSteps[currentStepIndex];

        Debug.Log($"Completando passo {currentStepIndex + 1}/{tutorialSteps.Length}: {currentStep.stepTitle}");

        onStepCompleted?.Invoke(currentStep);

        if (tutorialUI != null && !string.IsNullOrEmpty(currentStep.completionMessage))
        {
            tutorialUI.ShowFeedback(currentStep.completionMessage, true);
        }

        currentStepIndex++;
        Debug.Log($"Próximo índice: {currentStepIndex}/{tutorialSteps.Length}");

        if (currentStepIndex < tutorialSteps.Length)
        {
            Debug.Log($"Avançando para o passo {currentStepIndex + 1}");
            StartCoroutine(NextStepDelay(1f));
        }
        else
        {
            Debug.Log("Tutorial completo! Todos os passos foram concluídos.");
            CompleteTutorial();
        }
    }

    private IEnumerator NextStepDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (currentStepIndex >= 0 && currentStepIndex < tutorialSteps.Length)
        {
            ShowStep(tutorialSteps[currentStepIndex]);
        }
        else
        {
            Debug.LogError($"currentStepIndex ({currentStepIndex}) está fora dos limites! Total de passos: {tutorialSteps.Length}");
            CompleteTutorial();
        }
    }

    private IEnumerator AutoCompleteStep(float delay)
    {
        Debug.Log($"AutoCompleteStep iniciado para passo {currentStepIndex + 1} com delay de {delay}s");
        yield return new WaitForSeconds(delay);
        
        if (isActive && currentStepIndex < tutorialSteps.Length)
        {
            Debug.Log($"Auto-completando passo {currentStepIndex + 1}");
            CompleteCurrentStep();
        }
        else
        {
            Debug.LogWarning($"AutoCompleteStep cancelado. isActive: {isActive}, currentStepIndex: {currentStepIndex}, tutorialSteps.Length: {tutorialSteps.Length}");
        }
    }

    private void CompleteTutorial()
    {
        isActive = false;
        ClearHighlight();
        onTutorialCompleted?.Invoke();

        if (tutorialUI != null)
            tutorialUI.ShowCompletion();

        PlayerPrefs.SetInt("TutorialCompleted", 1);
        PlayerPrefs.Save();
    }

    private void HighlightPosition(Vector2Int position)
    {
        ClearHighlight();

        if (chessboardManager == null) return;

        Vector3 worldPos = chessboardManager.GetWorldPositionFromBoard(position);
        
        currentHighlight = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        currentHighlight.name = "TutorialHighlight";
        currentHighlight.transform.position = worldPos + Vector3.up * 0.1f;
        currentHighlight.transform.localScale = new Vector3(1.2f, 0.05f, 1.2f);

        Renderer renderer = currentHighlight.GetComponent<Renderer>();
        if (highlightMaterial != null)
            renderer.material = highlightMaterial;
        else
            renderer.material.color = highlightColor;

        Destroy(currentHighlight.GetComponent<Collider>());

        StartCoroutine(PulseHighlight());
    }

    private IEnumerator PulseHighlight()
    {
        float time = 0f;
        Vector3 baseScale = new Vector3(1.2f, 0.05f, 1.2f);

        while (currentHighlight != null)
        {
            time += Time.deltaTime * 2f;
            float scale = 1f + Mathf.Sin(time) * 0.2f;
            currentHighlight.transform.localScale = baseScale * scale;
            yield return null;
        }
    }

    private void ClearHighlight()
    {
        if (currentHighlight != null)
        {
            Destroy(currentHighlight);
            currentHighlight = null;
        }
    }

    private void LoadBoardFromFEN(string fen)
    {
        if (chessboardManager != null)
        {
            Debug.Log($"Loading FEN for tutorial: {fen}");
            chessboardManager.LoadFromFEN(fen);
        }
        else
        {
            Debug.LogError("ChessboardManager not assigned to TutorialManager!");
        }
    }

    public bool IsActive()
    {
        return isActive;
    }
}
