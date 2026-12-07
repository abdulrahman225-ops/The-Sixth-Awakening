using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[RequireComponent(typeof(SpriteRenderer))]
public sealed class PlayerStats : MonoBehaviour
{
    [Min(1)] public int maximumHealth = 100;
    [Min(0f)] public float immunityDuration = 1.5f;
    [FormerlySerializedAs("flickerInterval")]
    [Min(.05f)] public float flickerDuration = .1f;
    public Image healthBar;
    public Text healthText;

    public int Health { get; private set; }
    public bool IsDead => Health == 0;

    SpriteRenderer spriteRenderer;
    bool isImmune;
    float immunityTime;
    float flickerTime;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        ResetHealth();
    }

    void Update()
    {
        if (!isImmune) return;

        immunityTime += Time.deltaTime;
        if (immunityTime >= immunityDuration)
        {
            StopFlicker();
            return;
        }

        SpriteFlicker();
    }

    void SpriteFlicker()
    {
        flickerTime += Time.deltaTime;
        if (flickerTime >= flickerDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            flickerTime = 0f;
        }
    }

    public bool TakeDamage(int damage)
    {
        if (damage <= 0 || IsDead || isImmune) return false;

        Health = Mathf.Max(0, Health - damage);
        UpdateHealthBar();
        if (!IsDead && immunityDuration > 0f)
        {
            isImmune = true;
            immunityTime = 0f;
            flickerTime = 0f;
            spriteRenderer.enabled = false;
        }
        return true;
    }

    public bool Heal(int amount)
    {
        if (amount <= 0 || IsDead || Health == maximumHealth) return false;

        Health += Mathf.Min(amount, maximumHealth - Health);
        UpdateHealthBar();
        return true;
    }

    public void ResetHealth()
    {
        Health = maximumHealth;
        StopFlicker();
        UpdateHealthBar();
    }

    void OnDisable()
    {
        if (isImmune) StopFlicker();
    }

    void StopFlicker()
    {
        isImmune = false;
        spriteRenderer.enabled = true;
    }

    void UpdateHealthBar()
    {
        if (healthBar != null) healthBar.fillAmount = (float)Health / maximumHealth;
        if (healthText != null) healthText.text = "KAEL  " + Health + " / " + maximumHealth;
    }
}
