using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Level 5: a reflected platform that is only sometimes real.
// Solid -> flickers as a warning -> vanishes (Kael falls through) -> comes back.
public class PhantomPlatform : MonoBehaviour  // the phantom platform script
{
    public float solidTime = 3f;  // seconds the platform stays solid
    public float warningTime = 1f;  // seconds it flickers before vanishing
    public float goneTime = 2f;  // seconds it stays gone
    public float startDelay = 0f;     //so neighbouring platforms do not vanish together

    private Collider2D platformCollider;  // the platform's collider (switched off when it vanishes)
    private SpriteRenderer[] parts;  // every picture of the platform
    private int state = 0;            // 0 = solid, 1 = warning, 2 = gone
    private float timer;  // time left in the current state

    void Start()  // Start runs once when the scene begins
    {
        platformCollider = GetComponent<Collider2D>();  // find the collider
        parts = GetComponentsInChildren<SpriteRenderer>();  // find all the pictures
        timer = solidTime + startDelay;  // first solid time, plus the start delay
    }

    void Update()  // Update runs once every frame
    {
        if (PauseResume.paused) return;  // do nothing while paused
        timer = timer - Time.deltaTime;  // count down

        if (state == 0 && timer <= 0)  // solid and time is up
        {
            state = 1;  // start warning
            timer = warningTime;  // for the warning time
        }
        else if (state == 1)  // while warning
        {
            //flicker so the player can see it is about to vanish
            SetAlpha(Mathf.Repeat(Time.time * 8, 1) > 0.5f ? 1f : 0.3f);  // switch between full and faint 8 times a second
            if (timer <= 0)  // when the warning ends
            {
                state = 2;  // gone
                timer = goneTime;  // for the gone time
                platformCollider.enabled = false;  // Kael falls through now
                SetAlpha(0.08f);  // almost invisible
            }
        }
        else if (state == 2 && timer <= 0)  // gone and time is up
        {
            state = 0;  // solid again
            timer = solidTime;  // for the solid time
            platformCollider.enabled = true;  // Kael can stand on it again
            SetAlpha(1f);  // fully visible
        }
    }

    void SetAlpha(float alpha)  // sets how see-through every picture is
    {
        foreach (SpriteRenderer part in parts)  // go through every picture
        {
            part.color = new Color(part.color.r, part.color.g, part.color.b, alpha);  // keep its colour, change only the alpha
        }
    }

    public bool IsSolid()  // tells other scripts (and tests) if the platform is solid
    {
        return platformCollider.enabled;  // solid when the collider is on
    }
}
