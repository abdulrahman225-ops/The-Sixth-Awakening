using UnityEngine;

/// <summary>Alternates the Gaoler's warned chain swing and low sweep, with a counter window after each.</summary>
public sealed class IronGaolerBoss : MonoBehaviour
{
    public Transform player;
    public Level1Manager manager;
    public GameObject healthWidget;
    public float activationX = 26.5f;
    public float chaseSpeed = 1.05f;
    public float attackRange = 2.5f;
    public int attackDamage = 24;
    [Min(.5f)] public float windupSeconds = 1.25f;
    public float recoverySeconds = 1.3f;
    public bool IsActive { get; private set; }
    public bool IsDefeated { get; private set; }

    SixthAwakening.HealthComponent health;
    Animator animator;
    SpriteRenderer spriteRenderer;
    enum Phase { Dormant, Ready, Windup, Recovery, Dead }
    Phase phase;
    float phaseEndsAt;
    float windupStartedAt;
    float nextAttackAt;
    const float ImpactFrameSeconds = .25f;
    float finishSwingAt;
    int swingDirection = 1;
    bool nextAttackIsSweep;
    bool currentAttackIsSweep;
    bool jumpCuePending;
    Vector3 spawnPosition;

    void Awake()
    {
        health = GetComponent<SixthAwakening.HealthComponent>();
        spawnPosition = transform.position;
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (healthWidget != null) healthWidget.SetActive(false);
    }

    void Update()
    {
        if (IsDefeated) return;
        if (health != null && health.IsDead) { Defeat(); return; }
        if (player == null || (manager != null && !manager.RouteIsOpen) || player.position.x < activationX) return;
        if (!IsActive) Activate();

        float dx = player.position.x - transform.position.x;
        switch (phase)
        {
            case Phase.Ready:
                if (spriteRenderer != null) spriteRenderer.flipX = dx < 0;
                if (Mathf.Abs(dx) > attackRange + .25f)
                {
                    transform.position = new Vector3(Mathf.MoveTowards(transform.position.x, player.position.x - Mathf.Sign(dx) * 1.25f, chaseSpeed * Time.deltaTime), transform.position.y, transform.position.z);
                    Play("walk");
                }
                else if (Time.time >= nextAttackAt) BeginWindup();
                else Play("idle");
                break;
            case Phase.Windup:
                if (jumpCuePending && Time.time >= phaseEndsAt - .35f)
                {
                    jumpCuePending = false;
                    if (manager != null) manager.ShowCombatCue("JUMP NOW — Space", .35f);
                }
                // The clip calls OnSwingImpact. The extra frame allowance covers a missing event.
                if (Time.time >= phaseEndsAt + .12f) OnSwingImpact();
                break;
            case Phase.Recovery:
                if (Time.time >= finishSwingAt) Play("idle");
                if (Time.time >= phaseEndsAt) phase = Phase.Ready;
                break;
        }
    }

    public void Activate()
    {
        if (IsActive || IsDefeated) return;
        IsActive = true;
        phase = Phase.Ready;
        nextAttackAt = Time.time + 5f;
        if (healthWidget != null) healthWidget.SetActive(true);
        if (manager != null) manager.BeginBossFight();
        Play("idle");
    }

    void BeginWindup()
    {
        phase = Phase.Windup;
        float windup = Mathf.Max(.5f, windupSeconds);
        windupStartedAt = Time.time;
        phaseEndsAt = windupStartedAt + windup;
        swingDirection = player.position.x < transform.position.x ? -1 : 1;
        currentAttackIsSweep = nextAttackIsSweep;
        nextAttackIsSweep = !nextAttackIsSweep;
        jumpCuePending = currentAttackIsSweep;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = currentAttackIsSweep
                ? new Color(.72f, .89f, 1f)
                : new Color(1f, .72f, .42f);
        }
        if (animator != null) animator.speed = ImpactFrameSeconds / windup;
        Play(currentAttackIsSweep ? "lowSweep" : "attack");
        if (Level1Audio.Instance != null) Level1Audio.Instance.PlayChainWarning();
        if (manager != null)
            manager.ShowCombatCue(currentAttackIsSweep
                ? "LOW SWEEP — get ready to jump"
                : "HEAVY SWING — F to parry / Ctrl to dodge", windup);
    }

    // Animation event at the first impact sprite, 0.25 seconds into the clip.
    public void OnSwingImpact()
    {
        if (phase != Phase.Windup || player == null) return;
        phase = Phase.Recovery;
        finishSwingAt = Time.time + .32f;
        if (animator != null) animator.speed = 1f;
        if (spriteRenderer != null) spriteRenderer.color = Color.white;
        float distanceInFront = swingDirection * (player.position.x - transform.position.x);
        bool inRange = distanceInFront >= -.3f && distanceInFront <= attackRange;
        var defense = player.GetComponent<PlayerDefense>();
        bool dodged = defense != null && defense.IsDodging;
        bool parried = !currentAttackIsSweep && defense != null && defense.IsParrying;
        var platformController = player.GetComponent<PlayerController>();
        bool airborne = platformController != null && !platformController.Grounded;
        bool jumpedOverSweep = currentAttackIsSweep && airborne;
        bool avoided = currentAttackIsSweep ? jumpedOverSweep : dodged || parried;

        if (inRange && !avoided)
        {
            var playerHealth = player.GetComponent<PlayerStats>();
            var audio = Level1Audio.Instance;
            if (playerHealth != null && playerHealth.TakeDamage(attackDamage) && audio != null)
            {
                if (!currentAttackIsSweep && defense != null && defense.TriedParrySince(windupStartedAt))
                    audio.PlayBlockedHit();
                else
                    audio.PlayImpact();
            }
        }

        phaseEndsAt = Time.time + recoverySeconds + (parried ? .45f : 0f);
        nextAttackAt = phaseEndsAt + .35f;

        if (manager != null)
        {
            manager.ShowCombatCue(parried && inRange ? "Parried!  J / click to counter" : "Opening!  J / click to strike", phaseEndsAt - Time.time);
        }
        if (parried && inRange && Level1Audio.Instance != null) Level1Audio.Instance.PlayParry();
    }

    public bool TakeHit(int amount)
    {
        if (!IsActive || IsDefeated || health == null || phase != Phase.Recovery) return false;
        bool applied = health.ApplyDamage(amount);
        if (applied && spriteRenderer != null) spriteRenderer.color = Color.white;
        if (health.IsDead) Defeat();
        return applied;
    }

    public void ResetEncounter()
    {
        if (IsDefeated) return;
        transform.position = spawnPosition;
        IsActive = false;
        phase = Phase.Dormant;
        nextAttackIsSweep = false;
        if (health != null) health.ResetHealth();
        if (healthWidget != null) healthWidget.SetActive(false);
        if (spriteRenderer != null) spriteRenderer.color = Color.white;
        if (animator != null) animator.speed = 1f;
        Play("idle");
    }

    void Defeat()
    {
        if (IsDefeated) return;
        IsDefeated = true;
        phase = Phase.Dead;
        foreach (var collider in GetComponents<Collider2D>()) collider.enabled = false;
        if (healthWidget != null) healthWidget.SetActive(false);
        if (spriteRenderer != null) spriteRenderer.color = Color.white;
        Play("death");
        if (manager != null) manager.BossDefeated();
    }

    void Play(string state)
    {
        if (animator != null && animator.HasState(0, Animator.StringToHash(state)) && !animator.GetCurrentAnimatorStateInfo(0).IsName(state))
            animator.Play(state, 0, 0f);
    }
}
