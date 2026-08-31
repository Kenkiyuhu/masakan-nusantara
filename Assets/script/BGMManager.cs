using UnityEngine;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance;

    [Header("BGM")]
    [SerializeField] private AudioSource bgmSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);

            // Pastikan BGM langsung jalan
            if (bgmSource != null && !bgmSource.isPlaying)
            {
                bgmSource.Play();
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // =========================================
    // SET VOLUME
    // =========================================

    public void SetVolume(float volume)
    {
        if (bgmSource != null)
        {
            bgmSource.volume = volume;
        }
    }

    // =========================================
    // GET VOLUME
    // =========================================

    public float GetVolume()
    {
        if (bgmSource != null)
        {
            return bgmSource.volume;
        }

        return 1f;
    }
}