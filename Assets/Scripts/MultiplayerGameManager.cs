using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class MultiplayerGameManager : NetworkBehaviour
{
    public static MultiplayerGameManager Instance;

    [Header("Prefabs")]
    public GameObject coinPrefabBlack, coinPrefabWhite, queenPrefab, strikerPrefab;

    [Header("Positions")]
    public Transform[] coinStartPositions;
    public Transform queenStartPosition;
    public Transform strikerStartPos;

    [Header("UI")]
    public TMPro.TextMeshProUGUI[] playerScoreTexts;
    public TMPro.TextMeshProUGUI turnText;
    public GameObject gameOverPanel;
    public TMPro.TextMeshProUGUI gameOverText;

    // Player data
    public NetworkList<int> playerScores; // Indexed by turn order
    public NetworkVariable<int> currentTurn = new NetworkVariable<int>(0);

    List<ulong> playerClientIds = new List<ulong>();
    GameObject networkedStriker;

    void Awake()
    {
        Instance = this;
        playerScores = new NetworkList<int>();
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            SpawnCoins();
            SpawnStriker();
        }

        // Register players
        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            if (!playerClientIds.Contains(client.ClientId))
            {
                playerClientIds.Add(client.ClientId);
                playerScores.Add(0);
            }
        }
        UpdateUI();
    }

    void Update()
    {
        UpdateUI();
    }

    void UpdateUI()
    {
        // Dynamic player score display
        for (int i = 0; i < playerScores.Count; i++)
        {
            if (playerScoreTexts.Length > i)
            {
                playerScoreTexts[i].text = $"P{i + 1}: {playerScores[i]}";
            }
        }
        if (turnText != null && playerClientIds.Count > 0)
            turnText.text = $"Turn: P{currentTurn.Value + 1}";
    }

    void SpawnCoins()
    {
        foreach (var pos in coinStartPositions)
        {
            GameObject blackCoin = Instantiate(coinPrefabBlack, pos.position, Quaternion.identity);
            blackCoin.GetComponent<NetworkObject>().Spawn();
            GameObject whiteCoin = Instantiate(coinPrefabWhite, pos.position + Vector3.right * 0.05f, Quaternion.identity);
            whiteCoin.GetComponent<NetworkObject>().Spawn();
        }
        // Queen
        var queen = Instantiate(queenPrefab, queenStartPosition.position, Quaternion.identity);
        queen.GetComponent<NetworkObject>().Spawn();
    }

    void SpawnStriker()
    {
        networkedStriker = Instantiate(strikerPrefab, strikerStartPos.position, Quaternion.identity);
        var netObj = networkedStriker.GetComponent<NetworkObject>();
        netObj.Spawn();
        netObj.ChangeOwnership(playerClientIds[currentTurn.Value]); // Set to first player
    }

    public void NextTurn()
    {
        if (!IsServer) return;
        currentTurn.Value = (currentTurn.Value + 1) % playerScores.Count;
        networkedStriker.GetComponent<NetworkObject>().ChangeOwnership(playerClientIds[currentTurn.Value]);
        networkedStriker.GetComponent<StrikerControllerNet>().ResetStrikerForNextPlayer();
    }

    // Call this from BoardScript when coin pocketed
    [ServerRpc(RequireOwnership = false)]
    public void AddScoreServerRpc(int playerIdx, int amount)
    {
        playerScores[playerIdx] += amount;
    }

    public void GameOver(int winnerIdx)
    {
        if (IsServer) GameOverClientRpc(winnerIdx);
    }

    [ClientRpc]
    void GameOverClientRpc(int winnerIdx)
    {
        gameOverPanel.SetActive(true);
        if (winnerIdx >= 0)
            gameOverText.text = $"Player {winnerIdx + 1} Wins!";
        else
            gameOverText.text = "Draw!";
    }

    public int GetCurrentPlayerIndex() => currentTurn.Value;
    public ulong GetCurrentPlayerClientId() => playerClientIds[currentTurn.Value];
    public int GetPlayerCount() => playerClientIds.Count;
}