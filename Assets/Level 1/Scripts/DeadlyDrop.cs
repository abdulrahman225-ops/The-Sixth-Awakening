using UnityEngine;

public class DeadlyDrop : MonoBehaviour
{
    public Level1Manager levelManager;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && levelManager != null && !levelManager.IsComplete)
            levelManager.RespawnPlayer();
    }
}
