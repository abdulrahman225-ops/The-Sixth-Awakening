using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Level 1: the chain winch in front of the arena. Standing next to it shows "Press E",
// and pulling it opens the arena gate so Kael can face the Iron Gaoler.
public class PrisonWinch : MonoBehaviour  // the winch script
{
    public PrisonGateController routeGate;   //the arena gate
    public Transform player;  // the player
    public float interactionDistance = 1.6f;  // how close Kael must stand to use it
    public KeyCode useKey = KeyCode.E;  // the key that pulls it (E)
    public AudioClip pullSound;  // sound when it is pulled
    public string newObjective = "The arena gate is open. Face the Iron Gaoler.";  // objective shown after pulling it
    public bool used = false;  // true once it has been pulled

    void Update()  // Update runs once every frame
    {
        if (used || PauseResume.paused) return;  // do nothing once used or while paused
        if (Vector2.Distance(player.position, transform.position) > interactionDistance) return;  // do nothing if Kael is too far away

        MessageDisplay.Show("", "Press E to pull the winch", 0.2f);  // show the hint while Kael is close
        if (Input.GetKeyDown(useKey))  // E pressed
        {
            Pull();  // pull the winch
        }
    }

    public void Pull()  // pulls the winch (also used by the tests)
    {
        if (used) return;  // it can only be pulled once
        used = true;  // it is used now
        if (AudioManager.instance != null)  // if the Audio Manager exists
        {
            AudioManager.instance.PlaySingle(pullSound);  // play the pull sound
        }
        routeGate.OpenGate();  // open the arena gate
        MessageDisplay.Show("", "The chain groans. The arena gate is opening.", 3f);  // tell the player
        FindObjectOfType<LevelManager>().SetObjective(newObjective);  // new objective
    }
}
