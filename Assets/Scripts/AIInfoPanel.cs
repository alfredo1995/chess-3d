using UnityEngine;
using TMPro;

public class AIInfoPanel : MonoBehaviour
{
    public static AIInfoPanel Instance { get; private set; }

    [Header("UI References")]
    public GameObject panelRoot;
    public TextMeshProUGUI statusText;

    [Header("Display Settings")]
    public string thinkingText = "🤖 IA PENSANDO...";
    public string idleText = "🤖 IA: Pronto";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        HidePanel();
    }

    public void ShowPanel()
    {
        if (panelRoot != null)
            panelRoot.SetActive(true);
    }

    public void HidePanel()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    public void SetThinking(bool isThinking)
    {
        if (statusText == null) return;

        if (isThinking)
        {
            UpdateStatus(thinkingText);
        }
        else
        {
            UpdateStatus(idleText);
        }
    }

    public void UpdateStatus(string status)
    {
        if (statusText != null)
        {
            statusText.text = status;
        }
    }

    public void UpdateWithDifficulty(string difficulty, int depth)
    {
        if (statusText != null)
        {
            statusText.text = $"🤖 IA: {difficulty} | Prof: {depth}";
        }
    }

    public void SetAIInfo(bool isThinking, string difficulty, int depth)
    {
        if (statusText == null) return;

        string status = isThinking ? "PENSANDO..." : difficulty;
        statusText.text = $"🤖 {status} | Prof: {depth}";
    }
}
