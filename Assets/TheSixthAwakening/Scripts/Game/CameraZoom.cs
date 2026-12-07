using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 4: zoom the camera in and out with the mouse scroll wheel.
public class CameraZoom : MonoBehaviour  // the camera zoom script, attached to the Main Camera
{
    private Camera cam;  // the camera component on this object
    private float TargetZoom;  // the zoom size the camera is moving towards
    private float ScrollData;  // how far the scroll wheel moved this frame
    public float ZoomFactor = 2f;  // how much one scroll step changes the zoom
    public float ZoomLerpSpeed = 8f;  // how quickly the camera reaches the target zoom
    public float minZoom = 4.5f;  // closest zoom allowed
    public float maxZoom = 6.5f;  // farthest zoom allowed

    void Start()  // Start runs once when the scene begins
    {
        cam = GetComponent<Camera>();  // find the Camera component
        TargetZoom = cam.orthographicSize;  // start from the camera's current size
    }

    void Update()  // Update runs once every frame
    {
        if (PauseResume.paused) return;  // no zooming while the game is paused
        ScrollData = Input.GetAxis("Mouse ScrollWheel");  // read the mouse scroll wheel
        TargetZoom = TargetZoom - ScrollData * ZoomFactor;  // scrolling up zooms in, scrolling down zooms out
        TargetZoom = Mathf.Clamp(TargetZoom, minZoom, maxZoom);  // keep the zoom between the limits
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, TargetZoom, Time.deltaTime * ZoomLerpSpeed);  // move the camera size smoothly towards the target zoom
    }
}
