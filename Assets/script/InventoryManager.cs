using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("Icon")]
    [SerializeField] private Sprite[] emptySlotSprites;
    [SerializeField] private Image[] slotImages;

    [Header("Jumlah Item")]
    [SerializeField] private TMP_Text[] slotAmount;

    [Header("Gamepad Selection")]
    [SerializeField] private Image[] slotHighlights;

    [Header("Input System")]
    [SerializeField] private InputActionAsset inputActions;

    [Header("Sprite")]
    [SerializeField] private Sprite rendangSprite;
    [SerializeField] private Sprite pempekSprite;
    [SerializeField] private Sprite sotoSprite;

    [Header("Animasi Makan")]
    [SerializeField] private Sprite[] rendangEat;
    [SerializeField] private Sprite[] pempekEat;
    [SerializeField] private Sprite[] sotoEat;

    // =========================================
    // INVENTORY DATA
    // =========================================

    private string[] itemName = new string[3];
    private int[] itemCount = new int[3];

    // =========================================
    // PLAYER
    // =========================================

    private PlayerHealth playerHealth;
    private PlayerMovement playerMovement;

    // =========================================
    // INPUT
    // =========================================

    private InputAction previousSlotAction;
    private InputAction nextSlotAction;
    private InputAction inventoryUseAction;

    private int selectedSlot = 0;

    private bool isEating = false;

    // =========================================
    // AWAKE
    // =========================================

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        SetupInput();
    }

    // =========================================
    // SETUP INPUT
    // =========================================

    private void SetupInput()
    {
        if (inputActions == null)
        {
            Debug.LogError(
                "InventoryManager: InputActions belum diisi!"
            );

            return;
        }

        previousSlotAction =
            inputActions.FindAction(
                "Player/InventoryPrevious"
            );

        nextSlotAction =
            inputActions.FindAction(
                "Player/InventoryNext"
            );

        inventoryUseAction =
            inputActions.FindAction(
                "Player/InventoryUse"
            );

        if (previousSlotAction == null)
        {
            Debug.LogWarning(
                "InventoryPrevious tidak ditemukan!"
            );
        }

        if (nextSlotAction == null)
        {
            Debug.LogWarning(
                "InventoryNext tidak ditemukan!"
            );
        }

        if (inventoryUseAction == null)
        {
            Debug.LogWarning(
                "InventoryUse tidak ditemukan!"
            );
        }

        Debug.Log(
            "Inventory Input berhasil diambil."
        );
    }

    // =========================================
    // ENABLE
    // =========================================

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;

        EnableInventoryInput();
    }

    // =========================================
    // DISABLE
    // =========================================

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        DisableInventoryInput();
    }

    // =========================================
    // ENABLE INPUT
    // =========================================

    private void EnableInventoryInput()
    {
        if (inputActions == null)
            return;

        InputActionMap playerMap =
            inputActions.FindActionMap("Player");

        if (playerMap != null)
        {
            playerMap.Enable();
        }
    }

    // =========================================
    // DISABLE INPUT
    // =========================================

    private void DisableInventoryInput()
    {
        if (inputActions == null)
            return;

        InputActionMap playerMap =
            inputActions.FindActionMap("Player");

        if (playerMap != null)
        {
            playerMap.Disable();
        }
    }

    // =========================================
    // START
    // =========================================

    private void Start()
    {
        FindPlayer();

        selectedSlot = 0;

        UpdateUI();
        UpdateSelection();
    }

    // =========================================
    // SCENE LOADED
    // =========================================

    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode)
    {
        Debug.Log(
            "InventoryManager: Scene berubah ke " +
            scene.name
        );

        FindPlayer();

        selectedSlot = 0;
        isEating = false;

        StartCoroutine(
            RebindAfterSceneLoad()
        );
    }

    // =========================================
    // REBIND SETELAH SCENE
    // =========================================

    private IEnumerator RebindAfterSceneLoad()
    {
        // Tunggu UI scene baru selesai dibuat
        yield return null;
        yield return null;

        FindPlayer();

        UpdateUI();
        UpdateSelection();

        Debug.Log(
            "Inventory UI dan Player berhasil di-bind ulang."
        );
    }

    // =========================================
    // CARI PLAYER
    // =========================================

    private void FindPlayer()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            playerHealth = null;
            playerMovement = null;

            Debug.LogWarning(
                "Player tidak ditemukan."
            );

            return;
        }

        playerHealth =
            player.GetComponent<PlayerHealth>();

        playerMovement =
            player.GetComponent<PlayerMovement>();

        if (playerHealth == null)
        {
            Debug.LogWarning(
                "Player tidak memiliki PlayerHealth!"
            );
        }

        if (playerMovement == null)
        {
            Debug.LogWarning(
                "Player tidak memiliki PlayerMovement!"
            );
        }
    }

    // =========================================
    // SET PLAYER
    // =========================================

    public void SetPlayer(
        PlayerHealth health,
        PlayerMovement movement)
    {
        playerHealth = health;
        playerMovement = movement;

        Debug.Log(
            "Inventory Player berhasil dihubungkan."
        );
    }

    // =========================================
    // SET UI
    // =========================================

    public void SetInventoryUI(
        Image[] newSlots,
        TMP_Text[] newAmounts)
    {
        if (newSlots != null)
            slotImages = newSlots;

        if (newAmounts != null)
            slotAmount = newAmounts;

        UpdateUI();
        UpdateSelection();

        Debug.Log(
            "Inventory UI berhasil dihubungkan."
        );
    }

    // =========================================
    // SET HIGHLIGHT
    // =========================================

    public void SetHighlights(
        Image[] newHighlights)
    {
        if (newHighlights != null)
        {
            slotHighlights = newHighlights;
        }

        UpdateSelection();
    }

    // =========================================
    // UPDATE
    // =========================================

    private void Update()
    {
        // =====================================
        // KEYBOARD 1
        // =====================================

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SelectSlot(0);
        }

        // =====================================
        // KEYBOARD 2
        // =====================================

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SelectSlot(1);
        }

        // =====================================
        // KEYBOARD 3
        // =====================================

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SelectSlot(2);
        }

        // =====================================
        // KEYBOARD F = MAKAN
        // =====================================

        if (Input.GetKeyDown(KeyCode.E))
        {
            UseItem(selectedSlot);
        }

        // =====================================
        // L1 = SLOT SEBELUMNYA
        // =====================================

        if (previousSlotAction != null &&
            previousSlotAction.WasPressedThisFrame())
        {
            SelectSlot(selectedSlot - 1);
        }

        // =====================================
        // R1 = SLOT BERIKUTNYA
        // =====================================

        if (nextSlotAction != null &&
            nextSlotAction.WasPressedThisFrame())
        {
            SelectSlot(selectedSlot + 1);
        }

        // =====================================
        // GAMEPAD = MAKAN
        // =====================================

        if (inventoryUseAction != null &&
            inventoryUseAction.WasPressedThisFrame())
        {
            UseItem(selectedSlot);
        }
    }

    // =========================================
    // SELECT SLOT
    // =========================================

    private void SelectSlot(int index)
    {
        if (slotImages == null ||
            slotImages.Length == 0)
        {
            return;
        }

        if (index >= slotImages.Length)
        {
            index = 0;
        }

        if (index < 0)
        {
            index = slotImages.Length - 1;
        }

        selectedSlot = index;

        UpdateSelection();

        Debug.Log(
            "Selected Slot: " +
            (selectedSlot + 1)
        );
    }

    // =========================================
    // HIGHLIGHT
    // =========================================

    private void UpdateSelection()
    {
        if (slotHighlights == null)
            return;

        for (int i = 0;
            i < slotHighlights.Length;
            i++)
        {
            if (slotHighlights[i] == null)
                continue;

            slotHighlights[i]
                .gameObject
                .SetActive(i == selectedSlot);
        }
    }

    // =========================================
    // TAMBAH ITEM
    // =========================================

    public void AddItem(string item)
    {
        if (string.IsNullOrEmpty(item))
            return;

        // =====================================
        // ITEM SUDAH ADA
        // =====================================

        for (int i = 0;
            i < itemName.Length;
            i++)
        {
            if (itemName[i] == item)
            {
                itemCount[i]++;

                UpdateUI();

                Debug.Log(
                    "Jumlah " +
                    item +
                    " sekarang: " +
                    itemCount[i]
                );

                return;
            }
        }

        // =====================================
        // CARI SLOT KOSONG
        // =====================================

        for (int i = 0;
            i < itemName.Length;
            i++)
        {
            if (string.IsNullOrEmpty(itemName[i]))
            {
                itemName[i] = item;
                itemCount[i] = 1;

                UpdateUI();

                Debug.Log(
                    "Item masuk slot " +
                    (i + 1) +
                    ": " +
                    item
                );

                return;
            }
        }

        Debug.Log(
            "Inventory penuh!"
        );
    }

    // =========================================
    // PAKAI ITEM
    // =========================================

    private void UseItem(int index)
    {
        if (isEating)
            return;

        if (index < 0 ||
            index >= itemCount.Length)
        {
            return;
        }

        // =====================================
        // SLOT KOSONG
        // =====================================

        if (itemCount[index] <= 0)
        {
            Debug.Log(
                "Slot kosong!"
            );

            return;
        }

        // =====================================
        // CARI PLAYER ULANG
        // =====================================

        if (playerHealth == null ||
            playerMovement == null)
        {
            FindPlayer();
        }

        if (playerHealth == null ||
            playerMovement == null)
        {
            Debug.LogWarning(
                "Player belum ditemukan!"
            );

            return;
        }

        // =====================================
        // CEK EAT UI
        // =====================================

        if (EatUI.Instance == null)
        {
            Debug.LogWarning(
                "EatUI.Instance tidak ditemukan!"
            );

            return;
        }

        Debug.Log(
            "Mencoba makan: " +
            itemName[index]
        );

        StartCoroutine(
            UseFood(index)
        );
    }

    // =========================================
    // PROSES MAKAN
    // =========================================

    private IEnumerator UseFood(int index)
    {
        isEating = true;

        string food =
            itemName[index];

        // =====================================
        // RENDANG
        // =====================================

        if (food == "Rendang")
        {
            yield return StartCoroutine(
                EatUI.Instance.Eat(
                    rendangEat,
                    "Rendang"
                )
            );

            playerHealth.Heal(1);

            Debug.Log(
                "Makan Rendang"
            );
        }

        // =====================================
        // PEMPEK
        // =====================================

        else if (food == "Pempek")
        {
            yield return StartCoroutine(
                EatUI.Instance.Eat(
                    pempekEat,
                    "Pempek"
                )
            );

            StartCoroutine(
                playerMovement.SpeedBuff(
                    10f,
                    2f
                )
            );

            if (BuffUI.Instance != null)
            {
                BuffUI.Instance.ShowSpeed(10f);
            }

            Debug.Log(
                "Makan Pempek - Speed Buff"
            );
        }

        // =====================================
        // SOTO BANJAR
        // =====================================

        else if (food == "Soto Banjar")
        {
            yield return StartCoroutine(
                EatUI.Instance.Eat(
                    sotoEat,
                    "Soto Banjar"
                )
            );

            StartCoroutine(
                playerMovement.JumpBuff(
                    15f,
                    3f
                )
            );

            if (BuffUI.Instance != null)
            {
                BuffUI.Instance.ShowJump(15f);
            }

            Debug.Log(
                "Makan Soto Banjar - Jump Buff"
            );
        }

        // =====================================
        // ITEM TIDAK DIKENALI
        // =====================================

        else
        {
            Debug.LogWarning(
                "Item tidak dikenali: " +
                food
            );

            isEating = false;

            yield break;
        }

        // =====================================
        // KURANGI ITEM
        // =====================================

        itemCount[index]--;

        // =====================================
        // ITEM HABIS
        // =====================================

        if (itemCount[index] <= 0)
        {
            itemCount[index] = 0;
            itemName[index] = "";
        }

        UpdateUI();

        isEating = false;
    }

    // =========================================
    // UPDATE UI
    // =========================================

    private void UpdateUI()
    {
        if (slotImages == null ||
            slotAmount == null)
        {
            return;
        }

        for (int i = 0;
            i < slotImages.Length;
            i++)
        {
            if (i >= itemCount.Length)
                break;

            if (slotImages[i] == null)
                continue;

            // =================================
            // SLOT KOSONG
            // =================================

            if (itemCount[i] <= 0)
            {
                if (emptySlotSprites != null &&
                    i < emptySlotSprites.Length)
                {
                    slotImages[i].sprite =
                        emptySlotSprites[i];
                }

                if (i < slotAmount.Length &&
                    slotAmount[i] != null)
                {
                    slotAmount[i].text = "";
                }

                continue;
            }

            // =================================
            // JUMLAH
            // =================================

            if (i < slotAmount.Length &&
                slotAmount[i] != null)
            {
                slotAmount[i].text =
                    itemCount[i].ToString();
            }

            // =================================
            // SPRITE
            // =================================

            switch (itemName[i])
            {
                case "Rendang":

                    slotImages[i].sprite =
                        rendangSprite;

                    break;

                case "Pempek":

                    slotImages[i].sprite =
                        pempekSprite;

                    break;

                case "Soto Banjar":

                    slotImages[i].sprite =
                        sotoSprite;

                    break;

                default:

                    if (emptySlotSprites != null &&
                        i < emptySlotSprites.Length)
                    {
                        slotImages[i].sprite =
                            emptySlotSprites[i];
                    }

                    break;
            }
        }

        UpdateSelection();
    }
}