using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image healthBarFill;
    public PlayerHealth playerHealth;

    void Start()
    {
        if (playerHealth != null)
        {
            UpdateHealthBar(playerHealth.GetHealthPercentage());
        }
    }
    void Update()
    {
        if (playerHealth != null)
        {
            UpdateHealthBar(playerHealth.GetHealthPercentage());
        }
    }
    void UpdateHealthBar(float healthPercentage)
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = healthPercentage;

            if (healthPercentage > 0.5f)
            {
                healthBarFill.color = Color.green;
            }
            else if (healthPercentage > 0.2f)
            {
                healthBarFill.color = Color.yellow;
            }
            else
            {
                healthBarFill.color = Color.red;
            }
        }
    }
}
