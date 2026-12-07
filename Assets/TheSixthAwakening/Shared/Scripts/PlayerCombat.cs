using UnityEngine;

public sealed class PlayerCombat : MonoBehaviour
{
    public float attackRange = 3f;
    public float attackDamage = 75f;
    public float attackCooldown = 0.55f;
    IronGaolerBoss boss;
    move controller;
    PlayerController platformController;
    float attackReadyAt;

    void Awake()
    {
        controller = GetComponent<move>();
        platformController = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (!(Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0)) || Time.time < attackReadyAt) return;
        attackReadyAt = Time.time + attackCooldown;
        if (platformController != null) platformController.Attack();
        else if (controller != null) controller.PlayActionAnimation("attack", 0.34f);
        if (Level1Audio.Instance != null) Level1Audio.Instance.PlaySwordAttack();
        if (boss == null) boss = FindObjectOfType<IronGaolerBoss>();
        if (boss == null || !boss.IsActive || boss.IsDefeated) return;

        float horizontalDistance = Mathf.Abs(boss.transform.position.x - transform.position.x);
        float verticalDistance = Mathf.Abs(boss.transform.position.y - transform.position.y);
        if (horizontalDistance <= attackRange && verticalDistance <= 1.8f)
        {
            if (boss.TakeHit(Mathf.RoundToInt(attackDamage)))
            {
                if (Level1Audio.Instance != null) Level1Audio.Instance.PlayImpact();
            }
        }
    }
}
