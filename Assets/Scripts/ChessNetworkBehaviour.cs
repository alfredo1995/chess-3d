using UnityEngine;

#if UNITY_NETCODE_GAMEOBJECTS
using Unity.Netcode;
#endif

#if UNITY_NETCODE_GAMEOBJECTS
public class ChessNetworkBehaviour : NetworkBehaviour
#else
public class ChessNetworkBehaviour : MonoBehaviour
#endif
{
    public static ChessNetworkBehaviour Instance { get; private set; }

#if UNITY_NETCODE_GAMEOBJECTS
    private NetworkVariable<bool> isWhiteTurnNetwork = new NetworkVariable<bool>(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    private NetworkVariable<bool> isMultiplayerGame = new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    private NetworkVariable<ulong> whitePlayerId = new NetworkVariable<ulong>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    private NetworkVariable<ulong> blackPlayerId = new NetworkVariable<ulong>(1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    
    private NetworkVariable<Unity.Collections.FixedString64Bytes> whitePlayerName = new NetworkVariable<Unity.Collections.FixedString64Bytes>(
        new Unity.Collections.FixedString64Bytes("Brancas"), 
        NetworkVariableReadPermission.Everyone, 
        NetworkVariableWritePermission.Server
    );
    
    private NetworkVariable<Unity.Collections.FixedString64Bytes> blackPlayerName = new NetworkVariable<Unity.Collections.FixedString64Bytes>(
        new Unity.Collections.FixedString64Bytes("Pretas"), 
        NetworkVariableReadPermission.Everyone, 
        NetworkVariableWritePermission.Server
    );

    public bool IsWhiteTurn => isWhiteTurnNetwork.Value;
    public bool IsMultiplayerGame => isMultiplayerGame.Value;
    public string WhitePlayerName => whitePlayerName.Value.ToString();
    public string BlackPlayerName => blackPlayerName.Value.ToString();
#else
    public bool IsWhiteTurn => true;
    public bool IsMultiplayerGame => false;
#endif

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

#if UNITY_NETCODE_GAMEOBJECTS
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        
        if (IsServer)
        {
            isMultiplayerGame.Value = true;
            isWhiteTurnNetwork.Value = true;
            
            whitePlayerId.Value = Unity.Netcode.NetworkManager.Singleton.LocalClientId;
            
            if (PlayerData.Instance != null)
            {
                whitePlayerName.Value = new Unity.Collections.FixedString64Bytes(PlayerData.Instance.PlayerName);
            }
            
            Unity.Netcode.NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        }
        else
        {
            if (PlayerData.Instance != null)
            {
                SendPlayerNameServerRpc(PlayerData.Instance.PlayerName);
            }
        }
        
        whitePlayerName.OnValueChanged += OnPlayerNamesChanged;
        blackPlayerName.OnValueChanged += OnPlayerNamesChanged;
        
        Debug.Log($"Network spawned! IsServer={IsServer}, IsClient={IsClient}, ClientId={OwnerClientId}");
    }

    private void OnClientConnected(ulong clientId)
    {
        if (IsServer && clientId != whitePlayerId.Value)
        {
            blackPlayerId.Value = clientId;
            Debug.Log($"Black player assigned: ClientId {clientId}");
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void SendPlayerNameServerRpc(string playerName, ServerRpcParams serverRpcParams = default)
    {
        var clientId = serverRpcParams.Receive.SenderClientId;
        
        if (clientId == blackPlayerId.Value)
        {
            blackPlayerName.Value = new Unity.Collections.FixedString64Bytes(playerName);
            Debug.Log($"Black player name set to: {playerName}");
        }
    }

    private void OnPlayerNamesChanged(Unity.Collections.FixedString64Bytes oldValue, Unity.Collections.FixedString64Bytes newValue)
    {
        UpdateGameHUD();
    }

    private void UpdateGameHUD()
    {
        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.SetupPlayers(WhitePlayerName, BlackPlayerName);
            
            bool isWhitePlayer = Unity.Netcode.NetworkManager.Singleton.LocalClientId == whitePlayerId.Value;
            GameHUD.Instance.SetLocalPlayerIndicator(isWhitePlayer);
        }
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        
        whitePlayerName.OnValueChanged -= OnPlayerNamesChanged;
        blackPlayerName.OnValueChanged -= OnPlayerNamesChanged;
        
        if (IsServer)
        {
            Unity.Netcode.NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void RequestMoveServerRpc(int fromX, int fromY, int toX, int toY, ServerRpcParams serverRpcParams = default)
    {
        var clientId = serverRpcParams.Receive.SenderClientId;
        Debug.Log($"Move request from client {clientId}: ({fromX},{fromY}) -> ({toX},{toY})");

        if (!ValidatePlayerTurn(clientId))
        {
            Debug.LogWarning($"Invalid turn for client {clientId}");
            return;
        }

        if (BoardManager.Instance != null)
        {
            bool moveSuccess = BoardManager.Instance.NetworkMove(fromX, fromY, toX, toY);
            
            if (moveSuccess)
            {
                isWhiteTurnNetwork.Value = !isWhiteTurnNetwork.Value;
                BroadcastMoveClientRpc(fromX, fromY, toX, toY);
            }
        }
    }

    [ClientRpc]
    private void BroadcastMoveClientRpc(int fromX, int fromY, int toX, int toY)
    {
        if (!IsServer)
        {
            Debug.Log($"Received move: ({fromX},{fromY}) -> ({toX},{toY})");
            if (BoardManager.Instance != null)
            {
                BoardManager.Instance.NetworkMove(fromX, fromY, toX, toY);
            }
        }
    }

    private bool ValidatePlayerTurn(ulong clientId)
    {
        bool isWhitePlayer = (clientId == whitePlayerId.Value);
        bool isCurrentTurnWhite = isWhiteTurnNetwork.Value;
        
        Debug.Log($"Validating turn: ClientId={clientId}, IsWhite={isWhitePlayer}, WhiteTurn={isCurrentTurnWhite}");
        
        return isWhitePlayer == isCurrentTurnWhite;
    }

    [ServerRpc(RequireOwnership = false)]
    public void ResetGameServerRpc()
    {
        if (IsServer)
        {
            isWhiteTurnNetwork.Value = true;
            ResetGameClientRpc();
        }
    }

    [ClientRpc]
    private void ResetGameClientRpc()
    {
        if (BoardManager.Instance != null)
        {
            BoardManager.Instance.ResetGame();
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void EndGameServerRpc(bool whiteWon, ServerRpcParams serverRpcParams = default)
    {
        if (IsServer)
        {
            EndGameClientRpc(whiteWon);
        }
    }

    [ClientRpc]
    private void EndGameClientRpc(bool whiteWon)
    {
        if (PlayerData.Instance == null) return;

        bool isWhitePlayer = Unity.Netcode.NetworkManager.Singleton.LocalClientId == whitePlayerId.Value;
        bool playerWon = (isWhitePlayer && whiteWon) || (!isWhitePlayer && !whiteWon);

        if (playerWon)
        {
            PlayerData.Instance.AddWin();
        }
        else
        {
            PlayerData.Instance.AddLoss();
        }

        if (GameHUD.Instance != null)
        {
            GameHUD.Instance.UpdatePlayerStats();
        }

        string winnerName = whiteWon ? WhitePlayerName : BlackPlayerName;
        string winnerMessage = $"{winnerName} VENCE!";
        
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.EndGame(winnerMessage);
        }

        Debug.Log($"Jogo finalizado! {winnerMessage}, Você venceu: {playerWon}");
    }
#else
    public void RequestMoveServerRpc(int fromX, int fromY, int toX, int toY)
    {
        Debug.LogError("Unity Netcode for GameObjects not installed! Please install via Package Manager.");
    }

    public void ResetGameServerRpc()
    {
        Debug.LogError("Unity Netcode for GameObjects not installed! Please install via Package Manager.");
    }
#endif
}
