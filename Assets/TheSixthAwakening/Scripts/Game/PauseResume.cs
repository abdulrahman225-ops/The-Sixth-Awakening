using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 8: Escape pauses and resumes the game; the panel has Resume, Retry checkpoint and Main Menu buttons.
public class PauseResume : MonoBehaviour  // the pause script, on the HUD canvas
{
    public GameObject PauseScreen;     //the pause panel
    public static bool paused;         //checked by the player so no input happens while paused
    public KeyCode PauseButton = KeyCode.Escape;  // the key that pauses (Escape)

    void Start()  // Start runs once when the scene begins
    {
        paused = false;  // not paused at the start
        PauseScreen.SetActive(false); //hide the panel when the level starts
    }

    void Update()  // Update runs once every frame
    {
        if (Input.GetKeyDown(PauseButton) && !paused)  // Escape pressed while playing
        {
            Pause();  // pause the game
        }
        else if (Input.GetKeyDown(PauseButton) && paused)  // Escape pressed while paused
        {
            Resume();  // resume the game
        }
    }

    void Pause()  // pauses the game
    {
        PauseScreen.SetActive(true);  //enables the panel
        paused = true;  // remember that the game is paused
        Time.timeScale = 0;           //pauses the game
    }

    public void Resume()  // the Resume button
    {
        PauseScreen.SetActive(false); //disables the panel
        paused = false;  // remember that the game is running
        Time.timeScale = 1;           //resumes the game
    }

    // Retry from the last checkpoint; it costs one life, like pressing R in Levels 4 and 6.
    public void RetryCheckpoint()  // the Retry checkpoint button
    {
        Resume();  // unpause first
        FindObjectOfType<PlayerStats>().LoseLife();  // lose a life and go back to the checkpoint
    }

    public void MainMenu()  // the Main Menu button
    {
        Resume();  // unpause first
        NavigationController.GoToMainMenu();  // go to the main menu
    }
}
