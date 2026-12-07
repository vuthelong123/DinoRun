using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Điều khiển khủng long (Player): nhảy (có hỗ trợ nhảy thấp/cao, jump buffer),
/// cúi (thu nhỏ BoxCollider2D), rơi nhanh khi nhấn cúi trên không và đồng bộ Animator.
/// Dùng New Input System (Keyboard.current).
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int IsCrouchingHash = Animator.StringToHash("IsCrouching");

    [Header("Nhảy (Jump)")]
    [SerializeField, Min(0f)] private float jumpForce = 13.5f;
    [SerializeField, Range(0.1f, 1f)] private float jumpCutMultiplier = 0.5f;
    [SerializeField, Min(0f)] private float coyoteTime = 0.08f;
    [SerializeField, Min(0f)] private float jumpBufferTime = 0.12f;

    [Header("Trọng lực & Rơi nhanh (Fast-Fall)")]
    [SerializeField, Min(0.1f)] private float baseGravityScale = 4.2f;
    [SerializeField, Min(1f)] private float fallGravityMultiplier = 1.35f;
    [SerializeField, Min(1f)] private float fastFallGravityMultiplier = 2.8f;

    [Header("Kiểm tra mặt đất (Ground Check)")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.65f, 0.12f);
    [SerializeField] private LayerMask groundLayer;

    [Header("Hitbox khi đứng và khi cúi")]
    [SerializeField] private Vector2 standingColliderSize = new Vector2(0.75f, 0.95f);
    [SerializeField] private Vector2 standingColliderOffset = new Vector2(0f, 0.475f);
    [SerializeField] private Vector2 crouchingColliderSize = new Vector2(0.90f, 0.55f);
    [SerializeField] private Vector2 crouchingColliderOffset = new Vector2(0f, 0.275f);

    [Header("Animation")]
    [SerializeField] private Animator animator;

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;

    private Vector3 initialPosition;
    private bool isAlive = true;
    private int ignoreInputFrame = -1;
    private bool isGrounded;
    private bool isCrouching;
    private bool crouchHeld;
    private bool? crouchOverride;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private bool pendingJumpCut;

    public event Action OnJumped;
    public event Action OnHazardHit;

    public bool IsAlive => isAlive;
    public bool IsGrounded => isGrounded;
    public bool IsCrouching => isCrouching;

    private void Awake()
    {
        initialPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (groundCheck == null)
        {
            Transform found = transform.Find("GroundCheck");
            groundCheck = found != null ? found : transform;
        }

        if (groundLayer.value == 0)
        {
            int layer = LayerMask.NameToLayer("Ground");
            if (layer >= 0)
            {
                groundLayer = 1 << layer;
            }
        }

        rb.gravityScale = baseGravityScale;
        ApplyColliderState(false);
    }

    private void Update()
    {
        if (!isAlive)
        {
            return;
        }

        if (Time.frameCount != ignoreInputFrame)
        {
            ReadInput();
        }
        UpdateGroundState();
        UpdateTimers();
        UpdateCrouchState();
        UpdateAnimator();
    }

    private void FixedUpdate()
    {
        if (!isAlive)
        {
            return;
        }

        // Thực hiện nhảy nếu vừa bấm nhảy (trong jump buffer) và đang đứng trên đất (trong coyote time)
        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            ExecuteJump();
        }

        // Nhảy thấp hơn khi nhả phím nhảy sớm lúc đang bay lên
        if (pendingJumpCut)
        {
            pendingJumpCut = false;
            if (rb.linearVelocity.y > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
            }
        }

        // Điều chỉnh trọng lực để cú nhảy gọn và hỗ trợ rơi nhanh khi bấm cúi trên không
        if (!isGrounded && crouchHeld)
        {
            rb.gravityScale = baseGravityScale * fastFallGravityMultiplier;
            if (rb.linearVelocity.y > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            }
        }
        else if (!isGrounded && rb.linearVelocity.y < -0.05f)
        {
            rb.gravityScale = baseGravityScale * fallGravityMultiplier;
        }
        else
        {
            rb.gravityScale = baseGravityScale;
        }
    }

    /// <summary>
    /// Kích hoạt nhảy bằng code (tiện cho nút UI cảm ứng hoặc test).
    /// </summary>
    public void TriggerJump()
    {
        jumpBufferTimer = jumpBufferTime;
    }

    /// <summary>
    /// Ghi đè trạng thái cúi bằng code (truyền null để trả lại điều khiển bàn phím).
    /// </summary>
    public void SetCrouchOverride(bool? crouch)
    {
        crouchOverride = crouch;
    }

    /// <summary>
    /// Dừng điều khiển và vật lý khi khủng long đụng chướng ngại vật (Game Over).
    /// </summary>
    public void Die()
    {
        isAlive = false;
        crouchHeld = false;
        jumpBufferTimer = 0f;
        pendingJumpCut = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (animator != null)
        {
            animator.speed = 0f;
        }
    }

    /// <summary>
    /// Trạng thái đứng chờ trước khi người chơi bấm Space để bắt đầu chạy.
    /// </summary>
    public void SetWaitingToStart()
    {
        isAlive = false;
        isGrounded = true;
        isCrouching = false;
        crouchHeld = false;
        crouchOverride = null;
        jumpBufferTimer = 0f;
        pendingJumpCut = false;

        transform.position = initialPosition;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        ApplyColliderState(false);

        if (animator != null)
        {
            animator.SetBool(IsGroundedHash, true);
            animator.SetBool(IsCrouchingHash, false);
            animator.Play("Dino_Run", 0, 0f);
            animator.Update(0f);
            animator.speed = 0f;
        }
    }

    /// <summary>
    /// Khôi phục trạng thái ban đầu của khủng long khi bắt đầu hoặc chơi lại (Restart).
    /// </summary>
    public void ResetPlayer()
    {
        isAlive = true;
        ignoreInputFrame = Time.frameCount;
        isGrounded = true;
        isCrouching = false;
        crouchHeld = false;
        crouchOverride = null;
        coyoteTimer = coyoteTime;
        jumpBufferTimer = 0f;
        pendingJumpCut = false;

        transform.position = initialPosition;

        if (rb != null)
        {
            rb.simulated = true;
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = baseGravityScale;
        }

        ApplyColliderState(false);

        if (animator != null)
        {
            animator.speed = 1f;
            animator.SetBool(IsGroundedHash, true);
            animator.SetBool(IsCrouchingHash, false);
            animator.Play("Dino_Run", 0, 0f);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isAlive || other == null)
        {
            return;
        }

        if (other.CompareTag("Hazard"))
        {
            OnHazardHit?.Invoke();
        }
    }

    private void ReadInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            crouchHeld = crouchOverride ?? false;
            return;
        }

        bool jumpPressed = keyboard.spaceKey.wasPressedThisFrame
                        || keyboard.upArrowKey.wasPressedThisFrame
                        || keyboard.wKey.wasPressedThisFrame;

        bool jumpReleased = keyboard.spaceKey.wasReleasedThisFrame
                         || keyboard.upArrowKey.wasReleasedThisFrame
                         || keyboard.wKey.wasReleasedThisFrame;

        if (jumpPressed)
        {
            jumpBufferTimer = jumpBufferTime;
        }

        if (jumpReleased)
        {
            pendingJumpCut = true;
        }

        bool keyboardCrouch = keyboard.downArrowKey.isPressed
                           || keyboard.sKey.isPressed
                           || keyboard.leftCtrlKey.isPressed;

        crouchHeld = crouchOverride ?? keyboardCrouch;
    }

    private void UpdateGroundState()
    {
        Vector2 checkCenter = groundCheck != null ? (Vector2)groundCheck.position : (Vector2)transform.position;
        isGrounded = Physics2D.OverlapBox(checkCenter, groundCheckSize, 0f, groundLayer) != null;
    }

    private void UpdateTimers()
    {
        if (isGrounded)
        {
            coyoteTimer = coyoteTime;
        }
        else
        {
            coyoteTimer = Mathf.Max(0f, coyoteTimer - Time.deltaTime);
        }

        if (jumpBufferTimer > 0f)
        {
            jumpBufferTimer = Mathf.Max(0f, jumpBufferTimer - Time.deltaTime);
        }
    }

    private void UpdateCrouchState()
    {
        bool shouldCrouch = isGrounded && crouchHeld;
        if (shouldCrouch != isCrouching)
        {
            isCrouching = shouldCrouch;
            ApplyColliderState(isCrouching);
        }
    }

    private void ExecuteJump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        jumpBufferTimer = 0f;
        coyoteTimer = 0f;
        isGrounded = false;

        if (isCrouching)
        {
            isCrouching = false;
            ApplyColliderState(false);
        }

        OnJumped?.Invoke();
    }

    private void ApplyColliderState(bool crouching)
    {
        if (boxCollider == null)
        {
            return;
        }

        boxCollider.size = crouching ? crouchingColliderSize : standingColliderSize;
        boxCollider.offset = crouching ? crouchingColliderOffset : standingColliderOffset;
    }

    private void UpdateAnimator()
    {
        if (animator == null)
        {
            return;
        }

        animator.SetBool(IsGroundedHash, isGrounded);
        animator.SetBool(IsCrouchingHash, isCrouching);
    }

    private void OnDrawGizmosSelected()
    {
        Transform point = groundCheck != null ? groundCheck : transform;
        Gizmos.color = isGrounded ? Color.green : Color.yellow;
        Gizmos.DrawWireCube(point.position, groundCheckSize);
    }
}
