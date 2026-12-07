using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 6 (spawn at a point): when the player runs through this trigger, the Level Manager spawns its prefab once.
// Level 2 uses it to make the Red Huntress appear on a far rooftop and run away.
public class SpawnPoint : MonoBehaviour  // the spawn point script
{
    private bool used = false;  // stops it spawning twice
    public string message = "";  // optional line Kael says

    void OnTriggerEnter2D(Collider2D other)  // called when something enters the trigger
    {
        if (other.tag == "Player" && !used)  // the player, and not used yet
        {
            used = true;  // it is used now
            FindObjectOfType<LevelManager>().spawnEnemy = true;  // ask the Level Manager to spawn its prefab
            if (message != "")  // if a line was set
            {
                MessageDisplay.Show("KAEL", message, 3f);  // show it
            }
        }
    }
}
