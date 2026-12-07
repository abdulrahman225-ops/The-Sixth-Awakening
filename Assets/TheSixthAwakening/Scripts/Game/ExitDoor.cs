using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// The way out of the level. The Level Manager only switches it on when the level's goal is complete,
// so the player cannot skip the boss. Walking into it loads the next level.
public class ExitDoor : MonoBehaviour  // the exit door script
{
    public AudioClip transitionSound;  // sound played when leaving the level
    private bool used = false;  // stops the next level loading twice

    void OnTriggerEnter2D(Collider2D other)  // called when something enters the door's trigger
    {
        if (other.tag == "Player" && !used && FindObjectOfType<LevelManager>().levelComplete)  // the player walks in, the door was not used yet, and the level's goal is done
        {
            used = true;  // the door is used
            if (AudioManager.instance != null)  // if the Audio Manager exists
            {
                AudioManager.instance.PlaySingle(transitionSound);  // play the transition sound
            }
            NavigationController.LoadNextLevel();  // load the next level in the game order
        }
    }
}
