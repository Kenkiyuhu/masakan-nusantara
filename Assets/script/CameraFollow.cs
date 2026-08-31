using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform player;

    [Header("Offset")]
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10);

    [Header("Smooth Camera")]
    [SerializeField] private float smoothTime = 0.02f;

    [Header("Camera Limit")]
    [SerializeField] private Transform leftLimit;
    [SerializeField] private Transform rightLimit;

    private Vector3 velocity;

    private void LateUpdate()
    {
        Vector3 targetPosition = new Vector3(
            player.position.x + offset.x,
            offset.y,
            offset.z
        );

        Vector3 smoothPos = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothTime
        );

        // Batasi kamera
        smoothPos.x = Mathf.Clamp(
            smoothPos.x,
            leftLimit.position.x,
            rightLimit.position.x
        );

        transform.position = smoothPos;
    }
}