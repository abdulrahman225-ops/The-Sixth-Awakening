using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes
using UnityEngine.UI;  // gives access to UI classes (Image, Text, Button)

// Level 5: for a moment the mirror world is replaced by the real throne room, where Kael is chained.
// Lives on the HUD canvas. Truth Shards and the Mirror Knight call TruthFlash.Play().
public class TruthFlash : MonoBehaviour  // the truth flash script, on the HUD canvas
{
    public Image picture;            //full-screen image of the real throne room
    public float showTime = 1.4f;  // how long the flash lasts
    public AudioClip flashSound;  // sound of the flash

    public static TruthFlash instance;  // a shared link so Play can be called from any script
    private float timer = 0f;  // time left in the flash

    void Awake()  // Awake runs before Start
    {
        instance = this;  // this is the shared truth flash
        picture.color = new Color(1, 1, 1, 0);  // start fully see-through
    }

    public static void Play()  // starts the flash (call it from any script)
    {
        if (instance == null) return;  // do nothing if there is no truth flash in the scene
        instance.timer = instance.showTime;  // start the timer
        if (AudioManager.instance != null)  // if the Audio Manager exists
        {
            AudioManager.instance.PlaySingle(instance.flashSound);  // play the flash sound
        }
    }

    void Update()  // Update runs once every frame
    {
        if (timer > 0)  // while the flash is running
        {
            timer = timer - Time.deltaTime;  // count down
            //fade in quickly, hold, then fade out
            float t = timer / showTime;  // how far through the flash we are (1 at the start, 0 at the end)
            float alpha = t > 0.8f ? (1 - t) * 5 : Mathf.Min(1, t * 2.5f);  // fade in during the first fifth, then fade out
            picture.color = new Color(1, 1, 1, alpha * 0.85f);  // apply the see-through value
        }
        else  // otherwise
        {
            picture.color = new Color(1, 1, 1, 0);  // keep the picture hidden
        }
    }

    public bool IsShowing()  // tells the tests if the flash is showing
    {
        return timer > 0;  // showing while time is left
    }
}
