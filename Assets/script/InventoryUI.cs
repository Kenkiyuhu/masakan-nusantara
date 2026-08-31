using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public Image[] slotImages;
    public TMP_Text[] slotAmount;

    void Start()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.SetInventoryUI(slotImages, slotAmount);
        }
    }
}