using UnityEngine;

public class CoinManager : MonoBehaviour
{
    [Header("Coin Settings")]
    public GameObject coinPrefab;
    public int totalCoins = 10;
    private int collectedCoins = 0;

    [Header("Spawn Area")]
    public float spawnAreaWidth = 18f;
    public float spawnAreaHeight = 13f;
    public Vector2 spawnAreaCenter = Vector2.zero;

    [Header("Game References")]
    public CoinCounterUI coinCounterUI;
    public GameManager gameManager;

    private GameObject currentCoin;

    void Start()
    {
        if (coinPrefab == null)
        {
            Debug.LogError("Coin Prefab is not assigned in the CoinManager.");
            return;
        }
        SpawnCoin();   // Spawn coins at the start of the game

        if (coinCounterUI != null)
        {
            coinCounterUI.UpdateCoinCount(collectedCoins, totalCoins);
        }
    }
    void SpawnCoin()
    {
        // We don't spawn more coins than totalCoins if 10 coins are already collected
        if (collectedCoins >= totalCoins)
        {
            return;
        }
        float randomX = Random.Range(spawnAreaCenter.x - spawnAreaWidth / 2, spawnAreaCenter.x + spawnAreaWidth / 2);
        float randomY = Random.Range(spawnAreaCenter.y - spawnAreaHeight / 2, spawnAreaCenter.y + spawnAreaHeight / 2);
        Vector2 spawnPosition = new Vector2(randomX, randomY);

        // Create the coin at the random position
        currentCoin = Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
    }
    public void CollectCoin()
    {
        collectedCoins++;
        Debug.Log("Coin collected! Total: " + collectedCoins);
        if (coinCounterUI != null)
        {
            coinCounterUI.UpdateCoinCount(collectedCoins, totalCoins);
        }
        if (collectedCoins >= totalCoins)
        {
            Debug.Log("All coins collected! Victory!");
            if (gameManager != null)
            {
                gameManager.OnVictory();
            }
        }
        else
        {
            SpawnCoin(); // Spawn the next coin
        }
    }
    public void ResetCoins()
    {
        if (currentCoin != null)
        {
            Destroy(currentCoin);
        }

        collectedCoins = 0;
        SpawnCoin();
        if (coinCounterUI != null)
        {
            coinCounterUI.UpdateCoinCount(collectedCoins, totalCoins);
        }
        Debug.Log("Coins have been reset.");
    }
    public int GetCollectedCoins()
    {
        return collectedCoins;
    }
    public int GetTotalCoins()
    {
        return totalCoins;
    }
}
