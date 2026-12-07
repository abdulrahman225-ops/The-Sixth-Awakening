#if UNITY_EDITOR  // only compiled inside the editor
using System;  // gives access to basic C# types (Action, Math, Exception)
using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.IO;  // lets the script read and write files
using UnityEngine;  // gives access to Unity's classes
using UnityEditor;  // gives access to the Unity editor's classes

namespace SixthAwakening.Finale  // the Level 6 namespace
{
    // Play Mode checks for the two Level 6 cutscenes. Started by GameTestsRunner; writes Documentation/TestResults/CUTSCENE-CHECKS.txt
    // and saves a frame of each video to Previews/cutscene-*.png.
    public sealed class CutsceneChecks : MonoBehaviour  // the cutscene checks
    {
        const string Root = "Documentation/TestResults";  // folder of the results
        FinalLevel f;  // the Level 6 controller
        string report = "";  // the report text

        void Check(bool condition, string text)  // writes one result; a failure stops the checks
        {
            report += (condition ? "PASS " : "FAIL ") + text + "\n";  // PASS or FAIL and the text
            File.WriteAllText(Root + "/CUTSCENE-CHECKS.txt", report);  // save the report
            if (!condition)  // it failed
            {
                if (f && f.Cutscenes)  // a cutscene is attached
                {
                    f.Cutscenes.Skip();  // skip it
                }

                Time.timeScale = 1;  // normal game speed
                EditorApplication.isPlaying = false;  // leave Play Mode
                throw new Exception(text);  // stop the checks
            }
        }

        // Saves the current screen; returns true when the centre is neither black nor the magenta "not drawn" colour.
        IEnumerator Grab(string name, Action<bool> result)  // a coroutine that captures the screen
        {
            bool ok = false;  // not drawn yet
            for (int attempt = 0; attempt < 40 && !ok; attempt++)  // try up to 40 frames
            {
                yield return new WaitForEndOfFrame();  // wait until the frame is drawn
                var tex = ScreenCapture.CaptureScreenshotAsTexture();  // capture the screen
                Color c = tex.GetPixel(tex.width / 2, tex.height / 2), c2 = tex.GetPixel(tex.width / 3, tex.height / 2);  // the pixel in the centre and one to the left
                bool magenta = c.r > .95f && c.g < .05f && c.b > .95f;  // is it magenta?
                ok = !magenta && (c.r + c.g + c.b > .06f || c2.r + c2.g + c2.b > .06f);  // drawn when it is not magenta and not black
                if (ok)  // drawn
                {
                    Directory.CreateDirectory(Root + "/Previews");  // make sure the Previews folder exists
                    File.WriteAllBytes(Root + "/Previews/" + name + ".png", tex.EncodeToPNG());  // save the picture
                }

                Destroy(tex);  // free the capture
                if (!ok)  // not drawn
                {
                    yield return null;  // wait a frame
                }
            }

            result(ok);  // report the result
        }

        IEnumerator Start()  // the checks run as a coroutine
        {
            yield return new WaitForSecondsRealtime(.5f);  // wait for the scene to start
            f = FindObjectOfType<FinalLevel>();  // find the Level 6 controller
            f.SuppressSceneChanges = true;  // no scene changes during the checks
            f.testInput = false; // cutscenes are skipped for automated input, so test with live input (no keys pressed)
            var c = f.Cutscenes;  // the cutscene player
            Check(c != null, "cutscene player is attached to the Level 6 controller");  // check it is attached
            Check(Resources.Load<UnityEngine.Video.VideoClip>("Cutscenes/" + CutscenePlayer.Awakening) && Resources.Load<UnityEngine.Video.VideoClip>("Cutscenes/" + CutscenePlayer.LastChain), "both cutscene videos import as video clips");  // check both videos load

            // 1. Defeating the Dream Sovereign plays "The Awakening", then Stage 3 starts.
            f.BeginStage(2);  // start the first boss fight
            yield return null;  // wait a frame
            f.BossHit(9999);  // defeat the boss
            Check(f.Stage == 3 && c.Playing && c.Current == CutscenePlayer.Awakening, "defeating the Dream Sovereign starts The Awakening");  // the cutscene starts
            Check(Time.timeScale == 0 && f.CutscenePlaying, "gameplay is frozen while the cutscene plays");  // the game is frozen
            float waited = 0;  // time waited
            while (!c.Video.isPlaying && waited < 8)  // until the video plays, up to 8 seconds
            {
                waited += Time.unscaledDeltaTime;  // count the time
                yield return null;  // wait a frame
            }

            Check(c.Video.isPlaying, "The Awakening video is playing");  // the video plays
            yield return new WaitForSecondsRealtime(4f);  // wait 4 seconds
            bool drawn = false;  // not drawn yet
            yield return Grab("cutscene-awakening", ok => drawn = ok);  // capture the screen
            Check(drawn, "The Awakening is visible on screen");  // the video is visible
            Check(c.Sound.isPlaying, "The Awakening has audio playing");  // the audio plays
            float stageTime = f.StageTime;  // the stage time
            Check(stageTime < .01f, "Stage 3 timer does not run during the cutscene");  // the stage timer is stopped
            float end = Time.realtimeSinceStartup + 20;  // give up after 20 seconds
            while (c.Playing && Time.realtimeSinceStartup < end)  // while the cutscene plays
            {
                yield return null;  // wait a frame
            }

            Check(!c.Playing && Time.timeScale == 1 && !f.CutscenePlaying && f.Stage == 3, "The Awakening plays to the end and returns to Stage 3");  // back to Stage 3 after the cutscene
            yield return new WaitForSecondsRealtime(.5f);  // wait half a second
            Check(f.StageTime > 0, "Stage 3 resumes after the cutscene");  // the stage timer runs again

            // 2. Retrying Stage 3 does not replay the cutscene.
            f.Retry();  // retry Stage 3
            Check(!c.Playing, "retrying Stage 3 does not replay The Awakening");  // the cutscene does not play again

            // 3. The rescue plays "The Last Chain"; skipping it ends the level.
            f.BeginStage(6);  // go to the last stage
            yield return null;  // wait a frame
            foreach (var chain in f.chains)  // for every chain
            {
                chain.Hit(999);  // break it
            }

            f.Player.position = new Vector2(114, .12f);  // put Mira next to Kael
            yield return new WaitForSecondsRealtime(.3f);  // wait a moment
            f.Interact();  // press E
            Check(f.Won && c.Playing && c.Current == CutscenePlayer.LastChain, "rescuing Kael starts The Last Chain");  // the ending cutscene starts
            waited = 0;  // reset the wait
            while (!c.Video.isPlaying && waited < 8)  // until the video plays, up to 8 seconds
            {
                waited += Time.unscaledDeltaTime;  // count the time
                yield return null;  // wait a frame
            }

            yield return new WaitForSecondsRealtime(7f);  // wait 7 seconds
            yield return Grab("cutscene-last-chain", ok => drawn = ok);  // capture the screen
            Check(drawn, "The Last Chain is visible on screen");  // the video is visible
            c.Skip();  // skip the cutscene
            Check(!c.Playing && Time.timeScale == 1, "skipping ends the cutscene and unfreezes the game");  // the cutscene ends and the game runs again
            Check(f.EndingAge >= 12, "after The Last Chain the level goes straight to the victory scene");  // the level ends
            report += "COMPLETE: both cutscenes play in Level 6. The victory scene load is suppressed during this check.\n";  // all checks passed
            File.WriteAllText(Root + "/CUTSCENE-CHECKS.txt", report);  // save the report
            EditorApplication.isPlaying = false;  // leave Play Mode
        }
    }
}
#endif  // end of the editor-only part
