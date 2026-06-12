using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float runSpeed = 7f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float climbSpeed = 3.5f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.12f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Animation")]
    [SerializeField] private Animator animator;

    private Rigidbody2D rb;
    private PlayerInput playerInput;
    private float defaultGravityScale;

    private bool isGrounded;
    private bool isTouchingLadder;
    private bool isClimbing;
    private bool jumpQueued;

    public void Configure(Transform configuredGroundCheck, LayerMask configuredGroundLayer, Animator configuredAnimator)
    {
        groundCheck = configuredGroundCheck;
        groundLayer = configuredGroundLayer;
        animator = configuredAnimator;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        defaultGravityScale = rb.gravityScale;
    }

    private void Update()
    {
        playerInput.ReadInput();
        UpdateGroundedState();
        HandleClimbState();
        QueueJump();
        UpdateFacingDirection();
        UpdateAnimator();
    }

    private void FixedUpdate()
    {
        ApplyHorizontalMovement();
        ApplyClimbMovement();
        ApplyJump();
    }

    private void UpdateGroundedState()
    {
        if (groundCheck == null)
        {
            isGrounded = false;
            return;
        }

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void HandleClimbState()
    {
        bool hasVerticalInput = Mathf.Abs(playerInput.Move.y) > 0.01f;

        if (isTouchingLadder && (hasVerticalInput || isClimbing))
        {
            if (!isClimbing)
            {
                isClimbing = true;
                rb.gravityScale = 0f;
                rb.velocity = new Vector2(rb.velocity.x, 0f);
            }
        }
        else if (isClimbing)
        {
            isClimbing = false;
            rb.gravityScale = defaultGravityScale;
        }
    }

    private void QueueJump()
    {
        if (playerInput.JumpPressed && isGrounded && !isClimbing)
        {
            jumpQueued = true;
        }
    }

    private void ApplyHorizontalMovement()
    {
        float speed = playerInput.RunHeld ? runSpeed : walkSpeed;
        float velocityX = playerInput.Move.x * speed;

        if (isClimbing)
        {
            velocityX *= 0.5f;
        }

        rb.velocity = new Vector2(velocityX, rb.velocity.y);
    }

    private void ApplyClimbMovement()
    {
        if (!isClimbing)
        {
            return;
        }

        rb.velocity = new Vector2(rb.velocity.x, playerInput.Move.y * climbSpeed);
    }

    private void ApplyJump()
    {
        if (!jumpQueued)
        {
            return;
        }

        jumpQueued = false;
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayJump();
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.TriggerJumpPulse();
        }
    }

    private void UpdateFacingDirection()
    {
        if (Mathf.Abs(playerInput.Move.x) <= 0.01f)
        {
            return;
        }

        Vector3 localScale = transform.localScale;
        localScale.x = Mathf.Sign(playerInput.Move.x) * Mathf.Abs(localScale.x);
        transform.localScale = localScale;
    }

    private void UpdateAnimator()
    {
        if (animator == null)
        {
            return;
        }

        animator.SetFloat("speed", Mathf.Abs(rb.velocity.x));
        animator.SetBool("isGrounded", isGrounded);
        animator.SetBool("isClimbing", isClimbing);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ladder") || other.GetComponent<LadderZone>() != null)
        {
            isTouchingLadder = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder") || other.GetComponent<LadderZone>() != null)
        {
            isTouchingLadder = false;

            if (isClimbing)
            {
                isClimbing = false;
                rb.gravityScale = defaultGravityScale;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
        {
            return;
        }

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    private void OnDisable()
    {
        if (rb != null)
        {
            rb.gravityScale = defaultGravityScale;
        }
    }
}
