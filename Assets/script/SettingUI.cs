using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SettingsUI : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject settingsPanel;

    [Header("Gamepad")]
    [SerializeField] private Selectable firstSelectable;

    [Header("Main Menu")]
    [SerializeField] private Button mainButton;

    [Header("Scene")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    private PlayerMovement playerMovement;


    // =========================================
    // START
    // =========================================

    private void Start()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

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
        // ==============================
        // ESC
        // ==============================

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ToggleSettings();
        }


        // ==============================
        // GAMEPAD START
        // ==============================

        if (Gamepad.current != null &&
            Gamepad.current.startButton.wasPressedThisFrame)
        {
            ToggleSettings();
        }
    }


    // =========================================
    // TOGGLE
    // =========================================

    private void ToggleSettings()
    {
        if (settingsPanel == null)
            return;

        if (settingsPanel.activeSelf)
        {
            CloseSettings();
        }
        else
        {
            OpenSettings();
        }
    }


    // =========================================
    // OPEN SETTINGS
    // =========================================

    public void OpenSettings()
    {
        if (settingsPanel == null)
            return;

        settingsPanel.SetActive(true);


        // =====================================
        // MATIKAN INPUT PLAYER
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
        // SELECT VOLUME
        // =====================================

        StartCoroutine(SelectSettings());
    }


    // =========================================
    // CLOSE SETTINGS
    // =========================================

    public void CloseSettings()
    {
        if (settingsPanel == null)
            return;

        settingsPanel.SetActive(false);


        // =====================================
        // RESUME GAME
        // =====================================

        Time.timeScale = 1f;

        if (playerMovement == null)
            FindPlayer();

        if (playerMovement != null)
            playerMovement.ResumePlayerInput();


        // =====================================
        // CLEAR SELECTION
        // =====================================

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }


        // =====================================
        // SELECT MAIN BUTTON
        // =====================================

        StartCoroutine(SelectMainButton());
    }


    // =========================================
    // SELECT VOLUME
    // =========================================

    private IEnumerator SelectSettings()
    {
        yield return null;
        yield return null;

        if (EventSystem.current == null)
            yield break;

        if (firstSelectable == null)
        {
            Debug.LogWarning(
                "First Selectable belum diisi!"
            );

            yield break;
        }

        if (!firstSelectable.gameObject.activeInHierarchy)
            yield break;

        if (!firstSelectable.interactable)
            yield break;


        EventSystem.current.SetSelectedGameObject(null);

        EventSystem.current.SetSelectedGameObject(
            firstSelectable.gameObject
        );


        Debug.Log(
            "Settings selected: " +
            firstSelectable.name
        );
    }


    // =========================================
    // SELECT MAIN BUTTON
    // =========================================

    private IEnumerator SelectMainButton()
    {
        yield return null;
        yield return null;

        if (EventSystem.current == null)
            yield break;

        if (mainButton == null)
        {
            Debug.LogWarning(
                "Main Button belum diisi!"
            );

            yield break;
        }

        if (!mainButton.gameObject.activeInHierarchy)
            yield break;

        if (!mainButton.interactable)
            yield break;


        EventSystem.current.SetSelectedGameObject(null);

        EventSystem.current.SetSelectedGameObject(
            mainButton.gameObject
        );


        Debug.Log(
            "Main Button selected: " +
            mainButton.name
        );
    }


    // =========================================
    // KEMBALI KE MAIN MENU
    // =========================================

    public void BackToMainMenu()
    {
        // Jangan biarkan game tetap pause
        Time.timeScale = 1f;


        // Matikan input player
        if (playerMovement == null)
            FindPlayer();

        if (playerMovement != null)
            playerMovement.PausePlayerInput();


        // Hilangkan selection
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }


        Debug.Log("Kembali ke Main Menu");


        // Load scene Main Menu
        SceneManager.LoadScene(mainMenuScene);
    }


    // =========================================
    // KELUAR GAME
    // =========================================

    public void QuitGame()
    {
        Time.timeScale = 1f;

        Debug.Log("Keluar dari Game");


        // Untuk build PC
        Application.Quit();
    }
}