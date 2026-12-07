using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Level 1: a prison gate that opens frame by frame, then lets Kael through.
// The cell gate opens by itself a few seconds after the level starts, the arena gate opens
// with the winch (PrisonWinch) and the exit gate opens when the Iron Gaoler falls.
public class PrisonGateController : MonoBehaviour  // the prison gate script, on each gate
{
    public SpriteRenderer gateRenderer;  // draws the gate's picture
    public Sprite[] openingFrames;         //closed first, fully open last
    public Collider2D blockingCollider;    //stops Kael until the gate is open
    public bool startsOpen = false;  // true if the gate is open from the start
    public float openingDelay = 0.35f;     //a short pause before it moves, so it feels heavy
    public float frameDelay = 0.32f;  // seconds between opening frames
    public float openOnStartAfter = -1f;   //the cell gate opens by itself after this many seconds (-1 = never)
    public string openMessage = "";        //optional line shown when it starts to open
    public string openObjective = "";      //optional new objective
    public AudioClip openSound;  // sound when the gate starts to move

    public bool isOpen = false;            //true once the gate no longer blocks the way
    private bool opening = false;  // true once the gate has started opening

    void Start()  // Start runs once when the scene begins
    {
        opening = startsOpen;  // already opening if it starts open
        isOpen = startsOpen;  // already open if it starts open
        if (openingFrames.Length > 0)  // if opening frames were set
        {
            gateRenderer.sprite = openingFrames[startsOpen ? openingFrames.Length - 1 : 0];  // show the open or closed frame
        }
        blockingCollider.enabled = !startsOpen;  // block the way only if closed
        if (openOnStartAfter >= 0 && !startsOpen)  // if this gate opens by itself
        {
            Invoke("OpenGate", openOnStartAfter);  // open it after the set time
        }
    }

    public void OpenGate()  // starts opening the gate (called by the winch, the boss or the timer)
    {
        if (opening) return;  // do nothing if it is already opening
        opening = true;  // it is opening now
        StartCoroutine(Opening());  // run the opening step by step
    }

    IEnumerator Opening()  // a coroutine: it can wait between steps
    {
        yield return new WaitForSeconds(openingDelay);  // wait the short heavy pause
        if (openMessage != "")  // if a message was set
        {
            MessageDisplay.Show("", openMessage, 3f);  // show it
        }
        if (openObjective != "")  // if a new objective was set
        {
            FindObjectOfType<LevelManager>().SetObjective(openObjective);  // show it on the HUD
        }
        if (AudioManager.instance != null)  // if the Audio Manager exists
        {
            AudioManager.instance.PlaySingle(openSound);  // play the gate sound
        }
        //show the opening frames one after another
        for (int i = 1; i < openingFrames.Length; i++)  // go through the frames after the closed one
        {
            gateRenderer.sprite = openingFrames[i];  // show this frame
            yield return new WaitForSeconds(frameDelay);  // wait before the next frame
        }
        blockingCollider.enabled = false;  // the way is clear
        isOpen = true;  // the gate is now open
    }
}
