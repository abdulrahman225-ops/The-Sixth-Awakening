#if UNITY_EDITOR  // only compiled inside the editor
using System;  // gives access to basic C# types (Action, Math, Exception)
using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.IO;  // lets the script read and write files
using UnityEngine;  // gives access to Unity's classes
using UnityEditor;  // gives access to the Unity editor's classes

namespace SixthAwakening.Finale  // the Level 6 namespace
{
    // Play Mode checks for the inventory. Started by GameTestsRunner; writes Documentation/TestResults/INVENTORY-CHECKS.txt.
    public sealed class InventoryChecks : MonoBehaviour  // the inventory checks
    {
        private const string Root = "Documentation/TestResults";  // folder of the results
        private FinalLevel f;  // the Level 6 controller
        private InventoryScreen screen;  // the inventory screen
        private string report = "";  // the report text
        void Check(bool condition, string text)  // writes one result; a failure stops the checks
        {
            report += (condition ? "PASS " : "FAIL ") + text + "\n";  // PASS or FAIL and the text
            File.WriteAllText(Root + "/INVENTORY-CHECKS.txt", report);  // save the report
            if (!condition)  // it failed
            {
                Time.timeScale = 1;  // normal game speed
                EditorApplication.isPlaying = false;  // leave Play Mode
                throw new Exception(text);  // stop the checks
            }
        }

        IEnumerator Capture(string name)  // saves a picture of the screen
        {
            for (int i = 0; i < 4; i++)  // wait 4 frames
            {
                yield return null;  // wait a frame
            }

            yield return new WaitForEndOfFrame();  // wait until the frame is drawn
            Directory.CreateDirectory(Root + "/Previews");  // make sure the Previews folder exists
            ScreenCapture.CaptureScreenshot(Root + "/Previews/" + name + ".png");  // save the picture
            for (int i = 0; i < 6; i++)  // wait 6 frames for it to be written
            {
                yield return null;  // wait a frame
            }
        }

        LevelPickup Pickup(string id)  // finds a pickup by its id
        {
            foreach (var p in f.pickups)  // for every pickup in the level
            {
                if (p.id == id)  // the one with this id
                {
                    return p;  // return it
                }
            }

            return null;  // not found
        }

        IEnumerator Start()  // the checks run as a coroutine
        {
            yield return new WaitForSeconds(.5f);  // wait for the scene to start
            f = FindObjectOfType<FinalLevel>();  // find the Level 6 controller
            f.testInput = true;  // the checks control the input
            f.SuppressSceneChanges = true;  // no scene changes during the checks
            screen = f.GetComponent<InventoryScreen>();  // find the inventory screen
            Check(screen && screen.level == f, "inventory screen is attached to the Level 6 controller");  // it is attached
            Check(Resources.Load<Texture2D>("Inventory/crystal") && Resources.Load<Texture2D>("Inventory/kael") && Resources.Load<Texture2D>("Inventory/mira") && Resources.Load<Texture2D>("Inventory/empty"), "inventory artwork loads");  // the pictures load
            screen.SetTab(Inventory.Equipment);  // show the equipment tab
            Check(screen.Items.Count == 3 && screen.Items[0].id == "guardian-sword", "Kael starts with his three equipment entries");  // Kael's three items
            screen.SetTab(Inventory.Memories);  // show the memories tab
            Check(screen.Items.Count == 0 && screen.SelectedItem == null, "memories tab starts empty");  // empty at the start
            int score = f.Score;  // the score before
            f.Collect(Pickup("bronze-memory"));  // pick up the bronze memory
            f.Collect(Pickup("gold-memory"));  // pick up the gold memory
            Check(Inventory.Has("bronze-memory") && Inventory.Has("gold-memory") && screen.Items.Count == 2 && f.Score == score + 11, "collected memory pickups enter the inventory and still award score");  // both are stored and give points
            f.Collect(Pickup("bronze-memory"));  // pick the bronze memory up again
            Check(screen.Items.Count == 2 && f.Score == score + 11, "a memory cannot be added twice");  // nothing changes
            f.Collect(Pickup("approach-heal"));  // pick up a healing item
            Check(screen.Items.Count == 2 && !Inventory.Has("approach-heal"), "healing pickups are used immediately, not stored");  // it is not stored
            f.SetCheckpoint(new Vector2(-4, .12f));  // touch a checkpoint
            Check(Inventory.Has("awakening-mark"), "touching a checkpoint sign grants the Awakening Mark");  // the Awakening Mark is added
            yield return Capture("inventory-closed-hint");  // save a picture
            Vector2 before = f.Player.position;  // the player's position before
            f.ToggleInventory();  // open the inventory
            Check(f.InventoryOpen && Time.timeScale == 0 && !f.Interactive, "opening the inventory freezes gameplay");  // the game is frozen
            f.inputX = 1;  // hold right
            for (int i = 0; i < 20; i++)  // for 20 frames
            {
                yield return null;  // wait a frame
            }

            f.inputX = 0;  // let go
            Check(Vector2.Distance(before, f.Player.position) < .01f, "player cannot move while the inventory is open");  // the player did not move
            screen.Move(1, 0);  // move the selection right
            Check(screen.Selected == 1 && screen.SelectedItem.id == "gold-memory", "selection moves across the grid");  // the second slot is selected
            screen.Move(0, 5);  // move the selection far down
            Check(screen.Selected == 9 && screen.SelectedItem == null, "selection clamps to the 4 x 3 grid and empty slots are selectable");  // it stops at the last row
            screen.Move(0, -5);  // move back up
            yield return Capture("inventory-kael-memories");  // save a picture
            f.TogglePause();  // try to pause
            Check(!f.Paused && f.InventoryOpen && Time.timeScale == 0, "pause is ignored while the inventory is open");  // pause is ignored
            f.ToggleInventory();  // close the inventory
            Check(!f.InventoryOpen && Time.timeScale == 1 && f.Interactive, "closing the inventory resumes gameplay");  // the game runs again
            f.TogglePause();  // pause
            f.ToggleInventory();  // try to open the inventory
            Check(!f.InventoryOpen, "inventory cannot open while paused");  // it stays closed
            f.TogglePause();  // unpause
            f.BeginStage(4);  // go to stage 4 (playing as Mira)
            yield return new WaitForSeconds(.2f);  // wait a moment
            screen.SetTab(Inventory.Equipment);  // show the equipment tab
            Check(screen.Items.Count == 3 && screen.Items[0].id == "mira-blade", "Mira shows her own equipment from Stage 4");  // Mira's own items
            Check(Inventory.Has("crimson-thread") && !Inventory.Has("blue-seal"), "Crimson Thread is held after the reveal; seals are not yet");  // the Crimson Thread is held, no seals yet
            f.Player.position = new Vector2(97, .12f);  // put Mira at the first seal
            yield return new WaitForSeconds(.3f);  // wait a moment
            f.Interact();  // press E
            Check(f.SealOne && Inventory.Has("blue-seal"), "releasing the blue seal adds it to key items");  // the blue seal is added
            f.Retry();  // retry from the checkpoint
            Check(Inventory.Has("blue-seal") && Inventory.Has("gold-memory"), "inventory persists through a checkpoint retry");  // the items are kept
            screen.SetTab(Inventory.KeyItems);  // show the key items tab
            f.ToggleInventory();  // open the inventory
            yield return Capture("inventory-mira-key-items");  // save a picture
            f.ToggleInventory();  // close it
            RunState.NewRun();  // start a new run
            Check(!Inventory.Has("gold-memory") && Inventory.Has("guardian-sword"), "a new run clears collected items but keeps equipment");  // collected items are cleared, equipment stays
            report += "COMPLETE: inventory checks passed. Keyboard and mouse input are exercised through the same public methods the keys call; a human should still confirm the feel.\n";  // all checks passed
            File.WriteAllText(Root + "/INVENTORY-CHECKS.txt", report);  // save the report
            EditorApplication.isPlaying = false;  // leave Play Mode
        }
    }
}
#endif  // end of the editor-only part

