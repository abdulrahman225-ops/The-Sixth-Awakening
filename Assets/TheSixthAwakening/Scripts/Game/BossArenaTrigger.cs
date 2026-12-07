using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Starts the boss fight when the player steps into the arena and closes the arena walls.
// After a respawn the boss is reset, so walking back in starts the fight again.
public class BossArenaTrigger : MonoBehaviour  // the arena trigger script, attached to the invisible box at the arena entrance
{
    public BossController boss;  // the boss that this arena belongs to
    public GameObject arenaWalls;     //invisible walls that keep the fight inside the arena
    public string fightObjective = "";  // objective text shown while the fight is on

    void Start()  // Start runs once when the scene begins
    {
        arenaWalls.SetActive(false);  // the arena walls are open at the start
    }

    void OnTriggerStay2D(Collider2D other)  // called every physics step while something stands inside the trigger
    {
        if (other.tag == "Player" && !boss.active && !boss.defeated)  // only the player starts the fight, and only if the boss is not already fighting or beaten
        {
            boss.StartFight();  // wake the boss up
            arenaWalls.SetActive(true);  // close the arena walls behind the player
            FindObjectOfType<LevelManager>().SetObjective(fightObjective);  // show the fight objective on the HUD
        }
    }

    void Update()  // Update runs once every frame
    {
        //open the walls again when the boss is beaten or the player has respawned outside
        if (arenaWalls.activeSelf && !boss.active)  // if the walls are closed but the boss is no longer fighting
        {
            arenaWalls.SetActive(false);  // open the walls again
        }
    }
}
