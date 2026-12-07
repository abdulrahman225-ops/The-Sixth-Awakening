using UnityEngine;

/// <summary>Level 1 defensive controls: timed parry and a short directional dodge.</summary>
[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerDefense : MonoBehaviour
{
    public KeyCode parryKey = KeyCode.F;
    public KeyCode dodgeKey = KeyCode.LeftControl;
    public float parryWindow = .22f;
    public float dodgeDuration = .32f;
    public float dodgeSpeed = 9f;
    public bool IsParrying { get { return Time.time <= parryUntil; } }
    public bool IsDodging { get { return Time.time <= dodgeUntil; } }
    public bool TriedParrySince(float time) { return parryUntil - parryWindow >= time; }

    SpriteRenderer spriteRenderer;
    PlayerController movement;
    float parryUntil = -1f;
    float dodgeUntil = -1f;
    public float DodgeVelocity { get; private set; }
    public void ResetForRespawn() { parryUntil = dodgeUntil = -1f; DodgeVelocity = 0f; }

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        movement = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (Input.GetKeyDown(parryKey))
        {
            parryUntil = Time.time + parryWindow;
        }

        if (Input.GetKeyDown(dodgeKey))
        {
            float direction = movement != null ? movement.ReadMoveDirection() : 0f;
            if (Mathf.Abs(direction) < .01f) direction = spriteRenderer != null && spriteRenderer.flipX ? -1f : 1f;
            DodgeVelocity = Mathf.Sign(direction) * dodgeSpeed;
            dodgeUntil = Time.time + dodgeDuration;
        }
    }
}
