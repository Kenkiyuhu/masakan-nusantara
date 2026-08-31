using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class NextLevel : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject nextLevelText;

    [Header("Scene")]
    [SerializeField] private string sceneName = "Level2";

    private bool playerInside = false;

    private void Start()
    {
        if (nextLevelText != null)
            nextLevelText.SetActive(false);
    }

    private void Update()
    {
        if (!playerInside)
            return;

        // Keyboard E
        bool keyboardPressed =
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame;

        // Gamepad Y / Triangle
        bool gamepadPressed =
            Gamepad.current != null &&
            Gamepad.current.buttonNorth.wasPressedThisFrame;

        if (keyboardPressed || gamepadPressed)
        {
            LoadNextLevel();
        }
    }

    private void LoadNextLevel()
    {
        Debug.Log("Pindah ke " + sceneName);

        Time.timeScale = 1f;

        SceneManager.LoadScene(sceneName);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;

            if (nextLevelText != null)
                nextLevelText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;

            if (nextLevelText != null)
                nextLevelText.SetActive(false);
        }
    }
}