using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 5: falling into the gap below the rooftops (or the archive abyss) sends the player back to the checkpoint.
public class DeadlyDrop : MonoBehaviour  // the deadly drop script, attached to the invisible zone below the level
{
    public int fallDamage = 25;  // health lost by a fall

    //function that executes upon trigger (when something falls into the drop zone)
    void OnTriggerEnter2D(Collider2D other)  // called when something falls into the zone
    {
        if (other.tag == "Player")  // only the player
        {
            PlayerStats stats = other.GetComponent<PlayerStats>();  // the player's health script
            if (stats.health > fallDamage)  // if he has more health than the fall costs
            {
                stats.health = stats.health - fallDamage; //a fall hurts but does not cost a life
                stats.UpdateUI();  // show the new health
                FindObjectOfType<LevelManager>().RespawnPlayer();  // put him back at the checkpoint
            }
            else  // otherwise
            {
                stats.LoseLife(); //too weak to survive the fall
            }
        }
    }
}
