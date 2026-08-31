using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Coin Settings")]
    [SerializeField] private int value = 1;

    [Header("Visual Effects")]
    [SerializeField] private GameObject pickupEffect;

    [Header("Sound")]
    [SerializeField] private AudioClip coinSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Tambah coin
            if (CoinManager.Instance != null)
            {
                CoinManager.Instance.AddCoin(value);
            }

            // Sound coin
            if (coinSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    coinSound,
                    Camera.main.transform.position
                );
            }

            // Efek particle
            if (pickupEffect != null)
            {
                Instantiate(
                    pickupEffect,
                    transform.position,
                    Quaternion.identity
                );
            }

            // Hapus coin
            Destroy(gameObject);
        }
    }
}