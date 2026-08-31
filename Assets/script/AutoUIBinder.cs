using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class AutoUIBinder : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text coinText;

    [Header("Inventory")]
    [SerializeField] private Image[] slotImages;
    [SerializeField] private TMP_Text[] slotAmounts;

    [Header("Inventory Highlight")]
    [SerializeField] private Image[] slotHighlights;

    [Header("Player")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerMovement playerMovement;

    private void Start()
    {
        StartCoroutine(BindEverything());
    }

    private IEnumerator BindEverything()
    {
        // Tunggu 1 frame supaya object persistent
        // dan UI scene baru sudah siap
        yield return null;

        // Cari Player kalau belum diisi
        FindPlayer();

        // Bind semua UI
        BindCoin();
        BindInventory();
        BindPlayer();
        BindBuff();
    }

    // =========================================
    // CARI PLAYER
    // =========================================

    private void FindPlayer()
    {
        if (playerHealth != null &&
            playerMovement != null)
        {
            return;
        }

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogWarning(
                "AutoUIBinder: Player tidak ditemukan!"
            );

            return;
        }

        playerHealth =
            player.GetComponent<PlayerHealth>();

        playerMovement =
            player.GetComponent<PlayerMovement>();

        Debug.Log(
            "AutoUIBinder: Player ditemukan - " +
            player.name
        );
    }

    // =========================================
    // COIN
    // =========================================

    private void BindCoin()
    {
        if (CoinManager.Instance == null)
        {
            Debug.LogWarning(
                "AutoUIBinder: CoinManager.Instance tidak ditemukan!"
            );

            return;
        }

        if (coinText == null)
        {
            Debug.LogWarning(
                "AutoUIBinder: Coin Text belum diisi!"
            );

            return;
        }

        CoinManager.Instance.SetCoinText(
            coinText
        );

        Debug.Log(
            "Coin UI Connected"
        );
    }

    // =========================================
    // INVENTORY
    // =========================================

    private void BindInventory()
    {
        if (InventoryManager.Instance == null)
        {
            Debug.LogWarning(
                "AutoUIBinder: InventoryManager.Instance tidak ditemukan!"
            );

            return;
        }

        if (slotImages == null ||
            slotImages.Length == 0)
        {
            Debug.LogWarning(
                "AutoUIBinder: Slot Images belum diisi!"
            );

            return;
        }

        if (slotAmounts == null ||
            slotAmounts.Length == 0)
        {
            Debug.LogWarning(
                "AutoUIBinder: Slot Amounts belum diisi!"
            );

            return;
        }

        InventoryManager.Instance.SetInventoryUI(
            slotImages,
            slotAmounts
        );

        Debug.Log(
            "Inventory UI Connected"
        );

        // =====================================
        // HIGHLIGHT
        // =====================================

        if (slotHighlights != null &&
            slotHighlights.Length > 0)
        {
            InventoryManager.Instance.SetHighlights(
                slotHighlights
            );

            Debug.Log(
                "Inventory Highlight Connected"
            );
        }
    }

    // =========================================
    // PLAYER
    // =========================================

    private void BindPlayer()
    {
        if (InventoryManager.Instance == null)
        {
            return;
        }

        FindPlayer();

        if (playerHealth == null ||
            playerMovement == null)
        {
            Debug.LogWarning(
                "AutoUIBinder: PlayerHealth / PlayerMovement belum ditemukan!"
            );

            return;
        }

        InventoryManager.Instance.SetPlayer(
            playerHealth,
            playerMovement
        );

        Debug.Log(
            "Player Connected"
        );
    }

    // =========================================
    // BUFF
    // =========================================

    private void BindBuff()
    {
        if (BuffUI.Instance != null)
        {
            Debug.Log(
                "Buff UI Connected"
            );
        }
        else
        {
            Debug.LogWarning(
                "BuffUI.Instance belum ditemukan!"
            );
        }
    }
}