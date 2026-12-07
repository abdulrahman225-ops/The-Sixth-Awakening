using UnityEngine;

public sealed class Level1Trigger : MonoBehaviour
{
    Level1Manager manager;
    void Awake() { manager = FindObjectOfType<Level1Manager>(); }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || manager == null) return;
        manager.ReachExit();
    }
}
