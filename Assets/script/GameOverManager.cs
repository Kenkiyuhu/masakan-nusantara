using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;

    [Header("UI")]
    [SerializeField] private GameObject gameOverPanel;

    [Header("Gamepad")]
    [SerializeField] private Button restartButton;

    [Header("Scene")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        Time.timeScale = 1f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    // =========================================
    // SHOW GAME OVER
    // =========================================

    public void ShowGameOver()
    {
        if (gameOverPanel == null)
        {
            Debug.LogWarning("GameOverPanel belum diisi!");
            return;
        }

        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;

        StartCoroutine(SelectRestartButton());
    }

    // =========================================
    // SELECT RESTART
    // =========================================

    private IEnumerator SelectRestartButton()
    {
        yield return null;
        yield return null;

        if (EventSystem.current == null)
            yield break;

        if (restartButton == null)
            yield break;

        if (!restartButton.gameObject.activeInHierarchy)
            yield break;

        if (!restartButton.interactable)
            yield break;

        EventSystem.current.SetSelectedGameObject(null);

        EventSystem.current.SetSelectedGameObject(
            restartButton.gameObject
        );

        Debug.Log("Restart Button selected");
    }

    // =========================================
    // RESTART
    // =========================================

    public void Restart()
    {
        Debug.Log("Restart game...");

        // Balikin waktu normal
        Time.timeScale = 1f;

        // RESET COIN
        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.ResetCoins();
        }

        // Load ulang scene sekarang
        Scene currentScene = SceneManager.GetActiveScene();

        SceneManager.LoadScene(currentScene.name);
    }

    // =========================================
    // MAIN MENU
    // =========================================

    public void MainMenu()
    {
        Debug.Log("Kembali ke Main Menu...");

        Time.timeScale = 1f;

        // Reset coin juga ketika kembali ke menu
        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.ResetCoins();
        }

        SceneManager.LoadScene(mainMenuScene);
    }
}