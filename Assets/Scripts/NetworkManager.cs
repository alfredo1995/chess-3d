using UnityEngine;

#if UNITY_NETCODE_GAMEOBJECTS
using Unity.Netcode;
#endif

public class NetworkManager : MonoBehaviour
{
    public static NetworkManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartHost()
    {
#if UNITY_NETCODE_GAMEOBJECTS
        Debug.Log("Starting as Host...");
        Unity.Netcode.NetworkManager.Singleton.StartHost();
#else
        Debug.LogError("Unity Netcode for GameObjects not installed! Please install via Package Manager.");
#endif
    }

    public void StartClient()
    {
#if UNITY_NETCODE_GAMEOBJECTS
        Debug.Log("Starting as Client...");
        Unity.Netcode.NetworkManager.Singleton.StartClient();
#else
        Debug.LogError("Unity Netcode for GameObjects not installed! Please install via Package Manager.");
#endif
    }

    public void Shutdown()
    {
#if UNITY_NETCODE_GAMEOBJECTS
        if (Unity.Netcode.NetworkManager.Singleton != null)
        {
            Unity.Netcode.NetworkManager.Singleton.Shutdown();
        }
#else
        Debug.LogWarning("Unity Netcode for GameObjects not installed.");
#endif
    }
}
