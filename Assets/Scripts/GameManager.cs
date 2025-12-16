using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject victoryUI;
    public GameObject gameOverUI;

    [Header("Game Objects")]
    public GameObject player;
    public GameObject guardFSM;
    public GameObject guardBT;
    public CoinManager coinManager;

    private bool isGameOver = false;

    private Vector3 playerStartPosition;
    private Vector3 guardFSMStartPosition;
    private Vector3 guardBTStartPosition;

    void Start()
    {
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }
        if (victoryUI != null)
        {
            victoryUI.SetActive(false);
        }
        // We store the initial positions of all game objects to reset them later
        if (player != null)
        {
            playerStartPosition = player.transform.position;
        }
        if (guardFSM != null)
        {
            guardFSMStartPosition = guardFSM.transform.position;
        }
        if (guardBT != null)
        {
            guardBTStartPosition = guardBT.transform.position;
        }
        Time.timeScale = 1f;
    }
    public void OnPlayerDeath()
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("Player has died. Game Over!");
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }
        Time.timeScale = 0f;
    }
    public void OnVictory()
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("Victory! All coins have been collected.");
        if (victoryUI != null)
        {
            victoryUI.SetActive(true);
        }
        Time.timeScale = 0f;
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;

        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }
        if (victoryUI != null)
        {
            victoryUI.SetActive(false);
        }
        isGameOver = false;

        //Reset player's position and health
        if (player != null)
        {
            player.transform.position = playerStartPosition;

            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.ResetHealth();
            }
            PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.enabled = true;  // Re-enable player movement
            }
        }
        if (guardFSM != null)
        {
            guardFSM.transform.position = guardFSMStartPosition;
        }
        if (guardBT != null)
        {
            guardBT.transform.position = guardBTStartPosition;
        }
        if (coinManager != null)
        {
            coinManager.ResetCoins();
        }
    }
    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();  
    }
}





