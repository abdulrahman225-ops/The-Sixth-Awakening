using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Level 1: the hanging chains in the cell block hurt Kael if he jumps into them.
public class ChainHazard : MonoBehaviour  // the chain hazard script, attached to each hanging chain
{
    public int damage = 10;  // health lost when Kael touches a chain

    void OnTriggerEnter2D(Collider2D other)  // called when something enters the chain's trigger collider
    {
        if (other.tag == "Player")  // only the player is hurt
        {
            other.GetComponent<PlayerStats>().TakeDamage(damage, transform.position);  // hurt Kael and knock him away from the chain
        }
    }
}
