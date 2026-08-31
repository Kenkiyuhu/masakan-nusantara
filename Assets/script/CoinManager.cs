using TMPro;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    public TMP_Text coinText;

    public int coins = 0;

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
            return;
        }
    }

    private void Start()
    {
        UpdateUI();
    }

    public void AddCoin(int amount)
    {
        coins += amount;
        UpdateUI();
    }

    public bool SpendCoin(int amount)
    {
        if (coins >= amount)
        {
            coins -= amount;
            UpdateUI();
            return true;
        }

        return false;
    }

    // =========================
    // RESET COIN
    // =========================

    public void ResetCoins()
    {
        coins = 0;
        UpdateUI();

        Debug.Log("Coin di-reset menjadi 0");
    }

    // =========================
    // UPDATE UI
    // =========================

    public void UpdateUI()
    {
        if (coinText != null)
        {
            coinText.text = coins.ToString();
        }
    }

    // =========================
    // SET UI SCENE BARU
    // =========================

    public void SetCoinText(TMP_Text newText)
    {
        coinText = newText;
        UpdateUI();
    }
}