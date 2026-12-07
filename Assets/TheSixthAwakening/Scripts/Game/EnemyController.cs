using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 6: super class shared by the moving hazards (FlyingEnemy, FollowerEnemy).
// Lab 7: plays a hit sound when it touches the player.
// The project removed the regular enemy cast, so these are dream hazards (embers, stolen whispers), not soldiers.
public class EnemyController : MonoBehaviour  // the enemy super class; FlyingEnemy and FollowerEnemy inherit from it
{
    public bool isFacingRight = false;  // which way the enemy faces
    public float maxSpeed = 3f;  // how fast the enemy moves
    public int damage = 10;  // health lost when the player touches it
    public AudioClip hit1;  // first hit sound
    public AudioClip hit2;  // second hit sound (one of the two is picked at random)

    public void Flip()  // turns the enemy around
    {
        isFacingRight = !isFacingRight;  // switch the facing direction
        transform.localScale = new Vector3(-(transform.localScale.x), transform.localScale.y, transform.localScale.z);  // mirror the picture by flipping its x scale
    }

    public virtual void OnTriggerEnter2D(Collider2D other)  // called when something enters the enemy's trigger collider
    {
        if (other.tag == "Player")  // only the player is hurt
        {
            if (AudioManager.instance != null)  // if the Audio Manager exists
            {
                AudioManager.instance.RandomizeSfx(hit1, hit2);  // play one of the hit sounds
            }
            other.GetComponent<PlayerStats>().TakeDamage(damage, transform.position);  // hurt the player and knock him away
        }
    }

    // While Kael is still flashing (immune) he must not walk through the hazard either: keep pushing him out of it.
    void OnTriggerStay2D(Collider2D other)  // called every physics step while something stays inside the trigger
    {
        if (other.tag == "Player" && other.GetComponent<PlayerStats>().isImmune)  // the player is inside and still immune
        {
            other.GetComponent<PlayerController>().Knockback(transform.position);  // push him out of the hazard
        }
    }
}
