using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 2 (movement, flipX, ground check), Lab 3 (animation parameters),
// Lab 7 (sound effects) and Lab 8 (no input while paused).
// Controls match Levels 4 and 6: A/D or arrows move, Space jumps, J strikes, K parries, Left Shift dodges.
public class PlayerController : MonoBehaviour  // the player movement script, on Kael
{
    public float moveSpeed = 5.5f;   //how fast the character moves
    public float jumpHeight = 12f;   //how high the character jumps
    public float dodgeSpeed = 10f;   //speed of the short dodge dash

    public KeyCode L = KeyCode.A;            //left movement button
    public KeyCode R = KeyCode.D;            //right movement button
    public KeyCode Spacebar = KeyCode.Space; //jump button
    public KeyCode AttackKey = KeyCode.J;    //sword strike
    public KeyCode ParryKey = KeyCode.K;     //timed parry
    public KeyCode DodgeKey = KeyCode.LeftShift;  // dodge button

    public Transform groundCheck;       //an invisible point at the player's feet
    public float groundCheckRadius = 0.2f;  // size of the ground-check circle
    public LayerMask whatIsGround;      //what counts as ground (the Ground layer)
    private bool grounded;              //is the character standing on solid ground?

    public Transform attackPoint;       //point in front of the sword
    public float attackRange = 0.9f;  // how far the sword reaches
    public int attackDamage = 28;  // damage of one sword strike (the same 28 as Levels 4 and 6)
    public float attackCooldown = 0.5f;  // seconds between strikes
    private float nextAttackTime = 0f;  // earliest time the next strike is allowed

    public bool isParrying = false;     //true for a short moment after K is pressed
    public float parryDuration = 0.25f;  // how long one parry lasts
    private float parryTime = 0f;  // time left in the current parry

    private float dodgeTime = 0f;  // time left in the current dodge
    private float knockTime = 0f;       //while above 0 Kael is being pushed back and cannot steer
    public float lastAttackTime = -10f; //Level 5: the Mirror Knight copies Kael's last strike
    public float lastJumpTime = -10f;   //and his last jump
    public bool facingRight = true;  // which way Kael faces

    public AudioClip jump1;  // first jump sound
    public AudioClip jump2;  // second jump sound
    public AudioClip swing1;  // first sword swing sound
    public AudioClip swing2;  // second sword swing sound
    public AudioClip dodgeSound;     //whoosh when Kael dodges
    public AudioClip parryRaise;     //short ring when Kael raises his sword to parry

    private Animator anim;  // plays Kael's animations
    private Rigidbody2D body;  // Kael's physics body
    private SpriteRenderer sprite;  // Kael's picture

    void Start()  // Start runs once when the scene begins
    {
        anim = GetComponentInChildren<Animator>();  // find the Animator on Kael's art
        body = GetComponent<Rigidbody2D>();  // find the Rigidbody 2D
        sprite = GetComponentInChildren<SpriteRenderer>();  // find Kael's Sprite Renderer
    }

    void FixedUpdate()  // FixedUpdate runs at a steady rate with the physics
    {
        //checks whether the circle at the player's feet touches the ground layer
        grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround);  // true if the circle overlaps the ground
    }

    void Update()  // Update runs once every frame
    {
        if (!PauseResume.paused && !MessageDisplay.blockingInput)  // only read the keys when not paused and no story moment holds Kael
        {
            if (Input.GetKeyDown(Spacebar) && grounded) //only jump when standing on the ground
            {
                Jump();  // jump
            }

            if (dodgeTime > 0)  // if Kael is dodging
            {
                dodgeTime = dodgeTime - Time.deltaTime; //keep dashing until the dodge ends
            }
            else if (knockTime > 0)  // if Kael is being knocked back
            {
                knockTime = knockTime - Time.deltaTime; //keep sliding back until the knockback ends
            }
            else if (Input.GetKey(L) || Input.GetKey(KeyCode.LeftArrow))  // left key held
            {
                body.velocity = new Vector2(-moveSpeed, body.velocity.y);  // run left, keeping the vertical speed
                facingRight = false;  // face left
            }
            else if (Input.GetKey(R) || Input.GetKey(KeyCode.RightArrow))  // right key held
            {
                body.velocity = new Vector2(moveSpeed, body.velocity.y);  // run right, keeping the vertical speed
                facingRight = true;  // face right
            }
            else  // no direction key held
            {
                body.velocity = new Vector2(0, body.velocity.y); //stop when no key is held
            }

            if (Input.GetKeyDown(AttackKey) && Time.time >= nextAttackTime)  // strike key pressed and the cooldown is over
            {
                Attack();  // strike
            }

            if (Input.GetKeyDown(ParryKey))  // parry key pressed
            {
                isParrying = true;  // start the parry
                parryTime = parryDuration;  // for the parry duration
                anim.Play("attack", 0, 0.1f); //raise the sword to block
                if (AudioManager.instance != null)  // if the Audio Manager exists
                {
                    AudioManager.instance.PlaySingle(parryRaise);  // play the parry sound
                }
            }

            if (Input.GetKeyDown(DodgeKey) && grounded && dodgeTime <= 0)  // dodge key pressed while on the ground and not already dodging
            {
                Dodge();  // dodge
            }
        }

        //the parry only lasts a short time
        if (isParrying)  // while parrying
        {
            parryTime = parryTime - Time.deltaTime;  // count down
            if (parryTime <= 0)  // when time is up
            {
                isParrying = false;  // the parry ends
            }
        }

        sprite.flipX = !facingRight; //face the direction of movement
        if (isParrying)  // while parrying
        {
            sprite.color = Color.cyan; //cyan flash shows the parry is active
        }
        else if (sprite.color == Color.cyan)  // the parry ended but Kael is still cyan
        {
            sprite.color = Color.white;  // back to normal colours
        }

        //Lab 3: send the movement values to the Animator
        anim.SetFloat("Speed", Mathf.Abs(body.velocity.x));  // running speed (always positive)
        anim.SetFloat("Height", body.velocity.y);  // going up or down
        anim.SetBool("Grounded", grounded);  // on the ground or in the air
    }

    void Jump()  // makes Kael jump
    {
        lastJumpTime = Time.time;  // remember when Kael jumped (for the Mirror Knight)
        body.velocity = new Vector2(body.velocity.x, jumpHeight); //jump straight up without stopping the run
        if (AudioManager.instance != null)  // if the Audio Manager exists
        {
            AudioManager.instance.RandomizeSfx(jump1, jump2);  // play one of the jump sounds
        }
    }

    void Dodge()  // makes Kael dash a short way
    {
        dodgeTime = 0.18f;  // the dash lasts 0.18 seconds
        float direction = facingRight ? 1 : -1;  // 1 when facing right, -1 when facing left
        body.velocity = new Vector2(direction * dodgeSpeed, body.velocity.y);  // dash forward
        GetComponent<PlayerStats>().MakeImmune(0.3f); //attacks pass through during the dodge
        if (AudioManager.instance != null)  // if the Audio Manager exists
        {
            AudioManager.instance.PlaySingle(dodgeSound);  // play the dodge sound
        }
    }

    void Attack()  // makes Kael strike with his sword
    {
        nextAttackTime = Time.time + attackCooldown;  // wait before the next strike
        lastAttackTime = Time.time;  // remember when Kael struck (for the Mirror Knight)
        anim.Play("attack", 0, 0);  // play the strike animation
        if (AudioManager.instance != null)  // if the Audio Manager exists
        {
            AudioManager.instance.RandomizeSfx(swing1, swing2);  // play one of the swing sounds
        }

        //move the attack point to the side the player faces
        float side = facingRight ? 1 : -1;  // 1 when facing right, -1 when facing left
        attackPoint.localPosition = new Vector3(side * 0.9f, attackPoint.localPosition.y, 0);  // put the attack point in front of Kael

        //find everything inside the sword's reach
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange);  // every collider in the sword's circle
        foreach (Collider2D hit in hits)  // go through each one
        {
            if (hit.tag == "Boss")  // if it is a boss
            {
                hit.GetComponentInParent<BossController>().TakeHit(attackDamage);  // damage the boss
            }
            else if (hit.tag == "Breakable")  // if it is a breakable vessel
            {
                hit.GetComponent<BrickBreak>().Break();  // break it
            }
        }
    }

    // Same push as Level 6: a hit or a body bump throws Kael 4 units sideways and 2 up, away from what touched him.
    public void Knockback(Vector3 from)  // pushes Kael away from a point
    {
        float side = transform.position.x >= from.x ? 1 : -1;   //push away from the attacker
        body.velocity = new Vector2(side * 4f, 2f);              //Level 6 knockback strength
        knockTime = 0.16f;                                       //Level 6 knockback length
        facingRight = side < 0;                                  //keep looking at the attacker
    }

    // Used when Kael lands on a boss's head: he slides off forwards, so jumping over the boss always works.
    public void SlideOff()  // pushes Kael off the top of a boss the way he faces
    {
        float side = facingRight ? 1 : -1;  // the way Kael faces
        body.velocity = new Vector2(side * 4f, 3f);  // forwards and a little up
        knockTime = 0.16f;  // no steering for a moment, like a knockback
    }

    // Used by the boss scripts: a parry only counts while the player faces the attacker.
    public bool CanParry(Vector3 attackerPosition)  // true if Kael is parrying and facing the attacker
    {
        bool attackerOnRight = attackerPosition.x > transform.position.x;  // is the attacker on Kael's right?
        return isParrying && attackerOnRight == facingRight;  // parrying, and facing the same side as the attacker
    }

    public bool IsGrounded()  // tells other scripts if Kael is on the ground
    {
        return grounded;  // the result of the ground check
    }
}
