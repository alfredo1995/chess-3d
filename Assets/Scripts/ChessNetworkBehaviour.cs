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

    public bool IsWhiteTurn => isWhiteTurnNetwork.Value;
    public bool IsMultiplayerGame => isMultiplayerGame.Value;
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
        bool isWhitePlayer = clientId == 0;
        bool isCurrentTurnWhite = isWhiteTurnNetwork.Value;
        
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
