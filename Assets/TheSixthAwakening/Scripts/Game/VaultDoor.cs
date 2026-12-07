using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Level 3: the central vault stays sealed until every Memory Record in the archive has been collected.
public class VaultDoor : MonoBehaviour  // the vault door script (also used for Level 5's mirror seal)
{
    public int recordsNeeded = 4;  // how many records open the door
    public int recordsFound = 0;  // how many records have been found
    public Collider2D blocker;          //solid wall that stops the player
    public SpriteRenderer art;  // the door's picture
    public AudioClip openSound;  // sound when the door opens

    //the words change per level (Level 3: Memory Records and the vault, Level 5: Truth Shards and the mirror seal)
    public string findText = "Find the Memory Records in the archive";  // objective text before all are found
    public string sealName = "The vault";  // the door's name in messages
    public string openMessage = "The central vault opens.";  // message when it opens
    public string openObjective = "Enter the central vault and face the Collector.";  // objective after it opens
    public string foundName = "Memory Records found";  // name of the collected items in messages

    void Start()  // Start runs once when the scene begins
    {
        UpdateObjective();  // show the starting objective
    }

    public void RecordFound()  // called by each record when it is picked up
    {
        recordsFound++;  // one more found
        UpdateObjective();  // show the new count
        if (recordsFound >= recordsNeeded)  // if all are found
        {
            blocker.enabled = false;  // the way is clear
            foreach (SpriteRenderer part in GetComponentsInChildren<SpriteRenderer>())  // go through every picture of the door
            {
                part.color = new Color(part.color.r, part.color.g, part.color.b, 0.12f); //the seal fades away
            }
            if (AudioManager.instance != null)  // if the Audio Manager exists
            {
                AudioManager.instance.PlaySingle(openSound);  // play the opening sound
            }
            MessageDisplay.Show("", openMessage, 3f);  // tell the player
        }
    }

    void UpdateObjective()  // writes the objective with the current count
    {
        LevelManager manager = FindObjectOfType<LevelManager>();  // find the Level Manager
        if (recordsFound < recordsNeeded)  // if records are still missing
        {
            manager.SetObjective(findText + " (" + recordsFound + " / " + recordsNeeded + "). " + sealName + " opens when all are found.");  // show how many are found
        }
        else  // otherwise
        {
            manager.SetObjective(openObjective);  // show the next objective
        }
    }

    void OnCollisionEnter2D(Collision2D collision)  // called when something bumps into the door
    {
        if (collision.gameObject.tag == "Player" && recordsFound < recordsNeeded)  // the player, and the door is still sealed
        {
            MessageDisplay.Show("", sealName + " is sealed. " + foundName + ": " + recordsFound + " / " + recordsNeeded, 2.5f);  // tell him how many he still needs
        }
    }
}
