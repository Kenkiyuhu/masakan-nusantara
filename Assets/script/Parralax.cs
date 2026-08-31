using UnityEngine;

public class Parallax : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;

    [Header("Parallax")]
    [SerializeField] private float parallaxEffect = 0.3f;

    private float startX;
    private float spriteWidth;

    private void Start()
    {
        startX = transform.position.x;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            spriteWidth = sr.bounds.size.x;
        }
    }

    private void LateUpdate()
    {
        if (cameraTransform == null)
            return;

        // Posisi kamera dari posisi awal
        float cameraOffset = cameraTransform.position.x;

        // Gerakkan layer berdasarkan kamera
        float newX = startX + cameraOffset * parallaxEffect;

        transform.position = new Vector3(
            newX,
            transform.position.y,
            transform.position.z
        );

        // Loop background
        if (spriteWidth > 0)
        {
            float distanceFromStart =
                cameraTransform.position.x * (1f - parallaxEffect);

            if (distanceFromStart > startX + spriteWidth)
            {
                startX += spriteWidth;
            }
            else if (distanceFromStart < startX - spriteWidth)
            {
                startX -= spriteWidth;
            }
        }
    }
}