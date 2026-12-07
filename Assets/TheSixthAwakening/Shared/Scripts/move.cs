using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class move : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4.8f;
    public float runSpeed = 7f;
    public float jumpHeight = 8.2f;
    public KeyCode Spacebar = KeyCode.Space;
    public KeyCode L = KeyCode.A;
    public KeyCode R = KeyCode.D;
    public KeyCode RunKey = KeyCode.LeftShift;
    [Header("Grounding")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.18f;
    public LayerMask whatIsGround = ~0;
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.14f;

    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    Animator anim;
    Collider2D bodyCollider;
    PlayerDefense defense;
    public void ResetForRespawn()
    {
        grounded = false;
        jumpRequestedTime = lastGroundedTime = -10f;
        actionAnimationUntil = 0f;
    }
    bool hasIdle, hasWalk, hasRun, hasJump, hasAttack;
    bool grounded;
    float lastGroundedTime = -10f;
    float jumpRequestedTime = -10f;
    float actionAnimationUntil;
    string actionAnimation;

    public bool IsGrounded => grounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        bodyCollider = GetComponent<Collider2D>();
        defense = GetComponent<PlayerDefense>();
        if (anim != null)
        {
            foreach (var state in new[] { "idle", "walk", "run", "jump", "attack" })
            {
                bool exists = anim.HasState(0, Animator.StringToHash(state));
                if (state == "idle") hasIdle = exists;
                else if (state == "walk") hasWalk = exists;
                else if (state == "run") hasRun = exists;
                else if (state == "jump") hasJump = exists;
                else if (state == "attack") hasAttack = exists;
            }
        }
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    void Update()
    {
        float horizontal = ReadHorizontal();
        if (Input.GetKeyDown(Spacebar) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            jumpRequestedTime = Time.time;
        if (spriteRenderer != null && Mathf.Abs(horizontal) > 0.01f)
            spriteRenderer.flipX = horizontal < 0f;

        if (Time.time < actionAnimationUntil) return;
        actionAnimation = null;
        if (!grounded) PlayLocomotion("jump", hasJump);
        else if (Mathf.Abs(horizontal) > 0.01f && Input.GetKey(RunKey))
        {
            if (hasRun) PlayLocomotion("run", true);
            else PlayLocomotion("walk", hasWalk);
        }
        else if (Mathf.Abs(horizontal) > 0.01f) PlayLocomotion("walk", hasWalk);
        else PlayLocomotion("idle", hasIdle);
    }

    void FixedUpdate()
    {
        float horizontal = ReadHorizontal();
        float speed = Input.GetKey(RunKey) ? runSpeed : moveSpeed;
        rb.velocity = new Vector2(defense != null && defense.IsDodging ? defense.DodgeVelocity : horizontal * speed, rb.velocity.y);
        grounded = rb.velocity.y <= .1f && CheckGrounded();
        if (grounded) lastGroundedTime = Time.time;
        if (Time.time - jumpRequestedTime <= jumpBufferTime && Time.time - lastGroundedTime <= coyoteTime)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
            jumpRequestedTime = -10f;
            lastGroundedTime = -10f;
            grounded = false;
        }
    }

    float ReadHorizontal()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        if (Input.GetKey(L)) horizontal = -1f;
        if (Input.GetKey(R)) horizontal = 1f;
        return horizontal;
    }

    void PlayLocomotion(string state, bool available)
    {
        if (anim == null || !available) return;
        if (anim.GetCurrentAnimatorStateInfo(0).IsName(state)) return;
        anim.Play(state, 0, 0f);
    }

    public void PlayActionAnimation(string state, float duration)
    {
        if (anim == null) return;
        bool available = state == "attack" ? hasAttack : anim.HasState(0, Animator.StringToHash(state));
        if (!available) return;
        actionAnimation = state;
        actionAnimationUntil = Time.time + duration;
        anim.Play(state, 0, 0f);
    }

    bool CheckGrounded()
    {
        if (groundCheck != null)
            return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround) != null;
        if (bodyCollider == null) return false;
        Bounds b = bodyCollider.bounds;
        float inset = Mathf.Max(0.02f, b.extents.x * 0.35f);
        Vector2 left = new Vector2(b.min.x + inset, b.min.y + 0.035f);
        Vector2 right = new Vector2(b.max.x - inset, b.min.y + 0.035f);
        return HasGroundBelow(left) || HasGroundBelow(right);
    }

    bool HasGroundBelow(Vector2 origin)
    {
        var hits = Physics2D.RaycastAll(origin, Vector2.down, 0.12f, whatIsGround);
        foreach (var hit in hits)
            if (hit.collider != null && hit.collider != bodyCollider && !hit.collider.isTrigger) return true;
        return false;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null) { Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius); }
    }
}
