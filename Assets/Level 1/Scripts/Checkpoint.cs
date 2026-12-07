using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public sealed class Checkpoint : MonoBehaviour
{
    public bool availableBeforeArenaGate;
    Level1Manager levelManager;

    void Awake()
    {
        levelManager = FindObjectOfType<Level1Manager>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && levelManager != null)
            levelManager.SetCheckpoint(transform, availableBeforeArenaGate);
    }
}
