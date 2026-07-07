using UnityEngine;
using TMPro;  // این رو عوض کن

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public TextMeshProUGUI coinText;  // این رو عوض کن
    private int totalCoins = 0;

    void Awake()
    {
        Instance = this;
    }

    public void AddCoin(int amount)
    {
        totalCoins += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (coinText != null)
        {
            coinText.text = "Coins: " + totalCoins;
        }
    }
}