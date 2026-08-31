using TMPro;
using UnityEngine;

public class BuffUI : MonoBehaviour
{
    public static BuffUI Instance;

    [Header("Speed Buff")]
    [SerializeField] private GameObject speedUI;
    [SerializeField] private TMP_Text speedText;

    [Header("Jump Buff")]
    [SerializeField] private GameObject jumpUI;
    [SerializeField] private TMP_Text jumpText;

    private float speedTime;
    private float jumpTime;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        if (speedUI != null)
            speedUI.SetActive(false);

        if (jumpUI != null)
            jumpUI.SetActive(false);
    }

    private void Update()
    {
        // SPEED
       if (speedTime > 0)
{
    speedTime -= Time.deltaTime;

    speedText.text = Mathf.CeilToInt(speedTime) + "s";

    if (speedTime <= 0)
    {
        speedTime = 0;

        speedUI.SetActive(false);
        speedText.gameObject.SetActive(false);
    }
}
        // JUMP
        if (jumpTime > 0)
{
    jumpTime -= Time.deltaTime;

    jumpText.text = Mathf.CeilToInt(jumpTime) + "s";

    if (jumpTime <= 0)
    {
        jumpTime = 0;

        jumpUI.SetActive(false);
        jumpText.gameObject.SetActive(false);
    }
}
    }

    public void ShowSpeed(float duration)
{
    speedTime = duration;

    speedUI.SetActive(true);
    speedText.gameObject.SetActive(true);

    speedText.text = Mathf.CeilToInt(duration) + "s";
}

    public void ShowJump(float duration)
{
    jumpTime = duration;

    jumpUI.SetActive(true);
    jumpText.gameObject.SetActive(true);

    jumpText.text = Mathf.CeilToInt(duration) + "s";
}
}