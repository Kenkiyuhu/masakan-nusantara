using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EatUI : MonoBehaviour
{
    public static EatUI Instance;

    [Header("UI")]
    public GameObject panel;
    public Image foodImage;
    public TMP_Text foodText;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip eatSound;

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public IEnumerator Eat(Sprite[] sprites, string foodName)
    {
        panel.SetActive(true);

        foodText.text = "Memakan " + foodName;

        for (int i = 0; i < sprites.Length; i++)
        {
            foodImage.sprite = sprites[i];

            // Hentikan sound sebelumnya
            if (audioSource != null)
                audioSource.Stop();

            // Putar sound makan
            if (audioSource != null && eatSound != null)
                audioSource.PlayOneShot(eatSound);

            yield return new WaitForSeconds(0.3f);
        }

        // Hentikan sound ketika makan selesai
        if (audioSource != null)
            audioSource.Stop();

        panel.SetActive(false);
    }
}