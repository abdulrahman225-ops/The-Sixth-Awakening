using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 6 follower, Level 5 version: the Mirror Shade walks exactly where Kael walked a moment ago.
// It remembers Kael's position every 0.05 seconds and replays them after "delay" seconds,
// so standing still lets it catch up. Touching it hurts (EnemyController).
public class MirrorShade : EnemyController  // the Mirror Shade inherits from EnemyController
{
    public float delay = 1.5f;  // how many seconds behind Kael it walks
    public float minX, maxX;           //it only follows inside this part of the level
    public SpriteRenderer art;  // the shade's picture

    private PlayerController player;  // link to the player
    private SpriteRenderer playerArt;  // Kael's picture (copied by the shade)
    private Queue<Vector3> path = new Queue<Vector3>();  // Kael's recent positions, oldest first
    private float recordTimer = 0f;  // time until the next position is saved
    private Vector3 target;  // the position the shade is walking to

    void Start()  // Start runs once when the scene begins
    {
        player = FindObjectOfType<PlayerController>();  // find the player
        playerArt = player.GetComponentInChildren<SpriteRenderer>();  // find Kael's picture
        target = transform.position;  // start by standing still
    }

    void Update()  // Update runs once every frame
    {
        if (PauseResume.paused) return;  // do not move while paused
        float px = player.transform.position.x;  // Kael's x position
        if (px < minX || px > maxX)  // if Kael is outside its area
        {
            path.Clear(); //Kael left this area: forget the old path and wait
            return;  // stop here
        }

        recordTimer = recordTimer - Time.deltaTime;  // count down to the next save
        if (recordTimer <= 0)  // time to save a position
        {
            recordTimer = 0.05f;  // next save in 0.05 seconds
            path.Enqueue(player.transform.position);  // save Kael's position at the end of the list
            if (path.Count > delay / 0.05f)  // once the list holds "delay" seconds of positions
            {
                target = path.Dequeue() + new Vector3(0, 0.05f, 0);  // take the oldest position as the new target
                if (Mathf.Abs(target.x - transform.position.x) > 0.05f)  // if the target is not straight above or below
                {
                    isFacingRight = target.x > transform.position.x;  // face the way it is walking
                }
            }
        }
        transform.position = Vector3.MoveTowards(transform.position, target, maxSpeed * Time.deltaTime);  // walk towards the target
        //it looks like a dark copy of Kael
        art.sprite = playerArt.sprite;  // show Kael's current pose
        art.flipX = !isFacingRight;  // face the right way
    }
}
