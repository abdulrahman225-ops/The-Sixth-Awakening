#if UNITY_EDITOR  // only compiled inside the editor
using System;  // gives access to basic C# types (Action, Math, Exception)
using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.IO;  // lets the script read and write files
using UnityEngine;  // gives access to Unity's classes
using UnityEngine.SceneManagement;  // lets the script load scenes
using UnityEngine.UI;  // gives access to UI classes (Image, Text, Button)
using UnityEditor;  // gives access to the Unity editor's classes

// Editor-only Play Mode test for Levels 1, 2, 3 and 5, the menus and the level transitions.
// Started by GameTestsRunner. Writes Documentation/TestResults/LAB-LEVELS-CHECKS.txt and screenshots to Documentation/TestResults/Previews.
public class LabGameChecks : MonoBehaviour  // the lab levels checks
{
    const string Root = "Documentation/TestResults";  // folder of the results
    string report = "";  // the report text
    int errors = 0;  // number of errors in the Console
    string firstError = "";  // the first error, for the report

    void Awake()  // Awake runs before Start
    {
        DontDestroyOnLoad(gameObject);  // keep the checks alive when scenes change
        Application.logMessageReceived += (msg, stack, type) =>  // listen to every Console message
        {
            if (type == LogType.Error || type == LogType.Exception)  // an error or exception
            {
                errors++;  // count it
                if (firstError == "") firstError = msg + " | " + stack.Split('\n')[0];  // remember the first one
                if (stack.Contains("LabGameChecks"))  // the error came from these checks
                {
                    // the test itself broke: record it and leave Play mode instead of hanging
                    report += "ABORTED " + msg + " " + stack.Split('\n')[0] + "\nCOMPLETE\n";  // write it into the report
                    File.WriteAllText(Root + "/LAB-LEVELS-CHECKS.txt", report);  // save the report
                    EditorApplication.isPlaying = false;  // leave Play Mode
                }
            }
        };
    }

    void Line(bool ok, string text)  // writes one result
    {
        report += (ok ? "PASS " : "FAIL ") + text + "\n";  // PASS or FAIL and the text
        File.WriteAllText(Root + "/LAB-LEVELS-CHECKS.txt", report);  // save the report
    }

    IEnumerator Shot(string name)  // saves a picture of the screen
    {
        for (int attempt = 0; attempt < 40; attempt++)  // try up to 40 frames
        {
            yield return new WaitForEndOfFrame();  // wait until the frame is drawn
            var tex = ScreenCapture.CaptureScreenshotAsTexture();  // capture the screen
            Color c = tex.GetPixel(tex.width / 2, tex.height / 2);  // the pixel in the centre
            bool blank = c.r > .95f && c.g < .05f && c.b > .95f;  // magenta means not drawn yet
            if (!blank)  // drawn
            {
                Directory.CreateDirectory(Root + "/Previews");  // make sure the Previews folder exists
                File.WriteAllBytes(Root + "/Previews/" + name + ".png", tex.EncodeToPNG());  // save the picture
                Destroy(tex);  // free the capture
                yield break;  // done
            }
            Destroy(tex);  // free the capture
            yield return null;  // wait a frame
        }
    }

    IEnumerator Load(string scene)  // loads a scene and waits a second
    {
        SceneManager.LoadScene(scene);  // load it
        yield return null;  // wait a frame
        yield return new WaitForSecondsRealtime(1f);  // wait a second
    }

    IEnumerator WaitScene(string name, float seconds)  // waits until a scene is loaded (up to "seconds")
    {
        float end = Time.realtimeSinceStartup + seconds;  // when to give up
        while (SceneManager.GetActiveScene().name != name && Time.realtimeSinceStartup < end) yield return null;  // wait until the scene is active
        yield return new WaitForSecondsRealtime(.8f);  // wait a little more
    }

    void Teleport(GameObject player, float x, float y)  // moves the player to x, y and stops him
    {
        player.transform.SetParent(null);  // unparent (in case he stands on a moving platform)
        player.transform.position = new Vector3(x, y, 0);  // move him
        player.GetComponent<Rigidbody2D>().velocity = Vector2.zero;  // stop him
    }

    IEnumerator DefeatBoss(BossController boss)  // hits the boss whenever he is open until he falls
    {
        float end = Time.realtimeSinceStartup + 90;  // give up after 90 seconds
        while (!boss.defeated && Time.realtimeSinceStartup < end)  // until he is defeated
        {
            if (boss.vulnerable) boss.TakeHit(40);  // open: hit him
            yield return new WaitForSeconds(.25f);  // wait a quarter of a second
        }
    }

    IEnumerator Start()  // the checks run as a coroutine
    {
        yield return new WaitForSecondsRealtime(1f);  // wait for the scene to start
        try { RunCheckSetup(); } catch (Exception e) { Line(false, "setup " + e.Message); }  // check the setup; a crash is written as a failure

        // ---------------- LEVEL 1 ----------------
        yield return Level1();  // the Level 1 checks

        // ---------------- LEVEL 2 ----------------
        yield return Load("Level2_BurningRooftops");  // load Level 2
        var player = GameObject.FindGameObjectWithTag("Player");  // find Kael
        var stats = player.GetComponent<PlayerStats>();  // his stats
        var manager = FindObjectOfType<LevelManager>();  // the Level Manager
        yield return new WaitForSeconds(.6f);  // wait a moment
        Line(player.GetComponent<PlayerController>().IsGrounded(), "L2 Kael spawns standing on the first rooftop");  // Kael stands on the first roof
        Line(stats.healthText.text == "HP 150 / 150" && stats.HealthBar.fillAmount > .99f, "L2 health bar shows full health");  // full health shown
        Line(GameObject.Find("Main Camera").GetComponent<CameraFollow>().target == player.transform, "L2 camera follows Kael");  // the camera follows Kael
        var anim = player.GetComponentInChildren<Animator>();  // Kael's Animator
        Line(anim.runtimeAnimatorController.name == "KaelLab", "L2 Kael uses the lab animator (Speed / Height / Grounded)");  // the lab animator is used
        yield return new WaitForSeconds(1.5f);  // wait a moment
        yield return Shot("L2-01-start");  // save a picture

        Teleport(player, 5, 1.2f);  // move to the first memory
        yield return new WaitForSeconds(.3f);  // wait a moment
        Line(stats.coinsCollected >= 1, "L2 memory fragment collected (score " + stats.coinsCollected + ")");  // it was collected

        // crumbling ledge
        var ledge = FindObjectOfType<CrumblingLedge>();  // find the crumbling ledge
        Teleport(player, ledge.transform.position.x, ledge.transform.position.y + .3f);  // stand on it
        yield return new WaitForSeconds(.6f);  // wait a moment
        yield return Shot("L2-02-cracking-ledge");  // save a picture
        yield return new WaitForSeconds(2.2f);  // wait for it to break
        Line(ledge.GetComponent<Rigidbody2D>().bodyType == RigidbodyType2D.Dynamic && ledge.GetComponent<HingeJoint2D>().enabled, "L2 cracked ledge gives way on its hinge after 2 seconds");  // it fell on its hinge
        yield return new WaitForSeconds(1.5f);  // wait a moment
        Line(player.transform.position.y > -3, "L2 falling with the ledge returns Kael to safety (respawn)");  // Kael respawned

        // checkpoint 1 then fall
        stats.health = 90; stats.UpdateUI();  // hurt Kael before the checkpoint
        Teleport(player, 37, .2f);  // move to the checkpoint
        yield return new WaitForSeconds(.4f);  // wait a moment
        Line(manager.CurrentCheckpoint != null && Mathf.Abs(manager.CurrentCheckpoint.transform.position.x - 37) < .5f, "L2 checkpoint after the fire vents activates");  // the checkpoint is on
        Line(stats.health == stats.maxHealth, "L2 reaching a checkpoint restores Kael's full health (" + stats.health + ")");  // full health again
        int before = stats.health;  // health before
        Teleport(player, 39.2f, -2);  // drop between the roofs
        yield return new WaitForSeconds(1.5f);  // wait a moment
        Line(Mathf.Abs(player.transform.position.x - 37) < 1 && stats.health < before, "L2 falling between roofs respawns at the checkpoint and costs health (" + before + " -> " + stats.health + ")");  // back at the checkpoint with less health

        // fire vent
        var vent = FindObjectOfType<TimedHazard>();  // find a fire vent
        float waitEnd = Time.time + 8;  // give up after 8 seconds
        while (!vent.IsActive && Time.time < waitEnd) yield return null;  // wait until it burns
        before = stats.health;  // health before
        stats.isImmune = false;  // not immune
        Teleport(player, vent.transform.position.x, .1f);  // stand in it
        yield return new WaitForSeconds(.3f);  // wait a moment
        yield return Shot("L2-03-fire-vent");  // save a picture
        Line(stats.health < before, "L2 standing in an active fire vent hurts (" + before + " -> " + stats.health + ")");  // it hurt
        stats.health = 150; stats.UpdateUI();  // heal Kael

        // Huntress sighting
        Teleport(player, 42.5f, 1.2f);  // move to the sighting spot
        yield return new WaitForSeconds(.5f);  // wait a moment
        Line(FindObjectOfType<HuntressSighting>() != null, "L2 spawn point makes the Red Huntress appear on a far rooftop");  // the Huntress appears
        yield return Shot("L2-04-huntress-sighting");  // save a picture

        // Mira echo
        Teleport(player, 60.3f, .7f);  // move to Mira's echo
        yield return new WaitForSeconds(.6f);  // wait a moment
        Line(MessageDisplay.instance.panel.activeSelf && MessageDisplay.instance.messageText.text.Contains("not seeing everything"), "L2 Mira's Memory Echo speaks");  // she speaks
        yield return Shot("L2-05-mira-echo");  // save a picture
        yield return new WaitForSeconds(3f);  // wait 3 seconds
        Line(!GameObject.Find("Mira Memory Echo"), "L2 Mira's echo vanishes into sparks");  // she is gone

        // Boss
        var huntress = FindObjectOfType<RedHuntress>();  // find the Huntress
        Teleport(player, 67.3f, .2f);  // move to the arena door
        yield return new WaitForSeconds(.4f);  // wait a moment
        Teleport(player, 71, .2f);  // move into the arena
        yield return new WaitForSeconds(.5f);  // wait a moment
        Line(huntress.active && huntress.bossHud.activeSelf, "L2 entering the arena starts the Red Huntress fight and shows her health bar");  // the fight started and her health bar shows
        int hpBefore = huntress.health;  // her health before
        huntress.TakeHit(40);  // hit her
        Line(huntress.health < hpBefore, "L2 the Huntress can be hit at any time, like the Level 4 and 6 bosses (" + hpBefore + " -> " + huntress.health + ")");  // damage even when she is not recovering
        stats.health = 150; stats.UpdateUI();  // heal Kael
        float fightEnd = Time.time + 12;  // watch for 12 seconds
        bool warned = false, playerHurt = false;  // warning seen, Kael hurt
        int start = stats.health;  // health at the start
        while (Time.time < fightEnd)  // while watching
        {
            if (huntress.warning.enabled && !warned) { warned = true; yield return Shot("L2-06-huntress-warning"); }  // the first warning: save a picture
            if (stats.health < start) playerHurt = true;  // Kael was hurt
            yield return null;  // wait a frame
        }
        Line(warned, "L2 Huntress shows a floor warning before attacking");  // a warning showed
        Line(playerHurt, "L2 Huntress attacks can hurt Kael");  // Kael was hurt

        // walking into the Huntress is blocked, but a running jump clears her
        var body = player.GetComponent<Rigidbody2D>();  // Kael's Rigidbody 2D
        stats.health = 150; stats.UpdateUI();  // heal Kael
        stats.MakeImmune(5f);  // no hits during this check
        Teleport(player, huntress.transform.position.x - 2.5f, .2f);  // stand left of her
        yield return new WaitForSeconds(.2f);  // wait a moment
        for (float t = 0; t < 1f; t += Time.deltaTime)  // run right into her for a second
        {
            body.velocity = new Vector2(5.5f, body.velocity.y);  // run right
            yield return null;  // wait a frame
        }
        Line(player.transform.position.x < huntress.transform.position.x, "L2 Kael cannot walk through the Red Huntress");  // still on her left
        Teleport(player, huntress.transform.position.x - 2.5f, .2f);  // stand left of her again
        yield return new WaitForSeconds(.2f);  // wait a moment
        body.velocity = new Vector2(5.5f, 12f);  // a running jump (12 is Kael's jump speed)
        for (float t = 0; t < 1.2f; t += Time.deltaTime)  // keep running for 1.2 seconds
        {
            body.velocity = new Vector2(5.5f, body.velocity.y);  // run right
            yield return null;  // wait a frame
        }
        Line(player.transform.position.x > huntress.transform.position.x + 0.5f, "L2 a running jump carries Kael over the Red Huntress");  // landed on her right
        stats.health = 150; stats.lives = 3; stats.UpdateUI();  // heal Kael and give back his lives
        yield return DefeatBoss(huntress);  // defeat her
        Line(huntress.defeated, "L2 Red Huntress defeated");  // she is defeated
        yield return new WaitForSeconds(3f);  // wait 3 seconds
        Line(manager.levelComplete && manager.exitDoor.activeSelf, "L2 exit (broken roof hatch) opens after the boss");  // the exit is open
        yield return Shot("L2-07-exit-open");  // save a picture
        Teleport(player, 86, .2f);  // walk into the exit
        yield return WaitScene("Level3_HallOfStolenVoices", 8);  // wait for Level 3
        Line(SceneManager.GetActiveScene().name == "Level3_HallOfStolenVoices", "L2 exit loads Level 3");  // Level 3 loaded

        // ---------------- LEVEL 3 ----------------
        player = GameObject.FindGameObjectWithTag("Player");  // find Kael
        stats = player.GetComponent<PlayerStats>();  // his stats
        manager = FindObjectOfType<LevelManager>();  // the Level Manager
        var vault = FindObjectOfType<VaultDoor>();  // the vault door
        yield return new WaitForSeconds(1.5f);  // wait a moment
        yield return Shot("L3-01-start");  // save a picture
        Line(manager.objective.Contains("0 / 4"), "L3 objective counts Memory Records (" + manager.objective + ")");  // the objective counts records
        var rising = FindObjectOfType<RisingPlatform>();  // find the moving platform
        Vector3 p0 = rising.transform.position;  // its position
        yield return new WaitForSeconds(1f);  // wait a second
        Line(Vector3.Distance(p0, rising.transform.position) > .3f, "L3 moving platform moves between its points");  // it moved

        var brick = FindObjectOfType<BrickBreak>();  // find the sealed block
        Teleport(player, brick.transform.position.x, .1f);  // stand under it
        player.GetComponent<Rigidbody2D>().velocity = new Vector2(0, 12);  // jump up into it
        yield return new WaitForSeconds(1f);  // wait a second
        Line(brick == null, "L3 jumping into the sealed block from below breaks it");  // it broke
        foreach (var record in FindObjectsOfType<CoinPickup>())  // for every pickup
        {
            if (!record.isMemoryRecord) continue;  // skip normal coins
            Teleport(player, record.transform.position.x, record.transform.position.y - .3f);  // move to the record
            yield return new WaitForSeconds(.4f);  // wait a moment
        }
        Line(vault.recordsFound == 4 && !vault.blocker.enabled, "L3 all 4 Memory Records found and the vault opens (" + vault.recordsFound + ")");  // all 4 records and the vault opened
        yield return Shot("L3-02-records");  // save a picture
        var whisper = FindObjectOfType<FollowerEnemy>();  // find the whisper
        Teleport(player, 52, .2f);  // move near it
        Vector3 w0 = whisper.transform.position;  // its position
        yield return new WaitForSeconds(1f);  // wait a second
        Line(Vector3.Distance(w0, whisper.transform.position) > .2f, "L3 stolen whisper follows Kael");  // it followed Kael

        var collector = FindObjectOfType<Collector>();  // find the Collector
        Teleport(player, 59.5f, .2f);  // move to the vault checkpoint
        yield return new WaitForSeconds(.4f);  // wait a moment
        Line(manager.CurrentCheckpoint != null, "L3 vault checkpoint activates");  // the checkpoint is on
        Teleport(player, 62, .2f);  // move into the vault
        yield return new WaitForSeconds(.5f);  // wait a moment
        var arena = FindObjectOfType<BossArenaTrigger>();  // the arena trigger
        Line(collector.active, "L3 entering the vault starts the Collector fight (Kael at " + player.transform.position + ", trigger " + arena.GetComponent<Collider2D>().bounds + ", boss " + (arena.boss == collector) + " defeated " + collector.defeated + ")");  // the fight started (details help if it fails)
        stats.health = 150; stats.UpdateUI();  // heal Kael
        fightEnd = Time.time + 10; warned = false;  // watch for 10 seconds
        while (Time.time < fightEnd)  // while watching
        {
            if (collector.warning.enabled && !warned) { warned = true; yield return Shot("L3-03-collector-tell"); }  // the first warning: save a picture
            yield return null;  // wait a frame
        }
        Line(warned, "L3 Collector raises his arm and lights his bottle before attacking");  // a warning showed
        stats.health = 150; stats.lives = 3; stats.UpdateUI();  // heal Kael and give back his lives
        yield return DefeatBoss(collector);  // defeat him
        Line(collector.defeated, "L3 Collector defeated");  // he is defeated
        yield return new WaitForSeconds(2.5f);  // wait a moment
        var final = FindObjectOfType<MiraRecording>();  // find the last Memory Record
        Line(final != null, "L3 the Collector drops the last Memory Record");  // it was dropped
        Teleport(player, final.transform.position.x, .2f);  // move to it
        yield return new WaitForSeconds(1f);  // wait a second
        Line(MessageDisplay.instance.messageText.text.Contains("throne room"), "L3 Mira's recording plays as subtitles");  // Mira's recording plays
        yield return Shot("L3-04-recording");  // save a picture
        yield return new WaitForSeconds(12.5f);  // wait for the recording to end
        Line(manager.levelComplete && manager.exitDoor.activeSelf, "L3 exit opens after the recording");  // the exit is open
        yield return Shot("L3-05-exit-open");  // save a picture
        Teleport(player, 79.8f, .2f);  // walk into the exit
        yield return WaitScene("MidgameCutscene", 10);  // wait for the cutscene scene
        Line(SceneManager.GetActiveScene().name == "MidgameCutscene", "L3 exit plays the midgame cutscene");  // the cutscene scene loaded
        var midgame = FindObjectOfType<OpeningCutscene>();  // the cutscene player
        Line(midgame != null && midgame.video.clip != null && midgame.video.clip.name.StartsWith("midgame"), "Midgame cutscene has its video");  // it has the midgame video
        Line(AudioManager.instance == null || !AudioManager.instance.musicSource.isPlaying, "L3 music stops for the midgame cutscene");  // the music stopped
        yield return new WaitForSecondsRealtime(5f);  // wait 5 seconds
        Line(midgame != null && midgame.video.isPlaying, "Midgame cutscene video is playing");  // the video plays
        yield return Shot("C-01-midgame-cutscene");  // save a picture
        yield return WaitScene("Level4_CorruptedSanctuary", 20);  // wait for Level 4
        Line(SceneManager.GetActiveScene().name == "Level4_CorruptedSanctuary", "Midgame cutscene ends and loads Level 4");  // Level 4 loaded

        // ---------------- LEVEL 4 -> 5 ----------------
        yield return new WaitForSeconds(1f);  // wait a second
        var level4 = FindObjectOfType<SixthAwakening.LevelFour.SanctuaryLevel>();  // the Level 4 controller
        Line(FindObjectOfType<Level4Exit>() != null && level4 != null, "L4 exit hook is in the Level 4 scene");  // the exit hook is there
        yield return Shot("L4-01-loaded");  // save a picture
        level4.onCompleted.Invoke();  // finish Level 4 at once
        yield return WaitScene("Level5_MirrorArena", 8);  // wait for Level 5
        Line(SceneManager.GetActiveScene().name == "Level5_MirrorArena", "L4 completion loads Level 5");  // Level 5 loaded

        // ---------------- LEVEL 5 ----------------
        yield return Level5();  // the Level 5 checks

        // ---------------- LEVEL 5 -> 6 ----------------
        yield return WaitScene("Level6_Complete", 8);  // wait for Level 6
        Line(SceneManager.GetActiveScene().name == "Level6_Complete", "L5 exit loads Level 6");  // Level 6 loaded
        yield return new WaitForSeconds(1f);  // wait a second
        yield return Shot("L6-01-loaded");  // save a picture

        // ---------------- MENUS ----------------
        yield return Load("MainMenu");  // load the main menu
        yield return Shot("M-01-main-menu");  // save a picture
        var nav = FindObjectOfType<NavigationController>();  // the menu controller
        nav.ShowLevelSelect();  // open the level list
        yield return new WaitForSecondsRealtime(.3f);  // wait a moment
        Line(nav.levelSelectPanel.activeSelf && !nav.mainPanel.activeSelf, "Menu: Select Level opens the level list");  // the level list shows
        yield return Shot("M-02-level-select");  // save a picture
        int enabledButtons = 0;  // count the buttons that can be pressed
        foreach (var b in nav.levelSelectPanel.GetComponentsInChildren<Button>()) if (b.interactable) enabledButtons++;  // for every button in the list
        Line(enabledButtons == 7, "Menu: Levels 1, 2, 3, 4, 5, 6 and Back are selectable (" + enabledButtons + ")");  // six levels and Back
        Button level3Button = null;  // the Level 3 button
        foreach (var b in nav.levelSelectPanel.GetComponentsInChildren<Button>()) if (b.name.StartsWith("Level 3")) level3Button = b;  // find it
        level3Button.onClick.Invoke();  // press it
        yield return WaitScene("Level3_HallOfStolenVoices", 6);  // wait for Level 3
        Line(SceneManager.GetActiveScene().name == "Level3_HallOfStolenVoices", "Menu: the Level 3 button loads Level 3 directly");  // Level 3 loaded
        Line(FindObjectOfType<PlayerStats>().health == 150 && FindObjectOfType<VaultDoor>().recordsFound == 0, "Menu: a level entered directly starts fresh");  // full health and no records

        // pause
        var pause = FindObjectOfType<PauseResume>();  // the pause script
        pause.SendMessage("Pause");  // pause the game
        yield return new WaitForSecondsRealtime(.3f);  // wait a moment
        Line(PauseResume.paused && Time.timeScale == 0 && pause.PauseScreen.activeSelf, "Pause: Escape menu freezes the game");  // the game is frozen and the pause screen shows
        yield return Shot("M-03-pause");  // save a picture
        pause.Resume();  // resume
        Line(!PauseResume.paused && Time.timeScale == 1, "Pause: Resume unfreezes the game");  // the game runs again

        // game over and retry
        NavigationController.GoToGameOverScene();  // go to the game over screen
        yield return WaitScene("GameOver", 5);  // wait for it
        yield return Shot("M-04-game-over");  // save a picture
        FindObjectOfType<NavigationController>().Retry();  // press Retry
        yield return WaitScene("Level3_HallOfStolenVoices", 6);  // wait for Level 3
        Line(SceneManager.GetActiveScene().name == "Level3_HallOfStolenVoices", "Game Over: Retry reloads the level that was lost");  // Level 3 loaded again

        // the Level 5 button
        yield return Load("MainMenu");  // load the main menu
        nav = FindObjectOfType<NavigationController>();  // the menu controller
        nav.ShowLevelSelect();  // open the level list
        Button level5Button = null;  // the Level 5 button
        foreach (var b in nav.levelSelectPanel.GetComponentsInChildren<Button>()) if (b.name.StartsWith("Level 5")) level5Button = b;  // find it
        level5Button.onClick.Invoke();  // press it
        yield return WaitScene("Level5_MirrorArena", 6);  // wait for Level 5
        Line(SceneManager.GetActiveScene().name == "Level5_MirrorArena", "Menu: the Level 5 button loads Level 5 directly");  // Level 5 loaded

        // "Level selection" on the Level 4 / Level 6 pause screens
        NavigationController.GoToLevelSelect();  // the pause screen's Level selection button
        yield return WaitScene("MainMenu", 5);  // wait for the main menu
        nav = FindObjectOfType<NavigationController>();  // the menu controller
        Line(nav.levelSelectPanel.activeSelf && !nav.mainPanel.activeSelf, "Pause screen 'Level selection' opens the main menu's level list");  // the level list shows

        // the Level 1 button
        yield return Load("MainMenu");  // load the main menu
        nav = FindObjectOfType<NavigationController>();  // the menu controller
        nav.ShowLevelSelect();  // open the level list
        Button level1Button = null;  // the Level 1 button
        foreach (var b in nav.levelSelectPanel.GetComponentsInChildren<Button>()) if (b.name.StartsWith("Level 1")) level1Button = b;  // find it
        level1Button.onClick.Invoke();  // press it
        yield return WaitScene("Level1_ShiftingPrison", 6);  // wait for Level 1
        Line(SceneManager.GetActiveScene().name == "Level1_ShiftingPrison", "Menu: the Level 1 button loads Level 1 directly");  // Level 1 loaded

        // Start Game: opening cutscene, then Level 1
        yield return Load("MainMenu");  // load the main menu
        FindObjectOfType<NavigationController>().StartGame();  // press Start Game
        yield return WaitScene("OpeningCutscene", 5);  // wait for the opening cutscene
        yield return new WaitForSecondsRealtime(4f);  // wait 4 seconds
        yield return Shot("M-05-opening-cutscene");  // save a picture
        yield return WaitScene("Level1_ShiftingPrison", 25);  // wait for Level 1
        Line(SceneManager.GetActiveScene().name == "Level1_ShiftingPrison", "Start Game: opening cutscene plays, then Level 1 loads");  // Level 1 loaded

        Line(errors == 0, "no errors or exceptions during the run (" + errors + ")" + (errors > 0 ? " first: " + firstError : ""));  // no errors in the Console
        report += "COMPLETE\n";  // all checks ran
        File.WriteAllText(Root + "/LAB-LEVELS-CHECKS.txt", report);  // save the report
        EditorApplication.isPlaying = false;  // leave Play Mode
    }

    IEnumerator Level1()  // the Level 1 checks
    {
        yield return Load("Level1_ShiftingPrison");  // load Level 1
        var player = GameObject.FindGameObjectWithTag("Player");  // find Kael
        var stats = player.GetComponent<PlayerStats>();  // his stats
        var manager = FindObjectOfType<LevelManager>();  // the Level Manager
        yield return new WaitForSeconds(.6f);  // wait a moment
        Line(player.GetComponent<PlayerController>().IsGrounded(), "L1 Kael wakes standing in the cell");  // Kael stands in the cell
        Line(stats.healthText.text == "HP 150 / 150" && stats.HealthBar.fillAmount > .99f && stats.livesUI.text.Contains("3"), "L1 uses the shared HUD: health bar full, 3 lives");  // full health and 3 lives shown
        Line(GameObject.Find("Main Camera").GetComponent<CameraFollow>().target == player.transform, "L1 camera follows Kael");  // the camera follows Kael
        Line(MessageDisplay.instance.messageText.text.Contains("ruined cell"), "L1 opening line: Kael wakes in a ruined cell");  // the opening line shows
        var cell = GameObject.Find("Starting cell gate").GetComponent<PrisonGateController>();  // the cell gate
        Line(!cell.isOpen && cell.blockingCollider.enabled, "L1 the cell gate is locked at the start");  // it is locked
        yield return Shot("L1-01-cell");  // save a picture
        yield return new WaitForSeconds(4.5f);  // wait 4.5 seconds
        Line(cell.isOpen && !cell.blockingCollider.enabled, "L1 the cell gate opens by itself after 3 seconds");  // it opened by itself
        Line(manager.objective.Contains("winch"), "L1 objective points to the arena winch (" + manager.objective + ")");  // the objective points to the winch
        yield return Shot("L1-02-cell-open");  // save a picture

        var rising = GameObject.Find("Rising Platform");  // the rising platform
        Vector3 p0 = rising.transform.position;  // its position
        float furthest = 0;  // the furthest it moved
        for (float t = 0; t < 1.5f; t += Time.deltaTime)  // watch for 1.5 seconds
        {
            furthest = Mathf.Max(furthest, Vector3.Distance(p0, rising.transform.position));  // track the distance
            yield return null;  // wait a frame
        }
        Line(furthest > .2f, "L1 rising platform moves between its points (" + furthest.ToString("0.00") + ")");  // it moved

        var spikes = GameObject.Find("Spike Bed");  // the spike bed
        int before = stats.health;  // health before
        Teleport(player, spikes.transform.position.x, spikes.transform.position.y + .6f);  // drop Kael on it
        yield return new WaitForSeconds(1f);  // wait a second
        Line(stats.health < before && player.transform.position.y > -1.5f, "L1 the spike bed hurts and sends Kael back (" + before + " -> " + stats.health + ")");  // it hurt and sent Kael back

        var climb = GameObject.Find("Climb Checkpoint");  // the climb checkpoint
        Teleport(player, climb.transform.position.x, climb.transform.position.y);  // move to it
        yield return new WaitForSeconds(.5f);  // wait a moment
        Line(manager.CurrentCheckpoint == climb, "L1 climb checkpoint activates");  // it is on
        yield return Shot("L1-03-climb");  // save a picture

        var arenaGate = GameObject.Find("Arena Gate").GetComponent<PrisonGateController>();  // the arena gate
        Line(!arenaGate.isOpen && arenaGate.blockingCollider.enabled, "L1 the arena gate is shut until the winch is pulled");  // it is shut
        var winch = FindObjectOfType<PrisonWinch>();  // the winch
        Teleport(player, winch.transform.position.x - .4f, -1.2f);  // stand next to it
        yield return new WaitForSeconds(.5f);  // wait a moment
        Line(MessageDisplay.instance.messageText.text.Contains("Press E"), "L1 standing at the winch shows the E prompt");  // the E hint shows
        yield return Shot("L1-04-winch");  // save a picture
        winch.Pull();  // pull it
        yield return new WaitForSeconds(3f);  // wait 3 seconds
        Line(arenaGate.isOpen && !arenaGate.blockingCollider.enabled, "L1 pulling the winch opens the arena gate");  // the arena gate opened

        var gaoler = FindObjectOfType<IronGaoler>();  // the Iron Gaoler
        Teleport(player, 34.6f, -1.2f);  // move into the arena
        yield return new WaitForSeconds(.6f);  // wait a moment
        Line(gaoler.active && gaoler.bossHud.activeSelf, "L1 entering the arena starts the Iron Gaoler fight and shows the boss health frame");  // the fight started and his health bar shows
        Line(gaoler.healthText.text == "HP 300 / 300", "L1 boss bar shows the Gaoler's health (" + gaoler.healthText.text + ")");  // 300 health shown
        float holdX = gaoler.transform.position.x;  // where he stands while his opening line shows
        gaoler.TakeHit(28);  // a sword hit while he is still talking
        yield return new WaitForSeconds(2f);  // wait 2 seconds (the line is still on the scroll)
        Line(MessageDisplay.IsShowing() && gaoler.holding && !gaoler.warning.enabled && Mathf.Abs(gaoler.transform.position.x - holdX) < .05f && gaoler.health == 300, "L1 the Gaoler holds still (no attacks, no damage) while his opening line is on screen");  // he waited
        float arenaWidth = GameObject.Find("Exit Gate").transform.position.x - GameObject.Find("Arena Gate").transform.position.x;  // distance between the two gates
        Line(arenaWidth > 17f, "L1 the boss arena is wide (" + arenaWidth.ToString("0.0") + " units between the gates)");  // the arena is big
        bool warned = false, swing = false, sweep = false, hurt = false;  // what was seen
        float end = Time.time + 26;  // watch for 26 seconds (he reads, walks over, then attacks)
        while (Time.time < end && !(swing && sweep && hurt))  // until everything was seen
        {
            if (gaoler.warning.enabled && !warned) { warned = true; yield return Shot("L1-05-gaoler-warning"); }  // the first warning: save a picture
            var st = gaoler.anim.GetCurrentAnimatorStateInfo(0);  // his current animation
            if (gaoler.warning.enabled && st.IsName("attack")) swing = true;  // a heavy swing
            if (gaoler.warning.enabled && st.IsName("lowSweep")) sweep = true;  // a low sweep
            if (stats.health < 150) hurt = true;  // Kael was hurt
            stats.lives = 3;  // keep Kael's lives
            yield return null;  // wait a frame
        }
        Line(warned, "L1 the Gaoler shows a floor warning before attacking");  // a warning showed
        Line(swing && sweep, "L1 the Gaoler alternates heavy swing and low sweep (swing " + swing + ", sweep " + sweep + ")");  // both attacks were used
        Line(hurt, "L1 the Gaoler's attacks can hurt Kael");  // Kael was hurt
        end = Time.realtimeSinceStartup + 90;  // give up after 90 seconds
        while (!gaoler.defeated && Time.realtimeSinceStartup < end)  // until he is defeated
        {
            stats.health = 150; stats.lives = 3; stats.UpdateUI();  // keep Kael alive
            if (gaoler.vulnerable) gaoler.TakeHit(40);  // open: hit him
            yield return new WaitForSeconds(.25f);  // wait a quarter of a second
        }
        Line(gaoler.defeated, "L1 Iron Gaoler defeated");  // he is defeated
        yield return new WaitForSeconds(3f);  // wait 3 seconds
        var exitGate = GameObject.Find("Exit Gate").GetComponent<PrisonGateController>();  // the exit gate
        Line(exitGate.isOpen && manager.levelComplete && manager.exitDoor.activeSelf, "L1 the exit gate opens after the Gaoler falls");  // it opened
        yield return new WaitForSeconds(2f);  // wait 2 seconds
        Line(MessageDisplay.instance.messageText.text.Contains("chain on his wrist"), "L1 Kael glimpses the chain on his wrist");  // the chain vision shows
        yield return Shot("L1-06-exit-open");  // save a picture
        Teleport(player, manager.exitDoor.transform.position.x, manager.exitDoor.transform.position.y);  // walk into the exit
        yield return WaitScene("Level2_BurningRooftops", 8);  // wait for Level 2
        Line(SceneManager.GetActiveScene().name == "Level2_BurningRooftops", "L1 exit loads Level 2");  // Level 2 loaded
    }

    IEnumerator Level5()  // the Level 5 checks
    {
        var player = GameObject.FindGameObjectWithTag("Player");  // find Kael
        var pc = player.GetComponent<PlayerController>();  // his controller
        var stats = player.GetComponent<PlayerStats>();  // his stats
        var manager = FindObjectOfType<LevelManager>();  // the Level Manager
        var seal = FindObjectOfType<VaultDoor>();  // the mirror seal
        yield return new WaitForSeconds(1.5f);  // wait a moment
        yield return Shot("L5-01-start");  // save a picture
        Line(pc.IsGrounded(), "L5 Kael spawns standing in the hall of mirrors");  // Kael stands in the hall
        Line(stats.healthText.text == "HP 150 / 150", "L5 Kael starts with 150 HP");  // 150 health
        Line(manager.objective.Contains("0 / 3") && manager.objective.Contains("Truth Shards"), "L5 objective counts Truth Shards (" + manager.objective + ")");  // the objective counts Truth Shards

        // the reflection walks with Kael, then stops and watches him
        var reflection = FindObjectOfType<MirrorReflection>();  // the reflection
        Teleport(player, 8, .2f);  // move Kael
        yield return new WaitForSeconds(.3f);  // wait a moment
        Line(Mathf.Abs(reflection.transform.position.x - 8) < .3f, "L5 Kael's reflection walks with him inside the mirrors");  // the reflection follows him
        yield return new WaitForSeconds(.5f);  // wait a moment
        yield return Shot("L5-02a-reflection-walks");  // save a picture
        Teleport(player, 17, .2f);  // move past the stop point
        yield return new WaitForSeconds(.4f);  // wait a moment
        Line(reflection.stopped && MessageDisplay.instance.messageText.text.Contains("watching"), "L5 the reflection stops and watches Kael");  // the reflection stops and watches
        yield return Shot("L5-02b-reflection-stops");  // save a picture
        Teleport(player, 22, .2f);  // move to the checkpoint
        yield return new WaitForSeconds(.4f);  // wait a moment
        Line(manager.CurrentCheckpoint != null, "L5 checkpoint before the reflective platforms activates");  // it is on

        // phantom platform: vanishes, then comes back
        var phantom = FindObjectOfType<PhantomPlatform>();  // the phantom platform
        float end = Time.time + 8;  // give up after 8 seconds
        while (phantom.IsSolid() && Time.time < end) yield return null;  // wait until it vanishes
        bool vanished = !phantom.IsSolid();  // it vanished
        yield return Shot("L5-03-phantom-platform");  // save a picture
        end = Time.time + 6;  // give up after 6 seconds
        while (!phantom.IsSolid() && Time.time < end) yield return null;  // wait until it comes back
        Line(vanished && phantom.IsSolid(), "L5 phantom platform flickers, vanishes and comes back");  // it vanished and came back
        var rising = FindObjectOfType<RisingPlatform>();  // the drifting platform
        Vector3 p0 = rising.transform.position;  // its position
        yield return new WaitForSeconds(1f);  // wait a second
        Line(Vector3.Distance(p0, rising.transform.position) > .3f, "L5 drifting mirror platform moves between its points");  // it moved

        // break the three cracked mirrors and collect the Truth Shards
        int broken = 0;  // mirrors broken
        bool flashed = false;  // a flash was seen
        foreach (var brick in FindObjectsOfType<BrickBreak>())  // for every cracked mirror
        {
            Vector3 b = brick.transform.position;  // its position
            Teleport(player, b.x, b.y - 2.7f);  // stand under it
            player.GetComponent<Rigidbody2D>().velocity = new Vector2(0, 12);  // jump up into it
            for (int f = 0; f < 10; f++)  // watch for a second
            {
                yield return new WaitForSeconds(.1f);  // wait a moment
                if (TruthFlash.instance.IsShowing()) flashed = true; //Kael often catches the shard on the way up
            }
            if (brick == null) broken++;  // it broke
        }
        Line(broken == 3, "L5 jumping into the cracked mirrors breaks all three (" + broken + ")");  // all three broke
        foreach (var shard in FindObjectsOfType<CoinPickup>())  // for every pickup
        {
            if (!shard.isMemoryRecord) continue;  // skip normal coins
            Teleport(player, shard.transform.position.x, shard.transform.position.y - .3f);  // move to the shard
            yield return new WaitForSeconds(.3f);  // wait a moment
            if (TruthFlash.instance.IsShowing()) flashed = true;  // a flash shows
            yield return new WaitForSeconds(.3f);  // wait a moment
        }
        Line(flashed, "L5 a Truth Shard flashes the real throne room");  // a flash was seen
        Line(seal.recordsFound == 3 && !seal.blocker.enabled, "L5 three Truth Shards open the mirror seal (" + seal.recordsFound + ")");  // three shards and the seal opened
        yield return Shot("L5-04-seal-open");  // save a picture

        // the Mirror Shade walks Kael's path a moment later
        var shade = FindObjectOfType<MirrorShade>();  // the Mirror Shade
        Vector3 s0 = shade.transform.position;  // its position
        for (float x = 51; x < 58; x += .5f)  // walk Kael right in small steps
        {
            Teleport(player, x, .1f);  // move Kael
            yield return new WaitForSeconds(.12f);  // wait a moment
        }
        yield return new WaitForSeconds(.3f);  // wait a moment
        Line(shade.transform.position.x - s0.x > .5f && shade.transform.position.x < player.transform.position.x - 1, "L5 Mirror Shade follows Kael's path a moment behind him (" + shade.transform.position.x.ToString("0.0") + " vs " + player.transform.position.x.ToString("0.0") + ")");  // the Shade moved and stays behind Kael
        yield return Shot("L5-05-shade");  // save a picture

        // the Mirror Knight
        var knight = FindObjectOfType<MirrorKnight>();  // the Mirror Knight
        Teleport(player, 68.6f, .2f);  // move to the arena door
        yield return new WaitForSeconds(.4f);  // wait a moment
        Teleport(player, 72, .2f);  // move into the arena
        yield return new WaitForSeconds(.5f);  // wait a moment
        Line(knight.active && knight.bossHud.activeSelf && knight.healthText.text == "HP 300 / 300", "L5 entering the arena starts the Mirror Knight fight (300 HP bar)");  // the fight started with 300 health
        int hpBefore = knight.health;  // his health before
        knight.TakeHit(40);  // hit him
        Line(knight.health < hpBefore, "L5 the knight can be hit at any time, like the Level 4 and 6 bosses");  // damage even when he is not recovering

        bool echoStrike = false, recovered = false;  // what was seen
        end = Time.time + 8;  // give up after 8 seconds
        while (Time.time < end && !echoStrike)  // until he copies a strike
        {
            Teleport(player, knight.transform.position.x - 2.2f, .1f);  // stand near him
            pc.lastAttackTime = Time.time;  // pretend Kael just struck
            yield return new WaitForSeconds(.15f);  // wait a moment
            if (knight.warning.enabled && knight.attackType == 0) echoStrike = true;  // he copies the strike
        }
        Line(echoStrike, "L5 the knight copies Kael's strike after a blue floor warning");  // the strike was copied
        yield return Shot("L5-06-echo-strike");  // save a picture
        end = Time.time + 3;  // give up after 3 seconds
        while (Time.time < end && !recovered) { if (knight.vulnerable) recovered = true; yield return null; }  // wait until he is open
        Line(recovered, "L5 the knight stops to recover after its echo (open to strikes)");  // he recovered

        bool echoLeap = false;  // not seen yet
        end = Time.time + 8;  // give up after 8 seconds
        while (Time.time < end && !echoLeap)  // until he copies a jump
        {
            pc.lastJumpTime = Time.time;  // pretend Kael just jumped
            yield return new WaitForSeconds(.15f);  // wait a moment
            if (knight.warning.enabled && knight.attackType == 1) echoLeap = true;  // he copies the jump
        }
        Line(echoLeap, "L5 the knight copies Kael's jump with a leap onto his spot");  // the jump was copied

        stats.health = 150; stats.UpdateUI();  // heal Kael
        bool hurt = false;  // not hurt yet
        end = Time.time + 10;  // give up after 10 seconds
        while (Time.time < end && !hurt) { if (stats.health < 150) hurt = true; yield return null; }  // wait until Kael is hurt
        Line(hurt, "L5 the knight's attacks can hurt Kael");  // Kael was hurt
        stats.health = 150; stats.lives = 3; stats.UpdateUI();  // heal Kael and give back his lives

        knight.health = 149;  // below half health
        yield return new WaitForSeconds(.3f);  // wait a moment
        Line(knight.flashShown && TruthFlash.instance.IsShowing(), "L5 at half health a flash of the real throne room interrupts the fight");  // the throne room flash shows
        yield return Shot("L5-07-throne-flash");  // save a picture
        yield return DefeatBoss(knight);  // defeat him
        Line(knight.defeated, "L5 Mirror Knight defeated");  // he is defeated
        yield return new WaitForSeconds(3f);  // wait 3 seconds
        Line(manager.levelComplete && manager.exitDoor.activeSelf, "L5 the mirror portal opens after the knight shatters");  // the portal opened
        yield return Shot("L5-08-exit-open");  // save a picture
        Teleport(player, 88, .2f);  // walk into the portal
    }

    void RunCheckSetup()  // checks the Build Settings
    {
        Line(EditorBuildSettings.scenes.Length == 12 && EditorBuildSettings.scenes[0].path.EndsWith("MainMenu.unity"), "Build Settings start with the main menu (" + EditorBuildSettings.scenes.Length + " scenes)");  // 12 scenes, starting with the main menu
    }
}
#endif  // end of the editor-only part
