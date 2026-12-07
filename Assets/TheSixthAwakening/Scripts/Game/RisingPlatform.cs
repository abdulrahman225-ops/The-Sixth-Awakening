using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 5 (optional exercise): a platform that moves between Point A and Point B.
// The player becomes a child of the platform while standing on it, so he rides along smoothly.
public class RisingPlatform : MonoBehaviour  // the moving platform script
{
    public Transform pointA;  // first end point
    public Transform pointB;  // second end point
    public float speed = 1.5f;  // how fast the platform moves
    private Vector3 target;  // the point it is moving to

    void Start()  // Start runs once when the scene begins
    {
        target = pointB.position;  // head for Point B first
    }

    void Update()  // Update runs once every frame
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);  // move a step towards the target
        //when it reaches one point, turn around and head for the other
        if (Vector3.Distance(transform.position, target) < 0.05f)  // if it has reached the target
        {
            if (target == pointB.position)  // if the target was Point B
            {
                target = pointA.position;  // head back to Point A
            }
            else  // otherwise
            {
                target = pointB.position;  // head back to Point B
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)  // called when something solid lands on the platform
    {
        if (collision.gameObject.tag == "Player")  // if it is the player
        {
            collision.transform.SetParent(transform);  // make him a child of the platform so he moves with it
        }
    }

    void OnCollisionExit2D(Collision2D collision)  // called when something leaves the platform
    {
        if (collision.gameObject.tag == "Player")  // if it is the player
        {
            collision.transform.SetParent(null);  // he no longer moves with it
        }
    }
}
