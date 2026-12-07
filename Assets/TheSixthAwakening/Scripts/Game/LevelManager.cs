using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 5 (checkpoints and respawning) and Lab 6 (spawning at a point).
// One Level Manager per level keeps the current checkpoint and opens the exit when the level is done.
public class LevelManager : MonoBehaviour  // the Level Manager script, one in every lab level
{
    public GameObject CurrentCheckpoint;   //the last checkpoint the player touched
    public GameObject player;  // the player object
    public string levelName = "Level";  // the level's name
    public string objective = "";          //shown under the health bar
    public UnityEngine.UI.Text objectiveUI;  // the objective text on the HUD

    public GameObject enemy;               //Lab 6: prefab created when the player reaches a spawn point
    public Transform spawnPosition;  // where the spawned enemy appears
    public bool spawnEnemy = false;  // set to true by the spawn point

    public GameObject exitDoor;            //opens when the level is complete
    public bool levelComplete = false;  // true once the level's goal is done

    public AudioClip levelMusic;  // the level's music
    public AudioClip bossMusic;  // the boss fight music
    public AudioClip checkpointSound;  // sound when a checkpoint is saved

    void Start()  // Start runs once when the scene begins
    {
        CurrentCheckpoint = null;  // no checkpoint reached yet
        //remember this level so Retry on the Game Over screen comes back here
        NavigationController.lastLevel = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;  // save this scene's name
        if (exitDoor != null)  // if the level has an exit door
        {
            exitDoor.SetActive(false);  // hide it until the goal is done
        }
        if (AudioManager.instance != null)  // if the Audio Manager exists
        {
            AudioManager.instance.PlayMusic(levelMusic);  // play this level's music
        }
        if (objective != "")  // if a starting objective was set
        {
            SetObjective(objective);  // show it
        }
    }

    void Update()  // Update runs once every frame
    {
        //Lab 6: the spawn point sets this to true, then the enemy appears once
        if (spawnEnemy == true)  // if the spawn point asked for an enemy
        {
            spawnEnemy = false;  // only once
            Instantiate(enemy, spawnPosition.position, Quaternion.identity);  // create the enemy at the spawn position
        }
    }

    public void SetCheckpoint(GameObject checkpoint)  // saves a checkpoint and restores Kael's health (like Levels 4 and 6)
    {
        if (CurrentCheckpoint == checkpoint) return;  // already the current checkpoint (respawning on it does not heal again)
        CurrentCheckpoint = checkpoint;  // remember it
        PlayerStats stats = player.GetComponent<PlayerStats>();  // Kael's health script
        stats.health = stats.maxHealth;  // full health again
        stats.UpdateUI();  // show the full health bar
        if (AudioManager.instance != null)  // if the Audio Manager exists
        {
            AudioManager.instance.PlaySingle(checkpointSound);  // play the checkpoint sound
        }
        MessageDisplay.Show("", "Checkpoint saved - health restored", 2f);  // tell the player
    }

    public void RespawnPlayer()  // puts the player back after a fall or a lost life
    {
        //go back to the last checkpoint (or the start of the level if none was reached)
        Vector3 position = CurrentCheckpoint != null ? CurrentCheckpoint.transform.position : startPosition;  // the checkpoint's position, or the level start
        player.transform.SetParent(null); //step off any moving platform first
        player.transform.position = position;  // move the player there
        player.GetComponent<Rigidbody2D>().velocity = Vector2.zero;  // stop any falling or running

        //put crumbling ledges back so the route can be tried again
        foreach (CrumblingLedge ledge in FindObjectsOfType<CrumblingLedge>())  // go through every crumbling ledge
        {
            ledge.ResetLedge();  // put it back
        }
        //a boss fight restarts from full health when the player respawns
        foreach (BossController boss in FindObjectsOfType<BossController>())  // go through every boss
        {
            boss.ResetBoss();  // reset it
        }
    }

    private Vector3 startPosition;  // where the player starts the level

    void Awake()  // Awake runs before Start
    {
        startPosition = player.transform.position;  // remember the player's start position
    }

    public void SetObjective(string text)  // changes the objective text
    {
        objective = text;  // remember it
        if (objectiveUI != null)  // if the HUD text exists
        {
            objectiveUI.text = text;  // show it
        }
    }

    public void StartBossMusic()  // switches to the boss music
    {
        if (AudioManager.instance != null)  // if the Audio Manager exists
        {
            AudioManager.instance.PlayMusic(bossMusic);  // play the boss music
        }
    }

    // Called by the boss (Level 2) or the Mira recording (Level 3) when the level's goal is done.
    public void OpenExit()  // opens the way out
    {
        levelComplete = true;  // the goal is done
        if (exitDoor != null)  // if there is an exit door
        {
            exitDoor.SetActive(true);  // show it
        }
        if (AudioManager.instance != null)  // if the Audio Manager exists
        {
            AudioManager.instance.PlayMusic(levelMusic);  // back to the level music
        }
    }
}
