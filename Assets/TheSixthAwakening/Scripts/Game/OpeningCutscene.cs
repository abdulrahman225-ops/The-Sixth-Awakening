using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes
using UnityEngine.Video;  // lets the script play videos (VideoPlayer)

// Plays a cutscene video, then loads the next level. Space, Enter or Escape skips it.
// OpeningCutscene scene: plays when a new game starts, then loads the first level (nextLevel left empty).
// MidgameCutscene scene: plays between Level 3 and Level 4 (nextLevel = Level4_CorruptedSanctuary).
public class OpeningCutscene : MonoBehaviour  // the cutscene script, in both cutscene scenes
{
    public VideoPlayer video;  // the Video Player that shows the cutscene
    public string nextLevel = "";   //empty = the first level in NavigationController.levelOrder
    private bool finished = false;  // stops the next scene loading twice

    void Start()  // Start runs once when the scene begins
    {
        if (video.clip == null)  // if no video is set
        {
            Finish(); //no video in this build: go straight to the first level
            return;  // stop here
        }
        video.loopPointReached += VideoEnded;   //called when the video reaches its last frame
        video.Play();  // start the video
    }

    void Update()  // Update runs once every frame
    {
        if (Time.timeSinceLevelLoad > 1f && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape)))  // after the first second, Space, Enter or Escape skips the video
        {
            Finish();  // end the cutscene
        }
    }

    void VideoEnded(VideoPlayer player)  // called by the Video Player at the end of the video
    {
        Finish();  // end the cutscene
    }

    void Finish()  // ends the cutscene and loads the next scene
    {
        if (finished) return;  // do nothing if it already ended
        finished = true;  // it has ended
        if (nextLevel == "")  // if no next level was set
        {
            NavigationController.LoadLevel(NavigationController.levelOrder[0]);  // load the first level
        }
        else  // otherwise
        {
            NavigationController.LoadLevel(nextLevel);  // load the chosen level
        }
    }
}
