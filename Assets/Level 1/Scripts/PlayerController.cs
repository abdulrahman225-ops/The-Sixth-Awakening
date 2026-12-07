using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4.8f;
    public float jumpHeight = 8f;
    public KeyCode leftKey = KeyCode.LeftArrow;
    public KeyCode rightKey = KeyCode.RightArrow;
    public KeyCode jumpKey = KeyCode.Space;

    [Header("Grounding")]
    [Tooltip("Child marker at the player's feet. Select Kael in Scene view to see the check radius.")]
    public Transform groundCheck;
    public float groundCheckRadius = .15f;
    public LayerMask whatIsGround;
    public bool Grounded { get; private set; }

    Rigidbody2D body;
    SpriteRenderer sprite;
    Animator animator;
    PlayerDefense defense;
    RisingPlatform groundPlatform;
    bool waitingForLanding;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        defense = GetComponent<PlayerDefense>();
    }

    void Update()
    {
        float direction = ReadMoveDirection();
        if (direction != 0) sprite.flipX = direction < 0;
        float speed = Input.GetKey(KeyCode.LeftShift) ? 6.5f : moveSpeed;
        float horizontal = defense != null && defense.IsDodging ? defense.DodgeVelocity : direction * speed;
        float platformSpeed = Grounded && groundPlatform != null ? groundPlatform.TravelVelocity.x : 0f;
        body.velocity = new Vector2(horizontal + platformSpeed, body.velocity.y);
        if (Input.GetKeyDown(jumpKey) && Grounded) Jump();
        animator.SetFloat("Speed", Mathf.Abs(horizontal));
        animator.SetFloat("Height", body.velocity.y);
        animator.SetBool("Grounded", Grounded);
    }

    public float ReadMoveDirection()
    {
        bool left = Input.GetKey(leftKey) || Input.GetKey(KeyCode.A);
        bool right = Input.GetKey(rightKey) || Input.GetKey(KeyCode.D);
        if (left == right) return 0f;
        return left ? -1f : 1f;
    }

    void FixedUpdate()
    {
        var floor = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround);
        groundPlatform = floor == null ? null : floor.GetComponent<RisingPlatform>();
        float upwardAllowance = groundPlatform == null ? 0f : Mathf.Max(0f, groundPlatform.TravelVelocity.y);
        Grounded = floor != null && body.velocity.y <= upwardAllowance + .05f;
        if (waitingForLanding && Grounded && body.velocity.y <= .05f)
        {
            waitingForLanding = false;
            if (Level1Audio.Instance != null) Level1Audio.Instance.PlayLanding();
        }
    }

    void Jump()
    {
        body.velocity = new Vector2(body.velocity.x, jumpHeight);
        Grounded = false;
        waitingForLanding = true;
        if (Level1Audio.Instance != null) Level1Audio.Instance.PlayJump();
    }

    public void ResetForRespawn()
    {
        waitingForLanding = false;
        Grounded = false;
        groundPlatform = null;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    public void Attack() { animator.SetTrigger("Attack"); }
}
