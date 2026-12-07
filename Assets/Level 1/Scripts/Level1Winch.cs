using UnityEngine;

/// <summary>Shows the nearby E prompt and opens the route gate when Kael uses the winch.</summary>
public sealed class Level1Winch : MonoBehaviour
{
    public Level1Manager manager;
    public PrisonGateController routeGate;
    public Level1Audio levelAudio;
    public Transform player;
    public float interactionDistance = 1.6f;
    bool used;
    bool playerNearby;

    void Update()
    {
        if (used || player == null) return;
        playerNearby = Vector2.Distance(player.position, transform.position) <= interactionDistance;
        if (!playerNearby) return;
        if (manager != null) manager.ShowPrompt("Press E to pull the winch", 0.15f);
        if (Input.GetKeyDown(KeyCode.E)) PullWinch();
    }

    public void PullWinch()
    {
        if (used || player == null || Vector2.Distance(player.position, transform.position) > interactionDistance) return;
        used = true;
        if (levelAudio != null) levelAudio.PlayWinch();
        if (routeGate != null) routeGate.OpenGate();
        if (manager != null) manager.WinchOpenedRoute();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, .68f, .25f, .7f);
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}
