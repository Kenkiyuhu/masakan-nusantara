using TMPro;
using UnityEngine;

public class CoinUI : MonoBehaviour
{
    public TMP_Text coinText;

    void Start()
    {
        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.SetCoinText(coinText);
        }
    }
}