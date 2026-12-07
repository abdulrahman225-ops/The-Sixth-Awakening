using UnityEngine;

public sealed class Level1Hazard : MonoBehaviour
{
    public int damage = 20;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        var defense = other.GetComponent<PlayerDefense>();
        if (defense != null && defense.IsDodging) return;
        var health = other.GetComponent<PlayerStats>();
        if (health != null && health.TakeDamage(damage) && Level1Audio.Instance != null)
            Level1Audio.Instance.PlayImpact();
    }
}
