using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 2f;
    [SerializeField] private Transform leftPoint;
    [SerializeField] private Transform rightPoint;

    [Header("Damage")]
    [SerializeField] private int damage = 1;

    private bool movingRight = false;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
{
    if (movingRight)
    {
        sr.flipX = true; // Sprite asli menghadap kiri

        transform.position += Vector3.right * speed * Time.deltaTime;

        if (transform.position.x >= rightPoint.position.x)
        {
            movingRight = false;
        }
    }
    else
    {
        sr.flipX = false; // Tetap menghadap kiri

        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x <= leftPoint.position.x)
        {
            movingRight = true;
        }
    }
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