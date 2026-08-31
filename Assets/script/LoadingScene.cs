using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LoadingScene : MonoBehaviour
{
    [Header("Loading UI")]
    [SerializeField] private Slider loadingSlider;
    [SerializeField] private TMP_Text loadingText;

    [Header("Character")]
    [SerializeField] private RectTransform characterHead;

    [Header("Scene")]
    [SerializeField] private string sceneToLoad = "Level1";

    private RectTransform sliderHandleArea;

    private void Start()
    {
        loadingSlider.value = 0f;

        sliderHandleArea =
            loadingSlider.transform.Find("Handle Slide Area")
            as RectTransform;

        StartCoroutine(LoadLevel());
    }

    private IEnumerator LoadLevel()
    {
        AsyncOperation operation =
            SceneManager.LoadSceneAsync(sceneToLoad);

        operation.allowSceneActivation = false;

        float progress = 0f;

        while (!operation.isDone)
        {
            float targetProgress =
                Mathf.Clamp01(operation.progress / 0.9f);

            progress = Mathf.MoveTowards(
                progress,
                targetProgress,
                Time.deltaTime * 1.5f
            );

            loadingSlider.value = progress;

            UpdateCharacter(progress);
            UpdateText(progress);

            if (progress >= 1f && operation.progress >= 0.9f)
            {
                yield return new WaitForSeconds(0.2f);

                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    private void UpdateCharacter(float progress)
    {
        if (characterHead == null)
            return;

        if (sliderHandleArea == null)
            return;

        // Posisi kiri dan kanan area slider
        Vector3[] corners = new Vector3[4];

        sliderHandleArea.GetWorldCorners(corners);

        Vector3 left = corners[0];
        Vector3 right = corners[3];

        // Kepala mengikuti progress
        characterHead.position =
            Vector3.Lerp(left, right, progress);
    }

    private void UpdateText(float progress)
    {
        if (loadingText == null)
            return;

        int percentage =
            Mathf.RoundToInt(progress * 100f);

        loadingText.text =
            "Loading... " + percentage + "%";
    }
}