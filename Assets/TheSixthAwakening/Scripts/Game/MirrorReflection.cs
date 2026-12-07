using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Level 5: Kael's reflection walks with him inside the mirror wall, copying his sprite every frame.
// When Kael passes stopX the reflection stops, turns to face him and fades away: one of the mirrors is lying.
public class MirrorReflection : MonoBehaviour  // the mirror reflection script
{
    public SpriteRenderer source;     //Kael's sprite
    public float stopX = 16f;  // where the reflection stops following
    public float fadeTime = 1f;  // how long the fade-out takes
    public bool stopped = false;  // true once the reflection has stopped

    private SpriteRenderer mine;  // the reflection's own picture
    private float timer = 0f;  // time left before it disappears

    void Start()  // Start runs once when the scene begins
    {
        mine = GetComponent<SpriteRenderer>();  // find this object's Sprite Renderer
    }

    void LateUpdate()  // LateUpdate runs after Kael has moved this frame
    {
        if (!stopped)  // while it is still copying Kael
        {
            mine.sprite = source.sprite;  // same picture as Kael
            mine.flipX = source.flipX;  // same facing as Kael
            transform.position = new Vector3(source.transform.position.x, transform.position.y, 0);  // same x position as Kael, inside the mirror
            if (source.transform.position.x > stopX)  // Kael has gone past the stop point
            {
                stopped = true;  // stop copying
                mine.flipX = true;     //it turns back to look at Kael
                timer = 2f + fadeTime;  // wait 2 seconds, then fade
                MessageDisplay.Show("KAEL", "My reflection... stopped. It is watching me.", 3f);  // Kael notices it
            }
        }
        else if (timer > 0)  // after it stopped, while time is left
        {
            timer = timer - Time.deltaTime;  // count down
            float alpha = Mathf.Clamp01(timer / fadeTime);  // fade value from 1 to 0
            mine.color = new Color(mine.color.r, mine.color.g, mine.color.b, 0.55f * alpha);  // make it more see-through
            if (timer <= 0)  // when time is up
            {
                gameObject.SetActive(false);  // remove the reflection
            }
        }
    }
}
