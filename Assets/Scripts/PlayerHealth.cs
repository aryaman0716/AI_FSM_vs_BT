using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;

    public GameManager gameManager;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void ApplyDamage(float dps)
    {
        currentHealth -= dps * Time.deltaTime;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }
        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player has died.");
        PlayerMovement playerMovement = GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }
        if (gameManager != null)
        {
            gameManager.OnPlayerDeath();
        }
    }
    public void ResetHealth()
    {
        currentHealth = maxHealth;
        Debug.Log("Player health has been reset.");
    }
    public float GetCurrentHealth()
    {
        return currentHealth;
    }
    public float GetMaxHealth()
    {
        return maxHealth;
    }
    public float GetHealthPercentage()
    {
        return (currentHealth / maxHealth);  
    }
}

