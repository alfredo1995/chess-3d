using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance { get; private set; }

    public string PlayerName { get; private set; } = "Jogador";
    public int Wins { get; private set; }
    public int Losses { get; private set; }
    public int Draws { get; private set; }

    private const string PLAYER_NAME_KEY = "PlayerName";
    private const string WINS_KEY = "PlayerWins";
    private const string LOSSES_KEY = "PlayerLosses";
    private const string DRAWS_KEY = "PlayerDraws";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadPlayerData();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadPlayerData()
    {
        PlayerName = PlayerPrefs.GetString(PLAYER_NAME_KEY, "Jogador");
        Wins = PlayerPrefs.GetInt(WINS_KEY, 0);
        Losses = PlayerPrefs.GetInt(LOSSES_KEY, 0);
        Draws = PlayerPrefs.GetInt(DRAWS_KEY, 0);
    }

    public void SetPlayerName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            PlayerName = "Jogador";
        }
        else
        {
            PlayerName = name.Trim();
            if (PlayerName.Length > 15)
                PlayerName = PlayerName.Substring(0, 15);
        }
        
        PlayerPrefs.SetString(PLAYER_NAME_KEY, PlayerName);
        PlayerPrefs.Save();
        
        Debug.Log($"Nome do jogador definido: {PlayerName}");
    }

    public void AddWin()
    {
        Wins++;
        PlayerPrefs.SetInt(WINS_KEY, Wins);
        PlayerPrefs.Save();
        Debug.Log($"Vitória registrada! Total: {Wins}");
    }

    public void AddLoss()
    {
        Losses++;
        PlayerPrefs.SetInt(LOSSES_KEY, Losses);
        PlayerPrefs.Save();
        Debug.Log($"Derrota registrada! Total: {Losses}");
    }

    public void AddDraw()
    {
        Draws++;
        PlayerPrefs.SetInt(DRAWS_KEY, Draws);
        PlayerPrefs.Save();
        Debug.Log($"Empate registrado! Total: {Draws}");
    }

    public void ResetStats()
    {
        Wins = 0;
        Losses = 0;
        Draws = 0;
        PlayerPrefs.SetInt(WINS_KEY, 0);
        PlayerPrefs.SetInt(LOSSES_KEY, 0);
        PlayerPrefs.SetInt(DRAWS_KEY, 0);
        PlayerPrefs.Save();
        Debug.Log("Estatísticas resetadas!");
    }

    public string GetStatsString()
    {
        return $"V: {Wins} | D: {Losses} | E: {Draws}";
    }

    public int GetTotalGames()
    {
        return Wins + Losses + Draws;
    }

    public float GetWinRate()
    {
        int total = GetTotalGames();
        if (total == 0) return 0f;
        return (float)Wins / total * 100f;
    }
}
