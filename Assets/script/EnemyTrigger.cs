using UnityEngine;

public class EnemyTrigger : MonoBehaviour
{
    private EnemyWalker enemy;

    private void Awake()
    {
        // Otomatis mencari EnemyWalker di parent
        enemy = GetComponentInParent<EnemyWalker>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            enemy.StartMoving();
        }
    }
}