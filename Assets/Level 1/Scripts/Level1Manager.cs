using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class Level1Manager : MonoBehaviour
{
    const float StartingCellDelay = 3f;

    public Transform player;
    public IronGaolerBoss boss;
    public PrisonGateController startingCellGate;
    public PrisonGateController routeGate;
    public PrisonGateController exitGate;
    public Level1Audio levelAudio;
    public Level1Canvas hud;
    public GameObject currentCheckpoint;
    public Vector2 checkpoint = new Vector2(-9f, -1.4f);
    public float fallY = -5.3f;
    public bool BossIsDefeated { get; private set; }
    public bool WinchWasUsed { get; private set; }
    public bool RouteIsOpen => routeGate == null || WinchWasUsed;
    bool complete;
    bool bossFightStarted;
    string objective = "REACH THE ARENA";
    string message = "";
    bool typeMessage;
    float messageUntil;
    string prompt, combatCue;
    float promptUntil, cueUntil;
    float canContinueAt;
    public bool IsComplete => complete;

    void Start()
    {
        ShowMessage("Kael wakes in a ruined cell. Find a way out.", StartingCellDelay);
        if (startingCellGate != null)
        {
            objective = "ESCAPE THE CELL";
            StartCoroutine(OpenStartingCell());
        }
        else objective = RouteIsOpen ? "REACH THE ARENA" : "FIND THE ARENA WINCH";
    }

    IEnumerator OpenStartingCell()
    {
        // Let the player read the situation before the old mechanism begins to move.
        yield return new WaitForSeconds(StartingCellDelay);
        ShowMessage("The lock gives way.", 3.2f);
        startingCellGate.OpenGate();
        yield return new WaitUntil(() => !startingCellGate.blockingCollider.enabled);
        objective = RouteIsOpen ? "REACH THE ARENA" : "FIND THE ARENA WINCH";
    }

    void Update()
    {
        if (complete)
        {
            if (Time.time >= canContinueAt && Input.GetKeyDown(KeyCode.Return))
            {
                int index = SceneManager.GetActiveScene().buildIndex;
                SceneManager.LoadScene(index + 1 < SceneManager.sceneCountInBuildSettings ? index + 1 : index);
            }
            return;
        }
        if (player == null) return;
        var health = player.GetComponent<PlayerStats>();
        if (player.position.y < fallY || (health != null && health.IsDead)) RespawnPlayer();
    }

    public void SetCheckpoint(Transform marker, bool availableBeforeArenaGate = false)
    {
        if (marker == null || (!availableBeforeArenaGate && !RouteIsOpen)) return;
        if (currentCheckpoint != null && marker.position.x <= checkpoint.x) return;
        currentCheckpoint = marker.gameObject;
        checkpoint = new Vector2(marker.position.x, marker.position.y + .06f);
        var health = player != null ? player.GetComponent<PlayerStats>() : null;
        bool healed = health != null && health.Heal(health.maximumHealth);
        ShowPrompt(healed ? "Checkpoint reached. Health restored." : "Checkpoint reached.", 3f);

    }

    public void RespawnPlayer()
    {
        if (player == null) return;
        var body = player.GetComponent<Rigidbody2D>();
        if (body != null) { body.velocity = Vector2.zero; body.angularVelocity = 0f; }
        player.position = checkpoint;
        if (body != null) body.position = checkpoint;
        var levelCamera = Camera.main != null ? Camera.main.GetComponent<LevelCameraFollow>() : null;
        if (levelCamera != null) levelCamera.SnapToTarget();
        var defense = player.GetComponent<PlayerDefense>();
        if (defense != null) defense.ResetForRespawn();
        var platformController = player.GetComponent<PlayerController>();
        if (platformController != null) platformController.ResetForRespawn();
        if (bossFightStarted && !BossIsDefeated)
        {
            bossFightStarted = false;
            if (boss != null) boss.ResetEncounter();
            if (levelAudio != null) levelAudio.EndBossMusic();
        }
        cueUntil = promptUntil = 0f;
        objective = BossIsDefeated ? "REACH THE EXIT" : RouteIsOpen ? "REACH THE ARENA" : "FIND THE ARENA WINCH";
        ShowMessage(currentCheckpoint != null ? "Back at the last checkpoint." : "Back at the prison cell.", 3f);
        var health = player.GetComponent<PlayerStats>();
        if (health != null) health.ResetHealth();

    }

    public void BeginBossFight()
    {
        if (!RouteIsOpen || BossIsDefeated || bossFightStarted) return;
        bossFightStarted = true;
        objective = "DEFEAT THE IRON GAOLER";
        ShowMessage("IRON GAOLER: Mira is dead. Accept your sentence.", 5f, typeLine: true);
        if (levelAudio != null) levelAudio.BeginBossMusic();
    }

    public void WinchOpenedRoute()
    {
        WinchWasUsed = true;
        objective = "ENTER THE ARENA";
        ShowMessage("The arena gate is opening.", 4f);
        promptUntil = 0f;
    }

    public void BossDefeated()
    {
        if (BossIsDefeated) return;
        BossIsDefeated = true;
        objective = "REACH THE EXIT";
        if (exitGate != null) exitGate.OpenGate();
        cueUntil = 0f;
        if (levelAudio != null) levelAudio.EndBossMusic();
        ShowMessage("The Iron Gaoler falls. The exit is opening.", 4f);
    }

    public void ReachExit()
    {
        if (complete) return;
        if (!BossIsDefeated)
        {
            ShowMessage("The prison exit is locked. Defeat the Iron Gaoler first.", 1.5f);
            return;
        }
        complete = true;
        canContinueAt = Time.time + 7f;
        objective = "LEVEL 1 COMPLETE";
        ShowMessage("For an instant, Kael sees a chain on his wrist. Then it vanishes.", 7f);
        if (levelAudio != null) levelAudio.PlayLevelTransition();

        var body = player != null ? player.GetComponent<Rigidbody2D>() : null;
        if (body != null) body.velocity = Vector2.zero;
        var combat = player.GetComponent<PlayerCombat>();
        if (combat != null) combat.enabled = false;
        var defense = player.GetComponent<PlayerDefense>();
        if (defense != null) defense.enabled = false;
        var playerMovement = player.GetComponent<PlayerController>();
        if (playerMovement != null) playerMovement.enabled = false;
    }

    public void ShowMessage(string text, float duration, bool typeLine = false)
    {
        message = text;
        messageUntil = Time.time + duration;
        typeMessage = typeLine;
    }

    void LateUpdate()
    {
        if (hud == null) return;
        hud.objective.text = objective;
        bool nextScene = SceneManager.GetActiveScene().buildIndex + 1 < SceneManager.sceneCountInBuildSettings;
        string line = Time.time < messageUntil ? message : complete
            ? (nextScene ? "Press Enter to continue." : "Press Enter to replay Level 1.") : "";
        string hint = Time.time < promptUntil ? prompt : Time.time < cueUntil ? combatCue : "";
        hud.ShowMessage(line, Time.time < messageUntil && typeMessage);
        hud.prompt.text = hint;
        hud.prompt.transform.parent.gameObject.SetActive(hint.Length > 0);
        bool fighting = boss != null && boss.IsActive && !boss.IsDefeated;
        hud.bossHealth.transform.parent.gameObject.SetActive(fighting);
        if (fighting) hud.UpdateHealth(boss.GetComponent<SixthAwakening.HealthComponent>(), hud.bossBar, hud.bossHealth, "IRON GAOLER");
    }

    public void ShowPrompt(string text, float duration) { prompt = text; promptUntil = Time.time + duration; }
    public void ShowCombatCue(string text, float duration) { combatCue = text; cueUntil = Time.time + duration; }
}
