using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Connects the finished Level 4 to the rest of the game: when Kael steps through the cyan mirror,
// the next level in NavigationController.levelOrder loads. Level 4's own scripts are not changed.
public class Level4Exit : MonoBehaviour  // the Level 4 exit script
{
    public SixthAwakening.LevelFour.SanctuaryLevel level;  // link to the Level 4 manager
    public float delay = 1.5f;  // seconds to wait before loading the next level

    void Start()  // Start runs once when the scene begins
    {
        level.onCompleted.AddListener(LevelDone);  // run LevelDone when Level 4 is completed
    }

    void LevelDone()  // called when Level 4 is completed
    {
        Invoke("LoadNext", delay);  // load the next level after the delay
    }

    void LoadNext()  // loads the next level
    {
        if (!level.testInput) //the automated Level 4 checks stay in the scene
        {
            NavigationController.LoadNextLevel();  // load the next level in the game order
        }
    }
}
