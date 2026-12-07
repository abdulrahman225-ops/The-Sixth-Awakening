using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes
using UnityEngine.SceneManagement;  // lets the script load scenes

// Lab 8: moves between scenes. Every scene is listed in Build Settings.
// The level order lives here, in one list: Level 1 to Level 6.
public class NavigationController : MonoBehaviour  // the navigation script, used by the menus and by every level
{
    public static string[] levelOrder =  // the levels in the order they are played
    {
        "Level1_ShiftingPrison",  // Level 1
        "Level2_BurningRooftops",  // Level 2
        "Level3_HallOfStolenVoices",  // Level 3
        "Level4_CorruptedSanctuary",  // Level 4
        "Level5_MirrorArena",  // Level 5
        "Level6_Complete"  // Level 6
    };

    public static string lastLevel = "Level1_ShiftingPrison"; //used by Retry on the Game Over screen
    public static bool openLevelSelect = false;               //set by "Level selection" in a level's pause screen

    public GameObject mainPanel;         //Start Game / Select Level / Quit
    public GameObject levelSelectPanel;  //one button per level and a Back button

    void Start()  // Start runs once when the scene begins
    {
        Time.timeScale = 1;  // make sure time runs normally
        if (levelSelectPanel != null)  // if this scene has a level list (the main menu)
        {
            levelSelectPanel.SetActive(false);  // hide the level list at first
            if (openLevelSelect)  // if a pause screen asked for the level list
            {
                openLevelSelect = false;  // only once
                ShowLevelSelect(); //came here from "Level selection" in a pause screen
            }
        }
    }

    // ---------- buttons (connected in each button's On Click list) ----------

    public void StartGame()  // the Start Game button
    {
        //a new game starts with the opening cutscene, which then loads the first level
        SceneManager.LoadScene("OpeningCutscene");  // load the opening cutscene
    }

    public void ShowLevelSelect()  // the Select Level button
    {
        mainPanel.SetActive(false);  // hide the main buttons
        levelSelectPanel.SetActive(true);  // show the level list
    }

    public void BackToMain()  // the Back button
    {
        levelSelectPanel.SetActive(false);  // hide the level list
        mainPanel.SetActive(true);  // show the main buttons
    }

    public void PlayLevel(string sceneName)  // a level button (its scene name is typed in the button's On Click)
    {
        LoadLevel(sceneName);  // load that level
    }

    public void Retry()  // the Retry button on the Game Over screen
    {
        LoadLevel(lastLevel);  // load the level the player lost in
    }

    public void MainMenuButton()  // the Main Menu button
    {
        GoToMainMenu();  // go to the main menu
    }

    public void Quit()  // the Quit button
    {
        Application.Quit();  // close the game (only works in a built game)
        Debug.Log("Quit");  // show in the Console that Quit was pressed
    }

    // ---------- used from other scripts ----------

    public static void LoadLevel(string sceneName)  // loads a level from anywhere
    {
        Time.timeScale = 1;  // time runs normally
        PauseResume.paused = false;  // not paused
        lastLevel = sceneName;  // remember this level for Retry

        bool labLevel = sceneName == "Level1_ShiftingPrison" || sceneName == "Level2_BurningRooftops" || sceneName == "Level3_HallOfStolenVoices" || sceneName == "Level5_MirrorArena";  // true for the levels built from the labs (1, 2, 3 and 5)
        if (!labLevel && AudioManager.instance != null)  // Levels 4 and 6 use their own audio
        {
            AudioManager.instance.StopMusic(); //Levels 4 and 6 play their own sound
        }
        if (sceneName == "Level6_Complete")  // if it is Level 6
        {
            SixthAwakening.Finale.RunState.NewRun(); //Level 6 starts from its first stage with 3 lives
        }
        SceneManager.LoadScene(sceneName);  // load the scene
    }

    // Loads the level that comes after the current one, or the victory screen after the last level.
    public static void LoadNextLevel()  // called by exit doors
    {
        string current = SceneManager.GetActiveScene().name;  // the scene the player is in now
        if (current == "Level3_HallOfStolenVoices")  // if it is Level 3
        {
            //the midgame cutscene plays between Level 3 and Level 4, then loads Level 4 itself
            if (AudioManager.instance != null)  // if the Audio Manager exists
            {
                AudioManager.instance.StopMusic();  // stop the level music
            }
            SceneManager.LoadScene("MidgameCutscene");  // load the midgame cutscene
            return;  // stop here
        }
        for (int i = 0; i < levelOrder.Length - 1; i++)  // go through the level list (except the last level)
        {
            if (levelOrder[i] == current)  // find the current level
            {
                LoadLevel(levelOrder[i + 1]);  // load the one after it
                return;  // stop here
            }
        }
        SceneManager.LoadScene("FinaleVictory");  // after the last level, show the victory screen
    }

    public static void GoToGameOverScene()  // called when the player has no lives left
    {
        Time.timeScale = 1;  // time runs normally
        SceneManager.LoadScene("GameOver");  // load the Game Over screen
    }

    // "Level selection" on the Level 4 and Level 6 pause screens: back to the main menu with the level list open.
    public static void GoToLevelSelect()  // opens the main menu's level list
    {
        openLevelSelect = true;  // ask the main menu to open the level list
        GoToMainMenu();  // go to the main menu
    }

    public static void GoToMainMenu()  // goes back to the main menu
    {
        Time.timeScale = 1;  // time runs normally
        PauseResume.paused = false;  // not paused
        if (AudioManager.instance != null)  // if the Audio Manager exists
        {
            AudioManager.instance.StopMusic();  // stop the level music
        }
        SceneManager.LoadScene("MainMenu");  // load the main menu
    }
}
