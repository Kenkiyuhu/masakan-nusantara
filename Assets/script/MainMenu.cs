using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Main Menu")]
    [SerializeField] private Button firstButton;

    private void Start()
    {
        StartCoroutine(SelectFirstButton());
    }

    // =========================================
    // SELECT PLAY BUTTON
    // =========================================

    private IEnumerator SelectFirstButton()
    {
        yield return null;

        if (EventSystem.current == null)
        {
            Debug.LogWarning("EventSystem tidak ditemukan!");
            yield break;
        }

        if (firstButton == null)
        {
            Debug.LogWarning("First Button belum diisi!");
            yield break;
        }

        EventSystem.current.SetSelectedGameObject(null);

        EventSystem.current.SetSelectedGameObject(
            firstButton.gameObject
        );
    }

    // =========================================
    // PLAY
    // =========================================

    public void PlayGame()
    {
        // Simpan scene tujuan
        PlayerPrefs.SetString(
            "NextScene",
            "Level1"
        );

        PlayerPrefs.Save();

        // Masuk ke Loading Scene
        SceneManager.LoadScene("Loading Scene");
    }
}