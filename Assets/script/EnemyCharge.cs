using System.Collections;
using UnityEngine;

public class EnemyCharge : MonoBehaviour
{
    [Header("Radar")]
    [SerializeField] private float detectionRange = 4f;

    [Header("Charge")]
    [SerializeField] private float chargeSpeed = 7f;
    [SerializeField] private float chargeDuration = 0.8f;
    [SerializeField] private float prepareTime = 0.3f;
    [SerializeField] private float chargeCooldown = 2f;

    [Header("Damage")]
    [SerializeField] private int damage = 1;

    [Header("Animation")]
    [SerializeField] private Animator anim;

    private SpriteRenderer sr;
    private Transform player;

    private bool isCharging;
    private bool canCharge = true;

    private float chargeDirection;


    // =========================================
    // AWAKE
    // =========================================

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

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
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogWarning(
                "EnemyCharge: Player dengan Tag 'Player' tidak ditemukan!"
            );
        }

        // Mulai dalam keadaan IDLE
        SetWalk(false);
    }


    // =========================================
    // UPDATE
    // =========================================

    private void Update()
    {
        if (player == null)
            return;

        if (isCharging)
            return;

        if (!canCharge)
            return;

        // Jarak horizontal ke Player
        float distance =
            Mathf.Abs(
                player.position.x -
                transform.position.x
            );

        // Player masuk radar
        if (distance <= detectionRange)
        {
            StartCoroutine(ChargeAttack());
        }
    }


    // =========================================
    // CHARGE
    // =========================================

    private IEnumerator ChargeAttack()
    {
        canCharge = false;

        // =====================================
        // TENTUKAN ARAH PLAYER
        // =====================================

        if (player.position.x > transform.position.x)
        {
            // Player di kanan
            chargeDirection = 1f;
        }
        else
        {
            // Player di kiri
            chargeDirection = -1f;
        }

        // Hadap Player
        FaceDirection(chargeDirection);

        // =====================================
        // ANCANG-ANCANG
        // =====================================

        SetWalk(false);

        yield return new WaitForSeconds(prepareTime);

        // =====================================
        // MULAI CHARGE
        // =====================================

        isCharging = true;

        // Mulai animasi jalan
        SetWalk(true);

        float timer = 0f;

        while (timer < chargeDuration)
        {
            transform.position +=
                Vector3.right *
                chargeDirection *
                chargeSpeed *
                Time.deltaTime;

            timer += Time.deltaTime;

            yield return null;
        }

        // =====================================
        // SELESAI CHARGE
        // =====================================

        isCharging = false;

        // Kembali ke IDLE
        SetWalk(false);

        // =====================================
        // COOLDOWN
        // =====================================

        yield return new WaitForSeconds(
            chargeCooldown
        );

        canCharge = true;
    }


    // =========================================
    // HADAP PLAYER
    // =========================================

    private void FaceDirection(float direction)
    {
        if (sr == null)
            return;

        /*
         * Sprite asli babi menghadap KIRI.
         *
         * Charge kiri  = flipX false
         * Charge kanan = flipX true
         */

        if (direction < 0)
        {
            sr.flipX = false;
        }
        else
        {
            sr.flipX = true;
        }
    }


    // =========================================
    // ANIMASI WALK
    // =========================================

    private void SetWalk(bool walking)
    {
        if (anim == null)
            return;

        // Harus sama persis dengan Parameter Animator
        anim.SetBool("Walk", walking);
    }


    // =========================================
    // DAMAGE
    // =========================================

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isCharging)
            return;

        if (!other.CompareTag("Player"))
            return;

        PlayerHealth health =
            other.GetComponent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(
                damage,
                transform.position
            );

            Debug.Log(
                "Babi menyeruduk Player!"
            );
        }

        // Hentikan charge
        isCharging = false;

        // Kembali ke IDLE
        SetWalk(false);
    }


    // =========================================
    // GIZMOS RADAR
    // =========================================

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );
    }
}