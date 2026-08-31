using UnityEngine;
using UnityEngine.InputSystem;

public class NPCShop : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject interactText;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private ShopUIController shopUI;

    [Header("Input")]
    [SerializeField] private InputActionAsset inputActions;

    private InputAction interactAction;

    private bool playerNear;

    private PlayerMovement playerMovement;


    // =========================================
    // AWAKE
    // =========================================

    private void Awake()
    {
        if (inputActions != null)
        {
            interactAction =
                inputActions.FindAction("Player/Interact");
        }
    }


    // =========================================
    // START
    // =========================================

    private void Start()
    {
        if (interactText != null)
            interactText.SetActive(false);

        if (shopPanel != null)
            shopPanel.SetActive(false);

        FindPlayer();
    }


    // =========================================
    // CARI PLAYER
    // =========================================

    private void FindPlayer()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            playerMovement =
                player.GetComponent<PlayerMovement>();
        }
    }


    // =========================================
    // UPDATE
    // =========================================

    private void Update()
    {
        if (!playerNear)
            return;

        if (interactAction != null &&
            interactAction.WasPressedThisFrame())
        {
            OpenShop();
        }
    }


    // =========================================
    // OPEN SHOP
    // =========================================

    private void OpenShop()
    {
        if (shopPanel != null)
            shopPanel.SetActive(true);

        if (interactText != null)
            interactText.SetActive(false);

        // =====================================
        // MATIKAN KONTROL PLAYER
        // =====================================

        if (playerMovement == null)
            FindPlayer();

        if (playerMovement != null)
            playerMovement.PausePlayerInput();


        // =====================================
        // PAUSE GAME
        // =====================================

        Time.timeScale = 0f;


        // =====================================
        // SELECT TOMBOL PERTAMA
        // =====================================

        if (shopUI != null)
        {
            shopUI.SelectFirstButton();
        }
    }


    // =========================================
    // CLOSE SHOP
    // =========================================

    public void CloseShop()
    {
        if (shopPanel != null)
            shopPanel.SetActive(false);


        // =====================================
        // RESUME GAME
        // =====================================

        Time.timeScale = 1f;


        // =====================================
        // NYALAKAN KONTROL PLAYER
        // =====================================

        if (playerMovement == null)
            FindPlayer();

        if (playerMovement != null)
            playerMovement.ResumePlayerInput();


        // =====================================
        // TAMPILKAN INTERACT TEXT
        // =====================================

        if (playerNear &&
            interactText != null)
        {
            interactText.SetActive(true);
        }
    }


    // =========================================
    // PLAYER MASUK
    // =========================================

    private void OnTriggerEnter2D(
        Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;

            // Simpan PlayerMovement
            playerMovement =
                other.GetComponent<PlayerMovement>();

            if (interactText != null)
                interactText.SetActive(true);
        }
    }


    // =========================================
    // PLAYER KELUAR
    // =========================================

    private void OnTriggerExit2D(
        Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;

            if (interactText != null)
                interactText.SetActive(false);
        }
    }
}