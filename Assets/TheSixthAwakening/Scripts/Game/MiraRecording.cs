using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Level 3: the last Memory Record. Picking it up plays Mira's recording as subtitles,
// then the archive exit opens to Level 4.
public class MiraRecording : MonoBehaviour  // the Mira recording script, on the last Memory Record
{
    public string[] lines =  // the recording's lines, shown one after another
    {
        "Kael... if this reaches you, I made it out of the throne room.",  // first line
        "What you remember is not what happened. Veyr is feeding you a dream.",  // second line
        "I am alive. Wake up, Kael. Come back to me."  // third line
    };
    public float secondsPerLine = 4f;  // how long each line stays on screen
    public AudioClip recordingSound;  // sound when the recording starts

    private int index = 0;  // which line is next
    private bool playing = false;  // true once the recording has started

    void OnTriggerEnter2D(Collider2D other)  // called when something enters the record's trigger
    {
        if (other.tag == "Player" && !playing)  // the player picks it up and it has not played yet
        {
            playing = true;  // it is playing now
            other.GetComponent<PlayerStats>().CollectCoin(10);  // the record is worth 10 memory points
            foreach (SpriteRenderer part in GetComponentsInChildren<SpriteRenderer>())  // go through every picture of the record
            {
                part.enabled = false; //the record has been picked up
            }
            if (AudioManager.instance != null)  // if the Audio Manager exists
            {
                AudioManager.instance.PlaySingle(recordingSound);  // play the recording sound
            }
            FindObjectOfType<LevelManager>().SetObjective("Listen to Mira's recording.");  // new objective
            ShowNextLine();  // show the first line
        }
    }

    void ShowNextLine()  // shows the next line, or opens the exit when all lines are done
    {
        if (index < lines.Length)  // if lines are left
        {
            MessageDisplay.Show("MIRA (RECORDING)", lines[index], secondsPerLine);  // show this line
            index++;  // move to the next line
            Invoke("ShowNextLine", secondsPerLine);  // call this again when the line has had its time
        }
        else  // all lines have been shown
        {
            LevelManager manager = FindObjectOfType<LevelManager>();  // find the Level Manager
            manager.OpenExit();  // the level's goal is done
            manager.SetObjective("Mira is alive? The archive exit is open - go to the warm doorway.");  // new objective
            gameObject.SetActive(false);  // remove the record
        }
    }
}
