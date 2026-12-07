using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Shows a line of story text once when the player walks into this area.
// Level 2 uses it for Kael's opening thought and for Mira's Memory Echo, which then vanishes into sparks.
public class StoryTrigger : MonoBehaviour  // the story trigger script
{
    public string speaker = "KAEL";  // who says the line
    public string message = "";  // the line itself
    public float showTime = 4f;  // how long the line stays on screen
    public string newObjective = "";       //optional: changes the objective text
    public GameObject vanishObject;        //optional: e.g. Mira's echo, hidden after the line
    public ParticleSystem sparks;          //optional: Lab 4 particle effect played as it vanishes
    public float vanishDelay = 2.5f;  // seconds before the object vanishes
    public AudioClip sound;  // optional sound

    private bool used = false;  // stops it playing twice

    void OnTriggerEnter2D(Collider2D other)  // called when something enters the trigger
    {
        if (other.tag == "Player" && !used)  // the player, and not used yet
        {
            used = true;  // it is used now
            if (message != "")  // if a line was set
            {
                MessageDisplay.Show(speaker, message, showTime);  // show it
            }
            if (newObjective != "")  // if a new objective was set
            {
                FindObjectOfType<LevelManager>().SetObjective(newObjective);  // show it on the HUD
            }
            if (AudioManager.instance != null)  // if the Audio Manager exists
            {
                AudioManager.instance.PlaySingle(sound);  // play the sound
            }
            if (vanishObject != null)  // if something should vanish
            {
                Invoke("Vanish", vanishDelay);  // hide it after the delay
            }
        }
    }

    void Vanish()  // hides the chosen object with sparks
    {
        if (sparks != null)  // if sparks were set
        {
            sparks.transform.position = vanishObject.transform.position + new Vector3(0, 0.9f, 0);  // put them on the object
            sparks.Play();  // play the sparks
        }
        vanishObject.SetActive(false);  // hide the object
    }
}
