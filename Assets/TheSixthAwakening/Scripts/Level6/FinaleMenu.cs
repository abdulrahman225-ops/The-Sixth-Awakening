using UnityEngine;  // gives access to Unity's classes
using UnityEngine.SceneManagement;  // lets the script load scenes

namespace SixthAwakening.Finale  // groups the Level 6 scripts
{
    // Lab 8: buttons load the chapter selected by the player.
    public sealed class FinaleMenu : MonoBehaviour  // the buttons on the FinaleGameOver and FinaleVictory screens
    {
        public Canvas menuCanvas;  // the screen's canvas (if empty, buttons are drawn with OnGUI)
        public UnityEngine.UI.Text menuDescription;  // the description text on the canvas
        public string mode = "Intro";  // which screen this is: Intro, Victory or GameOver
        void Awake()  // Awake runs before Start
        {
            Time.timeScale = 1;  // time runs normally
            AudioListener.pause = false;  // sound is not paused
            if (menuDescription != null && mode == "Victory")  // on the victory screen with a description text
            {
                menuDescription.text = "Mira frees Kael. Veyr's engine falls silent.\nThey leave together, carrying the truth.\nMemory score: " + RunState.score;  // write the ending and the score
            }
        }

        public void Play()  // plays Level 6 from the start
        {
            RunState.NewRun();  // a fresh Level 6 run
            SceneManager.LoadScene("Level6_Complete");  // load Level 6
        }

        // Returns to the game's main menu (Start Game / Select Level).
        public void MainMenu()  // the Main Menu button
        {
            SceneManager.LoadScene("MainMenu");  // load the main menu
        }

        public void PlaySanctuary()  // plays Level 4
        {
            SceneManager.LoadScene("Level4_CorruptedSanctuary");  // load Level 4
        }

        public void Retry()  // the Retry button on FinaleGameOver
        {
            RunState.lives = 3;  // 3 new lives
            SceneManager.LoadScene("Level6_Complete");  // load Level 6 at the saved checkpoint
        }

        public void Quit()  // the Quit button
        {
            Application.Quit();  // close the game
        }

        void OnGUI()  // OnGUI draws backup buttons when there is no canvas
        {
            if (menuCanvas != null) return;  // the canvas has its own buttons, so stop here
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);  // scale the 1280 x 720 layout to the window
            Matrix4x4 oldMatrix = GUI.matrix;  // remember the drawing matrix
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 1280 * scale) / 2, (Screen.height - 720 * scale) / 2), Quaternion.identity, Vector3.one * scale);  // centre and scale everything drawn below
            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);  // a copy of the button style
            buttonStyle.fontSize = 20;  // bigger button text
            GUI.Box(new Rect(290, 120, 700, 480), "");  // the panel
            GUIStyle title = new GUIStyle(GUI.skin.label);  // a copy of the label style for the title
            title.fontSize = 30;  // big title text
            title.alignment = TextAnchor.MiddleCenter;  // centred
            GUIStyle text = new GUIStyle(GUI.skin.label);  // a copy of the label style for the text
            text.fontSize = 19;  // normal text size
            text.alignment = TextAnchor.MiddleCenter;  // centred
            text.wordWrap = true;  // long lines wrap
            string heading = "THE SIXTH AWAKENING";  // default title
            string description = "Choose a chapter\nLevel 4: The Corrupted Sanctuary\nLevel 6: The Final Awakening";  // default description
            if (mode == "Victory")  // on the victory screen
            {
                heading = "THE LAST CHAIN IS BROKEN";  // victory title
                description = "Mira frees Kael. Veyr's engine falls silent.\nThey leave together, carrying the truth.\nMemory score: " + RunState.score;  // ending and score
            }
            else if (mode == "GameOver")  // on the game over screen
            {
                heading = "THE DREAM CLAIMED YOU";  // game over title
                description = "Your level 6 checkpoint is saved for this session.\nWatch the warnings and strike during recovery.";  // advice
            }

            GUI.Label(new Rect(315, 140, 650, 65), heading, title);  // draw the title
            GUI.Label(new Rect(330, 210, 620, 105), description, text);  // draw the description
            if (GUI.Button(new Rect(330, 335, 620, 48), "Play Level 4 - The Corrupted Sanctuary", buttonStyle))  // Level 4 button pressed
            {
                PlaySanctuary();  // play Level 4
            }

            string button = "Play Level 6 - The Final Awakening";  // default Level 6 button text
            if (mode == "GameOver")  // on the game over screen
            {
                button = "Retry Level 6 checkpoint with 3 lives";  // retry text
            }

            if (GUI.Button(new Rect(330, 395, 620, 48), button, buttonStyle))  // Level 6 button pressed
            {
                if (mode == "GameOver")  // on the game over screen
                {
                    Retry();  // retry
                }
                else  // otherwise
                {
                    Play();  // play from the start
                }
            }

            if (GUI.Button(new Rect(330, 455, 620, 40), "Quit", buttonStyle))  // Quit pressed
            {
                Quit();  // close the game
            }

            GUI.Label(new Rect(330, 510, 620, 60), "A/D move | Space jump | J strike | K parry | Shift dodge\nE interact | R retry | Esc pause and controls", text);  // controls hint
            GUI.matrix = oldMatrix;  // put the drawing matrix back
        }
    }
}
