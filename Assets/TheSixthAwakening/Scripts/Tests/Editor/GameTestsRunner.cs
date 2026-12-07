using System.IO;  // lets the script read and write files
using UnityEditor;  // gives access to the Unity editor's classes
using UnityEditor.SceneManagement;  // gives access to the editor's scene tools
using UnityEngine;  // gives access to Unity's classes

// Editor-only: runs the automated Play Mode checks. Menu: The Sixth Awakening > Tests.
// Results are written to Documentation/TestResults. A RUN-<suite>.flag file in Scripts/Tests also starts a suite.
[InitializeOnLoad]  // Unity runs the static constructor below whenever the editor loads or recompiles
public static class GameTestsRunner  // the test runner (a static class: no object needed)
{
    const string Scenes = "Assets/TheSixthAwakening/Scenes/";  // folder of the scenes
    const string Folder = "Assets/TheSixthAwakening/Scripts/Tests/";  // folder of the tests (where the flag files go)

    static GameTestsRunner()  // runs when the editor loads
    {
        EditorApplication.update += Poll;  // check for flag files every editor update
        EditorApplication.playModeStateChanged += State;  // start the checks when Play Mode begins
    }

    [MenuItem("The Sixth Awakening/Tests/Levels 1, 2, 3 and 5, menus and level flow")]  // adds a menu item for the lab levels suite
    public static void RunGame() { Run("MainMenu", "Game"); }  // runs the lab levels suite from the main menu

    [MenuItem("The Sixth Awakening/Tests/Level 4")]  // adds a menu item for Level 4
    public static void RunLevel4() { Run("Level4_CorruptedSanctuary", "Level4"); }  // runs the Level 4 suite in its scene

    [MenuItem("The Sixth Awakening/Tests/Level 6")]  // adds a menu item for Level 6
    public static void RunLevel6() { Run("Level6_Complete", "Level6"); }  // runs the Level 6 suite in its scene

    [MenuItem("The Sixth Awakening/Tests/Level 6 inventory")]  // adds a menu item for the inventory
    public static void RunInventory() { Run("Level6_Complete", "Inventory"); }  // runs the inventory suite in the Level 6 scene

    [MenuItem("The Sixth Awakening/Tests/Level 6 cutscenes")]  // adds a menu item for the cutscenes
    public static void RunCutscenes() { Run("Level6_Complete", "Cutscenes"); }  // runs the cutscene suite in the Level 6 scene

    static void Run(string scene, string suite)  // opens the scene and enters Play Mode for one suite
    {
        if (EditorApplication.isPlaying) return;  // already playing: do nothing
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;  // ask to save changed scenes; stop if the user cancels
        Directory.CreateDirectory("Documentation/TestResults");  // make sure the results folder exists
        EditorSceneManager.OpenScene(Scenes + scene + ".unity");  // open the suite's scene
        EditorApplication.ExecuteMenuItem("Window/General/Game");  // show the Game view
        SixthAwakening.Finale.RunState.NewRun();  // start a fresh run (3 lives, no score)
        SessionState.SetString("GameTestSuite", suite);  // remember which suite to start
        EditorApplication.isPlaying = true;  // enter Play Mode
    }

    static void Poll()  // checks for a RUN-<suite>.flag file
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;  // wait while Unity is busy or already playing
        foreach (string suite in new[] { "Game", "Level4", "Level6", "Inventory", "Cutscenes" })  // for every suite
        {
            string flag = Folder + "RUN-" + suite + ".flag";  // the suite's flag file
            if (!File.Exists(flag)) continue;  // no flag: check the next suite
            File.Delete(flag);  // delete the flag so it runs once
            if (suite == "Game") RunGame();  // lab levels suite
            if (suite == "Level4") RunLevel4();  // Level 4 suite
            if (suite == "Level6") RunLevel6();  // Level 6 suite
            if (suite == "Inventory") RunInventory();  // inventory suite
            if (suite == "Cutscenes") RunCutscenes();  // cutscene suite
            return;  // one suite at a time
        }
    }

    static void State(PlayModeStateChange state)  // called when Play Mode changes
    {
        if (state != PlayModeStateChange.EnteredPlayMode) return;  // only when Play Mode has just started
        string suite = SessionState.GetString("GameTestSuite", "");  // the suite to run
        if (suite == "") return;  // none: normal play
        SessionState.SetString("GameTestSuite", "");  // clear it so it only runs once
        var g = new GameObject("Temporary checks - " + suite);  // an object to hold the checks
        if (suite == "Game") g.AddComponent<LabGameChecks>();  // lab levels checks
        if (suite == "Level4") g.AddComponent<SixthAwakening.LevelFour.FlyingPriestChecks>();  // Level 4 checks
        if (suite == "Level6") g.AddComponent<SixthAwakening.Finale.FullLevelChecks>();  // Level 6 checks
        if (suite == "Inventory") g.AddComponent<SixthAwakening.Finale.InventoryChecks>();  // inventory checks
        if (suite == "Cutscenes") g.AddComponent<SixthAwakening.Finale.CutsceneChecks>();  // cutscene checks
    }
}
