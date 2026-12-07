using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 6: a flying hazard that moves in a sine wave. Level 2 uses it for drifting embers above the rooftops.
public class FlyingEnemy : EnemyController  // the flying enemy inherits from EnemyController
{
    public float amplitude = 1f;     //how high and low the wave goes
    public float frequency = 2f;     //how fast it bobs up and down
    public float travel = 3f;        //how far it drifts left and right
    private Vector3 tempPosition;  // the position worked out each step
    private Vector3 startPosition;  // where the enemy starts

    void Start()  // Start runs once when the scene begins
    {
        startPosition = transform.position;  // remember the start position
        tempPosition = transform.position;  // start the working position there
    }

    void FixedUpdate()  // FixedUpdate runs at a steady rate with the physics
    {
        tempPosition.x = startPosition.x + Mathf.Sin(Time.time * maxSpeed * 0.3f) * travel;  // drift left and right in a sine wave
        tempPosition.y = startPosition.y + Mathf.Sin(Time.time * frequency) * amplitude;  // bob up and down in a sine wave
        transform.position = tempPosition;  // move the enemy there
    }
}
