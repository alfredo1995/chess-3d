using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MultiplayerMenuUI : MonoBehaviour
{
    [Header("Multiplayer Panel")]
    public GameObject multiplayerPanel;

    [Header("Buttons")]
    public Button hostButton;
    public Button joinButton;
    public Button backButton;

    [Header("Status")]
    public TextMeshProUGUI statusText;
    public GameObject loadingIndicator;

    private void Start()
    {
        SetupButtons();
        
        if (multiplayerPanel != null)
            multiplayerPanel.SetActive(false);

        if (loadingIndicator != null)
            loadingIndicator.SetActive(false);
    }

    private void SetupButtons()
    {
        if (hostButton != null)
            hostButton.onClick.AddListener(OnHostClicked);

        if (joinButton != null)
            joinButton.onClick.AddListener(OnJoinClicked);

        if (backButton != null)
            backButton.onClick.AddListener(OnBackClicked);
    }

    private void Update()
    {
        if (GameStateManager.Instance == null) return;

        if (GameStateManager.Instance.CurrentState == GameState.MainMenu)
        {
            UpdateConnectionStatus();
        }
    }

    public void ShowMultiplayerMenu()
    {
        if (multiplayerPanel != null)
            multiplayerPanel.SetActive(true);
        
        UpdateStatus("Escolha uma opção");
    }

    public void HideMultiplayerMenu()
    {
        if (multiplayerPanel != null)
            multiplayerPanel.SetActive(false);
    }

    private void OnHostClicked()
    {
        UpdateStatus("Iniciando como Host...");
        ShowLoading(true);

        if (NetworkManager.Instance != null)
        {
            NetworkManager.Instance.StartHost();
            StartCoroutine(WaitForConnection());
        }
    }

    private void OnJoinClicked()
    {
        UpdateStatus("Conectando ao Host...");
        ShowLoading(true);

        if (NetworkManager.Instance != null)
        {
            NetworkManager.Instance.StartClient();
            StartCoroutine(WaitForConnection());
        }
    }

    private void OnBackClicked()
    {
        HideMultiplayerMenu();
        
        if (NetworkManager.Instance != null)
        {
            NetworkManager.Instance.Shutdown();
        }
    }

    private System.Collections.IEnumerator WaitForConnection()
    {
        float timeout = 10f;
        float elapsed = 0f;

        while (elapsed < timeout)
        {
#if UNITY_NETCODE_GAMEOBJECTS
            if (Unity.Netcode.NetworkManager.Singleton != null && Unity.Netcode.NetworkManager.Singleton.IsConnectedClient)
            {
                UpdateStatus("Conectado! Iniciando jogo...");
                yield return new WaitForSeconds(1f);
                
                StartMultiplayerGame();
                yield break;
            }
#else
            UpdateStatus("Unity Netcode not installed!");
            ShowLoading(false);
            yield break;
#endif

            elapsed += Time.deltaTime;
            yield return null;
        }

        UpdateStatus("Falha na conexão. Tente novamente.");
        ShowLoading(false);
    }

    private void StartMultiplayerGame()
    {
        HideMultiplayerMenu();
        ShowLoading(false);

        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.StartGame(false, false, 0, true);
        }
    }

    private void UpdateConnectionStatus()
    {
#if UNITY_NETCODE_GAMEOBJECTS
        if (Unity.Netcode.NetworkManager.Singleton == null) return;

        if (Unity.Netcode.NetworkManager.Singleton.IsHost)
        {
            UpdateStatus($"Host - Aguardando jogador...");
        }
        else if (Unity.Netcode.NetworkManager.Singleton.IsClient && Unity.Netcode.NetworkManager.Singleton.IsConnectedClient)
        {
            UpdateStatus("Cliente - Conectado");
        }
#else
        UpdateStatus("Unity Netcode not installed!");
#endif
    }

    private void UpdateStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
        
        Debug.Log($"[Multiplayer] {message}");
    }

    private void ShowLoading(bool show)
    {
        if (loadingIndicator != null)
            loadingIndicator.SetActive(show);
    }
}
