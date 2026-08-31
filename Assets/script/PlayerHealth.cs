using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private Image[] hearts;
    [SerializeField] private int maxHealth = 3;

    [Header("Invincible")]
    [SerializeField] private float invincibleTime = 2f;
    [SerializeField] private float blinkInterval = 0.12f;

    [Header("Knockback")]
    [SerializeField] private float knockbackForce = 6f;

    [Header("Damage Sound")]
    [SerializeField] private AudioSource damageSource;
    [SerializeField] private AudioClip damageSound;

    [Header("Death")]
    [SerializeField] private Animator anim;
    [SerializeField] private float deathDelay = 1f;

    private int currentHealth;
    private bool isInvincible;
    private bool isDead;

    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private PlayerMovement movement;

    private Coroutine invincibleCoroutine;

    public bool IsInvincible => isInvincible;
    public bool IsDead => isDead;

    // =========================================
    // AWAKE
    // =========================================

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();

        if (anim == null)
        {
            anim = GetComponent<Animator>();
        }
    }

    // =========================================
    // START
    // =========================================

    private void Start()
    {
        currentHealth = maxHealth;

        UpdateHearts();
    }

    // =========================================
    // DAMAGE
    // =========================================

    public void TakeDamage(int damage, Vector2 enemyPosition)
    {
        // Kalau sudah mati, jangan bisa kena damage lagi
        if (isDead)
            return;

        // Kalau masih kebal, jangan kena damage
        if (isInvincible)
            return;

        // Kurangi HP
        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        // Update hati
        UpdateHearts();

        // =====================================
        // DAMAGE SOUND
        // =====================================

        if (damageSource != null && damageSound != null)
        {
            damageSource.PlayOneShot(damageSound);
        }

        // =====================================
        // KNOCKBACK
        // =====================================

        if (rb != null)
        {
            Vector2 dir =
                ((Vector2)transform.position - enemyPosition).normalized;

            rb.velocity = Vector2.zero;

            rb.AddForce(
                new Vector2(
                    dir.x * knockbackForce,
                    knockbackForce
                ),
                ForceMode2D.Impulse
            );
        }

        // =====================================
        // MATI
        // =====================================

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        // =====================================
        // INVINCIBLE
        // =====================================

        invincibleCoroutine = StartCoroutine(
            Invincible()
        );
    }

    // =========================================
    // DEATH
    // =========================================

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("PLAYER MATI");

        // Hentikan kebal/blinking kalau sedang berjalan
        if (invincibleCoroutine != null)
        {
            StopCoroutine(invincibleCoroutine);
            invincibleCoroutine = null;
        }

        isInvincible = false;

        // Pastikan sprite terlihat
        if (sr != null)
        {
            sr.enabled = true;
        }

        // Matikan movement
        if (movement != null)
        {
            movement.enabled = false;
        }

        // Hentikan gerakan
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }

        // Mainkan animasi Death
        if (anim != null)
        {
            anim.SetTrigger("Death");
        }
        else
        {
            Debug.LogWarning(
                "PlayerHealth: Animator belum diisi!"
            );
        }

        // Tunggu animasi Death
        StartCoroutine(DeathSequence());
    }

    // =========================================
    // DEATH SEQUENCE
    // =========================================

    private IEnumerator DeathSequence()
    {
        yield return new WaitForSeconds(deathDelay);

        // Tampilkan Game Over
        if (GameOverManager.Instance != null)
        {
            GameOverManager.Instance.ShowGameOver();
        }
        else
        {
            Debug.LogWarning(
                "GameOverManager.Instance tidak ditemukan!"
            );
        }
    }

    // =========================================
    // HEAL
    // =========================================

    public void Heal(int amount)
    {
        // Tidak bisa heal kalau sudah mati
        if (isDead)
            return;

        currentHealth += amount;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        UpdateHearts();
    }

    // =========================================
    // INVINCIBLE
    // =========================================

    private IEnumerator Invincible()
    {
        isInvincible = true;

        float timer = 0f;

        while (timer < invincibleTime)
        {
            // Hilang
            if (sr != null)
            {
                sr.enabled = false;
            }

            yield return new WaitForSeconds(
                blinkInterval
            );

            // Muncul
            if (sr != null)
            {
                sr.enabled = true;
            }

            yield return new WaitForSeconds(
                blinkInterval
            );

            timer += blinkInterval * 2f;
        }

        if (sr != null)
        {
            sr.enabled = true;
        }

        isInvincible = false;
        invincibleCoroutine = null;
    }

    // =========================================
    // UPDATE HEART
    // =========================================

    private void UpdateHearts()
    {
        if (hearts == null)
            return;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] != null)
            {
                hearts[i].enabled =
                    i < currentHealth;
            }
        }
    }
}