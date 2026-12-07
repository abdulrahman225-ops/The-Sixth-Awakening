using UnityEngine;  // gives access to Unity's classes
using UnityEngine.UI;  // gives access to UI classes (Image, Text, Button)
using SixthAwakening.LevelFour;  // lets it read the Level 4 manager

namespace SixthAwakening.Finale  // groups the Level 6 scripts
{
    // Lab 8: the Canvas reads health, stamina and objectives from the active level.
    public sealed class LevelHud : MonoBehaviour  // the HUD for Levels 4 and 6 (health, energy, objective, boss bar, pause screen)
    {
        public FinalLevel level;  // link to the Level 6 manager (empty in Level 4)
        public SanctuaryLevel sanctuary;  // link to the Level 4 manager (empty in Level 6)
        public Image health;  // Kael's red health bar
        public Image stamina;  // the energy bar
        public Image bossHealth;  // the boss's health bar
        public Text heading;  // name over the health bar
        public Text status;  // health and lives text
        public Text objective;  // objective text
        public Text controls;  // controls text
        public GameObject bossPanel;  // the boss health frame
        public Image playerPortrait;  // portrait beside the health bar
        public Image bossPortrait;  // portrait on the boss frame
        public Sprite kaelFace;  // Kael's face
        public Sprite miraFace;  // Mira's face
        public Sprite veyrFace;  // Veyr's face
        public Text bossName;  // boss name text
        public Text bossStatus;  // boss health text
        void Update()  // Update runs once every frame
        {
            if (sanctuary != null)  // in Level 4
            {
                heading.text = "KAEL";  // Kael's name
                health.fillAmount = sanctuary.Health / (float)SixthAwakening.LevelFour.SanctuaryLevel.MaxHealth;  // health bar length
                stamina.fillAmount = sanctuary.Stamina / 100f;  // energy bar length
                status.text = "HP " + sanctuary.Health + " / " + SixthAwakening.LevelFour.SanctuaryLevel.MaxHealth + "     Lives " + sanctuary.Lives; //lives shown the same way as Levels 1, 2, 3 and 5
                objective.text = sanctuary.Objective;  // Level 4 objective
                bossPanel.SetActive(sanctuary.Phase == 3);  // boss frame only during the fight
                bossHealth.fillAmount = sanctuary.BossHealth / 300f;  // boss bar length
                bossName.text = "MERCY PRIEST";  // boss name
                bossStatus.text = "HP " + sanctuary.BossHealth + " / 300";  // boss health text
                if (sanctuary.Shielded)  // if he is shielded
                {
                    bossStatus.text += " | SHIELDED";  // add a note
                }

                playerPortrait.sprite = kaelFace;  // Kael's face
                return;  // stop here
            }

            if (level == null)  // if there is no Level 6 manager either
            {
                return;  // stop here
            }

            heading.text = "KAEL";  // Kael's name
            playerPortrait.sprite = kaelFace;  // Kael's face
            if (level.Stage >= 4)  // from stage 4 the player controls Mira
            {
                heading.text = "MIRA";  // Mira's name
                playerPortrait.sprite = miraFace;  // Mira's face
            }

            health.fillAmount = level.Health / (float)level.MaximumHealth;  // health bar length
            stamina.fillAmount = level.Stamina / 100f;  // energy bar length
            status.text = "HP " + level.Health + " / " + level.MaximumHealth + "     Lives " + level.Lives;  // health and lives, the same way as the other levels
            objective.text = level.Objective;  // Level 6 objective
            if (level.Won)  // after winning
            {
                objective.text = "";  // no objective
            }

            bossPanel.SetActive(level.Stage == 2 || level.Stage == 5);  // boss frame only during the two boss stages
            bossHealth.fillAmount = level.BossHealth / (float)Mathf.Max(1, level.BossMaximum);  // boss bar length (never divide by zero)
            bossPortrait.sprite = veyrFace;  // Veyr's face
            bossName.text = "DREAM SOVEREIGN";  // boss name in stage 2
            if (level.Stage == 5)  // in stage 5
            {
                bossName.text = "VEYR";  // his real name
            }

            bossStatus.text = "HP " + level.BossHealth + " / " + level.BossMaximum;  // boss health text
        }

        void OnGUI()  // OnGUI draws the pause screen on top of everything
        {
            if (level != null && level.Won)  // after winning in Level 6
            {
                Color savedColor = GUI.color;  // remember the colour
                GUI.color = new Color(0, 0, 0, Mathf.Clamp01((level.EndingAge - 10) / 2));  // fade the screen to black during the ending
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);  // draw the black cover
                GUI.color = savedColor;  // put the colour back
                return;  // stop here
            }

            bool paused = false;  // is the level paused?
            bool dead = false;  // is Kael dead?
            bool completed = false;  // is the level complete?
            if (sanctuary != null)  // in Level 4
            {
                paused = sanctuary.Paused;  // read its pause state
                dead = sanctuary.Dead;  // read its dead state
                completed = sanctuary.Completed;  // read its complete state
            }
            else if (level != null)  // in Level 6
            {
                paused = level.Paused;  // read its pause state
                dead = level.Dead;  // read its dead state
            }

            if (!paused && !dead && !completed)  // nothing to show
            {
                return;  // stop here
            }

            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);  // scale the 1280 x 720 layout to the window
            Matrix4x4 oldMatrix = GUI.matrix;  // remember the drawing matrix
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 1280 * scale) / 2, (Screen.height - 720 * scale) / 2), Quaternion.identity, Vector3.one * scale);  // centre and scale everything drawn below
            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);  // a copy of the button style
            buttonStyle.fontSize = 20;  // bigger button text
            Color oldColor = GUI.color;  // remember the colour
            GUI.color = new Color(0.015f, 0.02f, 0.035f, .92f);  // dark see-through colour
            GUI.DrawTexture(new Rect(0, 0, 1280, 720), Texture2D.whiteTexture);  // cover the whole screen
            GUI.color = new Color(.035f, .045f, .065f, 1);  // darker colour
            GUI.DrawTexture(new Rect(290, 100, 700, 520), Texture2D.whiteTexture);  // the centre panel
            GUI.color = new Color(.65f, .51f, .28f, 1);  // gold colour
            GUI.DrawTexture(new Rect(290, 100, 700, 3), Texture2D.whiteTexture);  // a gold line on top of the panel
            GUI.color = oldColor;  // put the colour back
            GUIStyle text = new GUIStyle(GUI.skin.label);  // a copy of the label style
            text.fontSize = 20;  // bigger text
            text.wordWrap = true;  // long lines wrap
            text.alignment = TextAnchor.MiddleCenter;  // centred text
            string title = "PAUSED";  // title when paused
            string action = "Resume";  // first button when paused
            if (dead)  // when dead
            {
                title = "THE DREAM CLAIMED YOU";  // title when dead
                action = "Retry checkpoint";  // first button when dead
            }

            if (completed)  // when Level 4 is complete
            {
                title = "THE FALSE REUNION IS BROKEN\nLevel 4 complete";  // title when complete
                action = "Replay Level 4";  // first button when complete
            }

            GUI.Label(new Rect(325, 125, 630, 70), title, text);  // draw the title
            string instructions = "MOVE  A / D or arrows       JUMP  Space\nSTRIKE  J       PARRY  K       DODGE  Shift\nINTERACT  E       RETRY  R       PAUSE  Esc";  // the controls
            if (level != null)  // in Level 6
            {
                instructions += "\nL: Mira's bolt   I: inventory   Lives: " + level.Lives;  // add the extra Level 6 controls and lives
            }

            GUI.Label(new Rect(350, 220, 580, 150), instructions, text);  // draw the controls
            if (GUI.Button(new Rect(340, 420, 280, 56), action, buttonStyle))  // first button pressed
            {
                if (sanctuary != null)  // in Level 4
                {
                    if (paused)  // paused
                    {
                        sanctuary.TogglePause();  // resume
                    }
                    else if (completed)  // complete
                    {
                        sanctuary.ResetRun();  // play again
                    }
                    else  // dead
                    {
                        sanctuary.Retry();  // back to the checkpoint
                    }
                }
                else  // in Level 6
                {
                    if (paused)  // paused
                    {
                        level.TogglePause();  // resume
                    }
                    else  // dead
                    {
                        level.Retry();  // back to the checkpoint
                    }
                }
            }

            if (GUI.Button(new Rect(660, 420, 280, 56), "Level selection", buttonStyle))  // "Level selection" pressed
            {
                AudioListener.pause = false;  // sound back on
                NavigationController.GoToLevelSelect();  // go to the main menu's level list
            }

            GUI.Label(new Rect(340, 510, 600, 80), "Red: face the attack and parry. Gold: jump or leave the marked area.\nViolet: avoid the hazard; follow the encounter objective.", text);  // colour hints for the attacks
            GUI.matrix = oldMatrix;  // put the drawing matrix back
        }
    }
}

