using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Input System")]
    [SerializeField] private InputActionAsset inputActions;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction interactAction;

    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 8f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float checkRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Jump Sound")]
    [SerializeField] private AudioSource jumpSource;
    [SerializeField] private AudioClip jumpSound;

    [Header("Footstep Sound")]
    [SerializeField] private AudioSource footstepSource;
    [SerializeField] private AudioClip footstepSound;
    [SerializeField] private float footstepInterval = 0.3f;

    private float footstepTimer;

    private Rigidbody2D body;
    private Animator anim;
    private SpriteRenderer sr;

    private bool isGrounded;

    // Apakah kontrol player sedang aktif
    private bool playerInputEnabled = true;


    // =========================================
    // AWAKE
    // =========================================

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        if (inputActions != null)
        {
            moveAction =
                inputActions.FindAction("Player/Move");

            jumpAction =
                inputActions.FindAction("Player/Jump");

            interactAction =
                inputActions.FindAction("Player/Interact");
        }
    }


    // =========================================
    // ENABLE
    // =========================================

    private void OnEnable()
    {
        EnablePlayerInput();
    }


    // =========================================
    // DISABLE
    // =========================================

    private void OnDisable()
    {
        DisablePlayerInput();
    }


    // =========================================
    // UPDATE
    // =========================================

    private void Update()
    {
        // Kalau input player dimatikan,
        // jangan proses movement/jump
        if (!playerInputEnabled)
        {
            UpdateIdleAnimation();
            return;
        }

        // =====================================
        // INPUT GERAK
        // =====================================

        Vector2 moveInput = Vector2.zero;

        if (moveAction != null)
        {
            moveInput =
                moveAction.ReadValue<Vector2>();
        }

        float horizontalInput =
            moveInput.x;


        // =====================================
        // FLIP
        // =====================================

        if (horizontalInput > 0.01f)
        {
            sr.flipX = false;
        }
        else if (horizontalInput < -0.01f)
        {
            sr.flipX = true;
        }


        // =====================================
        // GROUND CHECK
        // =====================================

        if (groundCheck != null)
        {
            isGrounded =
                Physics2D.OverlapCircle(
                    groundCheck.position,
                    checkRadius,
                    groundLayer
                );
        }
        else
        {
            isGrounded = false;
        }


        // =====================================
        // JUMP
        // =====================================

        if (jumpAction != null &&
            jumpAction.WasPressedThisFrame() &&
            isGrounded)
        {
            body.velocity =
                new Vector2(
                    body.velocity.x,
                    jumpForce
                );

            if (jumpSource != null &&
                jumpSound != null)
            {
                jumpSource.PlayOneShot(jumpSound);
            }
        }


        // =====================================
        // FOOTSTEP
        // =====================================

        bool isWalking =
            Mathf.Abs(horizontalInput) > 0.01f;

        if (isWalking && isGrounded)
        {
            footstepTimer -= Time.deltaTime;

            if (footstepTimer <= 0f)
            {
                if (footstepSource != null &&
                    footstepSound != null)
                {
                    footstepSource.PlayOneShot(
                        footstepSound
                    );
                }

                footstepTimer =
                    footstepInterval;
            }
        }
        else
        {
            footstepTimer = 0f;
        }


        // =====================================
        // ANIMATOR
        // =====================================

        if (anim != null)
        {
            anim.SetBool(
                "walk",
                isWalking
            );

            anim.SetBool(
                "grounded",
                isGrounded
            );
        }
    }


    // =========================================
    // FIXED UPDATE
    // =========================================

    private void FixedUpdate()
    {
        if (!playerInputEnabled)
        {
            // Berhentikan gerakan horizontal
            body.velocity =
                new Vector2(
                    0f,
                    body.velocity.y
                );

            return;
        }

        Vector2 moveInput = Vector2.zero;

        if (moveAction != null)
        {
            moveInput =
                moveAction.ReadValue<Vector2>();
        }

        float horizontalInput =
            moveInput.x;

        body.velocity =
            new Vector2(
                horizontalInput * speed,
                body.velocity.y
            );
    }


    // =========================================
    // PAUSE PLAYER INPUT
    // =========================================

    public void PausePlayerInput()
    {
        playerInputEnabled = false;

        // Reset velocity horizontal
        if (body != null)
        {
            body.velocity =
                new Vector2(
                    0f,
                    body.velocity.y
                );
        }

        Debug.Log("Player Input OFF");
    }


    // =========================================
    // RESUME PLAYER INPUT
    // =========================================

    public void ResumePlayerInput()
    {
        playerInputEnabled = true;

        Debug.Log("Player Input ON");
    }


    // =========================================
    // ENABLE ACTION MAP
    // =========================================

    private void EnablePlayerInput()
    {
        if (inputActions == null)
            return;

        InputActionMap playerMap =
            inputActions.FindActionMap("Player");

        if (playerMap != null)
        {
            playerMap.Enable();
        }

        playerInputEnabled = true;
    }


    // =========================================
    // DISABLE ACTION MAP
    // =========================================

    private void DisablePlayerInput()
    {
        if (inputActions == null)
            return;

        InputActionMap playerMap =
            inputActions.FindActionMap("Player");

        if (playerMap != null)
        {
            playerMap.Disable();
        }

        playerInputEnabled = false;
    }


    // =========================================
    // IDLE ANIMATION
    // =========================================

    private void UpdateIdleAnimation()
    {
        if (anim != null)
        {
            anim.SetBool("walk", false);
        }
    }


    // =========================================
    // SPEED BUFF
    // =========================================

    public IEnumerator SpeedBuff(
        float duration,
        float bonusSpeed)
    {
        speed += bonusSpeed;

        yield return new WaitForSeconds(duration);

        speed -= bonusSpeed;
    }


    // =========================================
    // JUMP BUFF
    // =========================================

    public IEnumerator JumpBuff(
        float duration,
        float bonusJump)
    {
        jumpForce += bonusJump;

        yield return new WaitForSeconds(duration);

        jumpForce -= bonusJump;
    }


    // =========================================
    // GET SPEED
    // =========================================

    public float GetSpeed()
    {
        return speed;
    }


    // =========================================
    // GET JUMP FORCE
    // =========================================

    public float GetJumpForce()
    {
        return jumpForce;
    }


    // =========================================
    // GIZMOS
    // =========================================

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            groundCheck.position,
            checkRadius
        );
    }
}