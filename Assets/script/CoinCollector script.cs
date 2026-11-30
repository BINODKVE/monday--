using UnityEngine;
using TMPro;

public class CoinCollector : MonoBehaviour
{
    public TMP_Text coinText;

    private int totalCoins = 0;

    private void Start()
    {
        UpdateCoinText();
    }

    public void AddCoin()
    {
        totalCoins++;
        UpdateCoinText();
    }

    private void UpdateCoinText()
    {
        if (coinText != null)
        {
            coinText.text = "Coins: " + totalCoins;
        }
    }
}