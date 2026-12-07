using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 4: the camera follows the player smoothly (Lerp) and stays inside the level limits (Clamp).
public class CameraFollow : MonoBehaviour  // the camera follow script, attached to the Main Camera
{
    public Transform target;        //the player
    public float CameraSpeed = 6f;  // how quickly the camera catches up with the player
    public float minX, maxX, minY, maxY;  // the edges the camera may not go past
    public float heightOffset = 1.5f;  // how far above the player the camera looks

    void FixedUpdate()  // FixedUpdate runs at a steady rate, in step with the physics
    {
        if (target != null)  // only follow if a target was set
        {
            Vector2 newCamPosition = Vector2.Lerp(transform.position, new Vector2(target.position.x, target.position.y + heightOffset), Time.deltaTime * CameraSpeed);  // move part of the way from the camera's position towards the player (smooth follow)
            float ClampX = Mathf.Clamp(newCamPosition.x, minX, maxX);  // keep the new x inside the left and right limits
            float ClampY = Mathf.Clamp(newCamPosition.y, minY, maxY);  // keep the new y inside the bottom and top limits
            transform.position = new Vector3(ClampX, ClampY, -10f);  // move the camera there, keeping it 10 units in front of the scene
        }
    }
}
