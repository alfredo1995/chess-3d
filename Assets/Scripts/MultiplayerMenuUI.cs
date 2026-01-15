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

    [Header("Player Name")]
    public TMP_InputField playerNameInput;
    public TextMeshProUGUI playerStatsText;

    private void Start()
    {
        SetupButtons();
        SetupPlayerName();
        
        if (multiplayerPanel != null)
            multiplayerPanel.SetActive(false);

        if (loadingIndicator != null)
            loadingIndicator.SetActive(false);
    }

    private void SetupPlayerName()
    {
        if (PlayerData.Instance != null && playerNameInput != null)
        {
            playerNameInput.text = PlayerData.Instance.PlayerName;
            playerNameInput.onValueChanged.AddListener(OnPlayerNameChanged);
            playerNameInput.characterLimit = 15;
        }

        UpdatePlayerStats();
    }

    private void OnPlayerNameChanged(string newName)
    {
        if (PlayerData.Instance != null)
        {
            PlayerData.Instance.SetPlayerName(newName);
        }
    }

    private void UpdatePlayerStats()
    {
        if (PlayerData.Instance != null && playerStatsText != null)
        {
            int total = PlayerData.Instance.GetTotalGames();
            float winRate = PlayerData.Instance.GetWinRate();
            
            playerStatsText.text = $"{PlayerData.Instance.GetStatsString()}\n" +
                                  $"Total: {total} | Taxa: {winRate:F1}%";
        }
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
        
        UpdatePlayerStats();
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
