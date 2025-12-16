using UnityEngine;
using TMPro;
using System.Data;

public class CoinCounterUI : MonoBehaviour
{
    public TextMeshProUGUI coinText; 
    public void UpdateCoinCount(int current, int total)
    {
        if (coinText != null)
        {
            coinText.text = $"Coins: {current} / {total}"; 
        }
    }
}
