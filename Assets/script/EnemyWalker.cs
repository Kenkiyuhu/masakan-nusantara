using UnityEngine;

public class EnemyWalker : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 2f;

    [Header("Damage")]
    [SerializeField] private int damage = 1;

    private bool playerDetected = false;

    private void Update()
    {
        if (playerDetected)
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime);
        }
    }

    public void StartMoving()
    {
        playerDetected = true;
    }

  private void OnCollisionEnter2D(Collision2D collision)
{
    if (collision.gameObject.CompareTag("Player"))
    {
        PlayerHealth health =
            collision.gameObject.GetComponent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(
                damage,
                transform.position
            );
        }
    }
}
}