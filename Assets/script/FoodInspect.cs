using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FoodInspect : MonoBehaviour
{
    [Header("Panel")]
    public GameObject inspectPanel;

    [Header("UI")]
    public Image foodImage;
    public TMP_Text foodName;
    public TMP_Text description;
    public TMP_Text priceText;

    [Header("Food")]
    public FoodData currentFood;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip buySound;

    [Header("Gamepad")]
    public Button buyButton;
    public Button lastSelectedButton;


    // =========================================
    // OPEN INSPECT
    // =========================================

    public void OpenInspect(FoodData food)
    {
        if (food == null)
        {
            Debug.LogWarning("FoodData kosong!");
            return;
        }

        currentFood = food;

        // =====================================
        // SIMPAN TOMBOL MAKANAN YANG DIPILIH
        // =====================================

        if (EventSystem.current != null)
        {
            GameObject selected =
                EventSystem.current.currentSelectedGameObject;

            if (selected != null)
            {
                Button button =
                    selected.GetComponent<Button>();

                if (button != null)
                {
                    lastSelectedButton = button;
                }
            }
        }

        // =====================================
        // BUKA INSPECT
        // =====================================

        inspectPanel.SetActive(true);

        // Isi UI
        foodImage.sprite = food.foodImage;
        foodName.text = food.foodName;
        description.text = food.description;
        priceText.text = food.price + " Coin";

        // =====================================
        // LANGSUNG SELECT BUY
        // =====================================

        StartCoroutine(SelectBuyButton());
    }


    // =========================================
    // SELECT BUY BUTTON
    // =========================================

    private IEnumerator SelectBuyButton()
    {
        // Tunggu sampai panel benar-benar aktif
        yield return null;

        if (EventSystem.current == null)
            yield break;

        if (buyButton == null)
        {
            Debug.LogWarning(
                "Buy Button belum diisi di Inspector!"
            );

            yield break;
        }

        // Hapus selection sebelumnya
        EventSystem.current.SetSelectedGameObject(null);

        // Pilih Buy
        EventSystem.current.SetSelectedGameObject(
            buyButton.gameObject
        );
    }


    // =========================================
    // CLOSE INSPECT
    // =========================================

    public void CloseInspect()
    {
        // Simpan dulu sebelum panel dimatikan
        StartCoroutine(CloseAndReselect());
    }


    private IEnumerator CloseAndReselect()
    {
        inspectPanel.SetActive(false);

        // Tunggu 1 frame
        yield return null;

        SelectLastFoodButton();
    }


    // =========================================
    // BUY
    // =========================================

    public void Buy()
    {
        if (currentFood == null)
        {
            Debug.LogWarning(
                "Belum ada makanan yang dipilih!"
            );

            return;
        }

        if (CoinManager.Instance == null)
        {
            Debug.LogWarning(
                "CoinManager belum ada!"
            );

            return;
        }

        // =====================================
        // CEK COIN
        // =====================================

        if (CoinManager.Instance.coins >= currentFood.price)
        {
            // Kurangi coin
            CoinManager.Instance.coins -=
                currentFood.price;

            CoinManager.Instance.UpdateUI();


            // =================================
            // MASUK INVENTORY
            // =================================

            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.AddItem(
                    currentFood.foodName
                );
            }
            else
            {
                Debug.LogWarning(
                    "InventoryManager belum ada!"
                );
            }


            // =================================
            // SOUND BELI
            // =================================

            if (audioSource != null &&
                buySound != null)
            {
                audioSource.PlayOneShot(buySound);
            }


            Debug.Log(
                "Beli " + currentFood.foodName
            );


            // =================================
            // TUTUP INSPECT
            // =================================

            StartCoroutine(
                CloseAfterBuy()
            );
        }
        else
        {
            Debug.Log("Coin kurang!");
        }
    }


    // =========================================
    // CLOSE SETELAH BELI
    // =========================================

    private IEnumerator CloseAfterBuy()
    {
        inspectPanel.SetActive(false);

        // Tunggu UI selesai berubah
        yield return null;

        // Kembali pilih tombol makanan sebelumnya
        SelectLastFoodButton();
    }


    // =========================================
    // SELECT TOMBOL MAKANAN TERAKHIR
    // =========================================

    private void SelectLastFoodButton()
    {
        if (EventSystem.current == null)
            return;

        if (lastSelectedButton == null)
        {
            Debug.LogWarning(
                "Last Selected Button tidak ditemukan!"
            );

            return;
        }

        // Pastikan tombol masih aktif
        if (!lastSelectedButton.gameObject.activeInHierarchy)
            return;

        if (!lastSelectedButton.interactable)
            return;

        EventSystem.current.SetSelectedGameObject(null);

        EventSystem.current.SetSelectedGameObject(
            lastSelectedButton.gameObject
        );
    }
}