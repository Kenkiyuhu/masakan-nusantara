using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerHealth playerHealth;

    // Rendang = Tambah HP
    public void BuyRendang()
{
    if(CoinManager.Instance.SpendCoin(20))
    {
        InventoryManager.Instance.AddItem("Rendang");
    }
}

    // Pempek = Speed Buff
   public void BuyPempek()
{
    if(CoinManager.Instance.SpendCoin(10))
    {
        InventoryManager.Instance.AddItem("Pempek");
    }
}

    // Soto Banjar = Jump Buff
public void BuySotoBanjar()
{
    if(CoinManager.Instance.SpendCoin(15))
    {
        InventoryManager.Instance.AddItem("Soto");
    }
}
}