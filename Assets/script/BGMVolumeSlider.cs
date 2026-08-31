using UnityEngine;
using UnityEngine.UI;

public class BGMVolumeSlider : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;

    private void Start()
    {
        if (volumeSlider == null)
            volumeSlider = GetComponent<Slider>();

        if (BGMManager.Instance == null)
            return;

        // Ambil volume yang tersimpan
        volumeSlider.value =
            BGMManager.Instance.GetVolume();

        // Hubungkan slider
        volumeSlider.onValueChanged.AddListener(
            OnVolumeChanged
        );
    }

    private void OnVolumeChanged(float value)
    {
        if (BGMManager.Instance != null)
        {
            BGMManager.Instance.SetVolume(value);
        }
    }

    private void OnDestroy()
    {
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(
                OnVolumeChanged
            );
        }
    }
}