using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 5: when the player touches the checkpoint it becomes the Level Manager's current checkpoint.
// Uses the same awakening-sign art as the checkpoints in Levels 4 and 6.
public class Checkpoint : MonoBehaviour  // the checkpoint script, attached to each checkpoint sign
{
    public SpriteRenderer sign;  // the sign's picture, tinted when the checkpoint is reached
    public Color activeColor = new Color(0.6f, 1f, 0.9f);  // the colour the sign turns once it is active

    void OnTriggerEnter2D(Collider2D other)  // called when something enters the checkpoint's trigger collider
    {
        if (other.tag == "Player")  // only the player can activate a checkpoint
        //if the collider of the Player touches the checkpoint's circle collider
        {
            FindObjectOfType<LevelManager>().SetCheckpoint(this.gameObject);  // save this checkpoint in the Level Manager
            //go to the Level Manager and make this the new checkpoint
            if (sign != null)  // if the sign picture was set
            {
                sign.color = activeColor;  // light up the sign
            }
        }
    }
}
