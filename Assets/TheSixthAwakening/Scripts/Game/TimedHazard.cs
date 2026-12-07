using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// A hazard that warns, fires, then rests: the fire vents in Level 2 and the resonance barriers in Level 3.
// Fire vents (from the report): glow and hiss 0.7 s before firing, burn for 1.5 s, then pause for about 3 s.
public class TimedHazard : MonoBehaviour  // the timed hazard script
{
    public float warningTime = 0.7f;  // seconds of warning glow
    public float activeTime = 1.5f;  // seconds the hazard hurts
    public float restTime = 3f;  // seconds of rest
    public float startDelay = 0f;        //so neighbouring vents do not all fire together
    public int damage = 15;  // health lost while touching it when active

    public SpriteRenderer glow;          //shown during the warning
    public GameObject blast;             //flames or pulse shown while active
    public AudioClip warningSound;  // sound of the warning
    public AudioClip activeSound;  // sound when it fires

    private float timer;  // time left in the current state
    private int state = 0;               //0 = resting, 1 = warning, 2 = active
    public bool IsActive { get { return state == 2; } }  // true while the hazard hurts (used by the tests)

    void Start()  // Start runs once when the scene begins
    {
        timer = restTime + startDelay;  // first rest, plus the start delay
        glow.enabled = false;  // no glow at first
        blast.SetActive(false);  // no flames at first
    }

    void Update()  // Update runs once every frame
    {
        timer = timer - Time.deltaTime;  // count down
        if (timer > 0) return;  // wait until the time is up

        if (state == 0)  // resting -> warning
        {
            state = 1;  // warning state
            timer = warningTime;  // for the warning time
            glow.enabled = true;  // show the glow
            PlayIfClose(warningSound);  // play the warning sound if Kael is near
        }
        else if (state == 1)  // warning -> active
        {
            state = 2;  // active state
            timer = activeTime;  // for the active time
            glow.enabled = false;  // hide the glow
            blast.SetActive(true);  // show the flames
            PlayIfClose(activeSound);  // play the fire sound if Kael is near
        }
        else  // active -> resting
        {
            state = 0;  // resting state
            timer = restTime;  // for the rest time
            blast.SetActive(false);  // hide the flames
        }
    }

    void PlayIfClose(AudioClip clip)  // plays a sound only when Kael is close
    {
        //only play the sound when the player is near, so far-away vents stay quiet
        GameObject player = GameObject.FindGameObjectWithTag("Player");  // find the player
        if (player != null && Mathf.Abs(player.transform.position.x - transform.position.x) < 12 && AudioManager.instance != null)  // the player exists, is within 12 units, and the Audio Manager exists
        {
            AudioManager.instance.PlaySingle(clip);  // play the sound
        }
    }

    void OnTriggerStay2D(Collider2D other)  // called every physics step while something is inside the trigger
    {
        if (other.tag == "Player" && state == 2)  // the player is inside while the hazard is active
        {
            other.GetComponent<PlayerStats>().TakeDamage(damage, transform.position);  // hurt him and knock him away
        }
    }
}
