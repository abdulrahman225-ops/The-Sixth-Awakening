using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 6: a hazard that follows the player. Level 3 uses it for a "stolen whisper" that drifts after Kael
// while he is inside its area of the archive. Touching it hurts.
public class FollowerEnemy : EnemyController  // the follower enemy inherits from EnemyController
{
    private PlayerController player;  // link to the player
    public float minX, maxX;   //it only follows inside this part of the level

    void Start()  // Start runs once when the scene begins
    {
        player = FindObjectOfType<PlayerController>();  // find the player
    }

    void Update()  // Update runs once every frame
    {
        if (PauseResume.paused) return;  // do not move while paused
        Vector3 target = player.transform.position + new Vector3(0, 1.1f, 0);  // aim a little above the player's feet
        if (target.x < minX || target.x > maxX)  // if the player is outside this enemy's area
        {
            return; //the player left this area, so wait here
        }
        transform.position = Vector3.MoveTowards(transform.position, target, maxSpeed * Time.deltaTime);  // move towards the player at the enemy's speed
    }
}
