using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Level 2: the Red Huntress appears on a far rooftop (spawned by the Level Manager, Lab 6),
// looks back at Kael, then runs away and disappears. She cannot be fought here.
public class HuntressSighting : MonoBehaviour  // the Huntress sighting script
{
    public float runSpeed = 6f;  // how fast she runs away
    public float waitTime = 1.2f;  // how long she watches Kael before running
    public float runTime = 2f;  // how long she takes to fade out
    private Animator anim;  // plays her animations
    private SpriteRenderer sprite;  // her picture
    private float timer = 0f;  // time since she appeared

    void Start()  // Start runs once when she appears
    {
        anim = GetComponentInChildren<Animator>();  // find her Animator
        sprite = GetComponentInChildren<SpriteRenderer>();  // find her Sprite Renderer
        sprite.flipX = true;      //she faces Kael first
        anim.Play("idle");  // stand and watch
    }

    void Update()  // Update runs once every frame
    {
        timer = timer + Time.deltaTime;  // count the time
        if (timer > waitTime)  // after the waiting time
        {
            if (sprite.flipX)  // if she still faces Kael
            {
                sprite.flipX = false;   //turn and run
                anim.Play("run");  // play the run animation
            }
            transform.position = transform.position + new Vector3(runSpeed * Time.deltaTime, 0, 0);  // run to the right
            float fade = 1 - (timer - waitTime) / runTime;  // fade from 1 to 0 while running
            sprite.color = new Color(1, 1, 1, fade);  // make her see-through
            if (fade <= 0)  // when she has faded out
            {
                Destroy(gameObject);  // remove her
            }
        }
    }
}
