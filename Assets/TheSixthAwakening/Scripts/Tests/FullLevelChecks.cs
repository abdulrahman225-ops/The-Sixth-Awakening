#if UNITY_EDITOR  // only compiled inside the editor
using System;  // gives access to basic C# types (Action, Math, Exception)
using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.IO;  // lets the script read and write files
using UnityEngine;  // gives access to Unity's classes
using UnityEditor;  // gives access to the Unity editor's classes

namespace SixthAwakening.Finale  // the Level 6 namespace
{
    public sealed class FullLevelChecks : MonoBehaviour  // the Level 6 checks
    {
        private FinalLevel f;  // the Level 6 controller
        private string report = "";  // the report text
        private const string Root = "Documentation/TestResults";  // folder of the results
        void Check(bool condition, string text)  // writes one result; a failure stops the checks
        {
            report += (condition ? "PASS " : "FAIL ") + text + "\n";  // PASS or FAIL and the text
            File.WriteAllText(Root + "/LEVEL6-CHECKS.txt", report);  // save the report
            if (!condition)  // it failed
            {
                EditorApplication.isPlaying = false;  // leave Play Mode
                throw new Exception(text);  // stop the checks
            }
        }

        IEnumerator Capture(string name)  // saves a picture of the screen
        {
            yield return new WaitForSeconds(.4f);  // wait a moment
            yield return new WaitForEndOfFrame();  // wait until the frame is drawn
            Directory.CreateDirectory(Root + "/Previews");  // make sure the Previews folder exists
            ScreenCapture.CaptureScreenshot(Root + "/Previews/" + name + ".png");  // save the picture
            yield return new WaitForSeconds(.15f);  // wait for it to be written
        }

        IEnumerator Start()  // the checks run as a coroutine
        {
            yield return new WaitForSeconds(.5f);  // wait for the scene to start
            f = FindObjectOfType<FinalLevel>();  // find the Level 6 controller
            f.testInput = true;  // the checks control the input
            f.SuppressSceneChanges = true;  // no scene changes during the checks
            Check(f.Stage == 1 && f.Health == f.MaximumHealth, "six-stage controller starts with full health");  // stage 1 with full health
            Check(f.art.approach.visual.GetComponent<FinaleSpriteAlignment>() && f.realBoss.GetComponent<FinaleSpriteAlignment>(), "player and Veyr have local foot-aligned animation frames");  // the player and Veyr have foot alignment
            Check(FindObjectOfType<MiraMessagePanel>() != null, "Mira parchment message panel is connected");  // Mira's message panel exists
            foreach (var cp in FindObjectsOfType<LevelCheckpoint>())  // for every checkpoint
            {
                Check(cp.GetComponent<SpriteRenderer>().sprite.name.Contains("checkpoint-sign"), "checkpoint uses generated awakening sign art");  // it uses the checkpoint sign picture
            }

            f.BeginStage(4);  // go to stage 4 (Mira)
            Check(f.Health == 400, "Mira retains 400 maximum health");  // Mira has 400 health
            f.Player.position = new Vector2(98, .1f);  // put her at the start of the room
            float reachEnd = Time.time + 8;  // give up after 8 seconds
            while (f.Player.position.x < 109 && Time.time < reachEnd && !f.Dead)  // until she reaches the gold seal
            {
                f.inputX = 1;  // walk right
                if (f.Grounded)  // on the floor
                {
                    f.inputJump = true;  // jump
                }

                yield return null;  // wait a frame
            }

            f.inputX = 0;  // stop
            Check(f.Player.position.x >= 109 && !f.Dead, "Mira can jump past low red hazards to the gold seal");  // she reached it alive
            f.BeginStage(5);  // go to stage 5 (the final boss)
            f.Player.position = f.BossBody.position + new Vector2(-2, .1f);  // put the player left of Veyr
            yield return new WaitForSeconds(.25f);  // wait a moment
            float otherSide = f.BossBody.position.x + 2;  // the other side of Veyr
            reachEnd = Time.time + 6;  // give up after 6 seconds
            while (f.Player.position.x < otherSide && Time.time < reachEnd && !f.Dead)  // until she reaches it
            {
                f.inputX = 1;  // walk right
                if (f.Grounded)  // on the floor
                {
                    f.inputJump = true;  // jump
                }

                yield return null;  // wait a frame
            }

            f.inputX = 0;  // stop
            Check(f.Player.position.x >= otherSide && !f.Dead, "jump clears solid Veyr and reaches far-side shield conduit");  // she jumped over Veyr
            yield return Capture("polish-boss-clearance");  // save a picture
            f.BeginStage(1);  // back to stage 1
            Check(f.projectilePrefab && f.hud && f.engineNodes.Length == 3 && f.chains.Length == 3, "HUD, projectile prefab, engine and rescue references assigned");  // all references are set
            yield return WalkStageOne();  // walk through stage 1
            Check(f.Stage == 2, "Stage 1 hazards and gaps traversed into boss encounter");  // the first boss fight started
            yield return Capture("02-physical-boss");  // save a picture
            f.BeginStage(2);  // start the first boss fight
            f.Player.position = f.BossBody.position + new Vector2(-2, .1f);  // put the player left of Veyr
            f.inputX = 1;  // walk right into him
            yield return new WaitForSeconds(.8f);  // for 0.8 seconds
            f.inputX = 0;  // stop
            Check(f.Player.position.x < f.BossBody.position.x && f.PlayerCollider.Distance(f.BossCollider).distance > -.04f, "player walks into solid Veyr body without crossing or overlapping");  // the player stopped at his side and did not pass through
            f.BeginStage(2);  // start the fight again
            f.Player.position = f.BossBody.position + new Vector2(-1.7f, .1f);  // put the player close to Veyr
            yield return new WaitForSeconds(.25f);  // wait a moment
            int before = f.BossHealth;  // the boss health before
            f.Attack();  // strike
            yield return new WaitForSeconds(.08f);  // wait a moment
            Check(f.BossHealth == before, "sword windup does not apply instant distance damage");  // no damage before the sword swings
            yield return new WaitForSeconds(.45f);  // wait for the swing
            Check(before - f.BossHealth == 28, "active hitbox damages boss exactly once per swing");  // one hit of 28
            f.BeginStage(2);  // start the fight again
            f.Player.position = f.BossBody.position + new Vector2(-5, .1f);  // put the player far away
            yield return new WaitForSeconds(.2f);  // wait a moment
            before = f.BossHealth;  // the boss health before
            f.Attack();  // strike
            yield return new WaitForSeconds(.6f);  // wait for the swing
            Check(f.BossHealth == before, "out-of-range attack misses");  // no damage from far away
            f.BeginStage(2);  // start the fight again
            f.Player.position = f.BossBody.position + new Vector2(-1.8f, .1f);  // put the player close to Veyr
            f.inputX = -1;  // step left (facing away)
            yield return new WaitForSeconds(.07f);  // for a moment
            f.inputX = 0;  // stop
            yield return new WaitForSeconds(.1f);  // wait a moment
            before = f.BossHealth;  // the boss health before
            f.Attack();  // strike
            yield return new WaitForSeconds(.6f);  // wait for the swing
            Check(f.BossHealth == before, "backward-facing attack misses");  // no damage when facing away
            f.BeginStage(2);  // start the fight again
            f.Player.position = f.BossBody.position + new Vector2(-1.8f, .1f);  // put the player close to Veyr
            float timeout = Time.time + 7;  // give up after 7 seconds
            while (f.ParryCount == 0 && Time.time < timeout)  // until a parry works
            {
                f.inputX = 0;  // stand still
                if (f.BossPhase == 1 && f.Pattern == 0 && f.BossTimer < .16f)  // the slash is about to land
                {
                    f.inputParry = true;  // parry
                }

                yield return null;  // wait a frame
            }

            Check(f.ParryCount > 0 && f.BossPhase == 3, "timed frontal parry staggers the boss");  // the parry stunned the boss
            f.BeginStage(2);  // start the fight again
            yield return new WaitForSeconds(.8f);  // wait a moment
            int hp = f.Health;  // health before
            f.Hurt(12, f.Player.position + Vector2.right);  // hit from the right
            f.Hurt(12, f.Player.position + Vector2.right);  // hit again at once
            Check(f.Health == hp - 12, "damage immunity prevents repeated overlapping damage");  // only the first hit counts
            yield return new WaitForSeconds(.25f);  // wait a moment
            Check(f.Player.velocity.x < 0 || f.Player.position.x < 48, "hit reaction applies knockback");  // the player was pushed left
            yield return new WaitForSeconds(.7f);  // wait for the immunity to end
            Vector2 position = f.Player.position;  // position before
            float stamina = f.Stamina;  // energy before
            f.TogglePause();  // pause
            f.inputAttack = true;  // try to strike
            yield return new WaitForSecondsRealtime(.3f);  // wait 0.3 real seconds
            Check(Vector2.Distance(position, f.Player.position) < .01f && Mathf.Abs(f.Stamina - stamina) < .01f, "pause freezes movement and stamina");  // nothing moved or changed
            f.TogglePause();  // unpause
            f.BeginStage(2);  // start the fight again
            yield return Fight();  // fight with the sword
            Check(f.Stage == 3, "actual sword combat defeats Dream Sovereign and starts collapse");  // the boss was defeated
            yield return Capture("03-collapse");  // save a picture
            yield return Escape();  // run through the collapse
            Check(f.Stage == 4, "timed playable collapse reaches real throne room");  // the throne room was reached
            yield return Capture("04-mira");  // save a picture
            yield return MoveTo(97);  // walk to the first seal
            f.Interact();  // press E
            Check(f.SealOne, "Mira activates first seal");  // the first seal is taken
            yield return MoveTo(102.2f);  // walk to the ward
            int ward = f.WardHealth;  // ward health before
            f.Shoot();  // fire a bolt
            yield return new WaitForSeconds(.5f);  // wait for it
            Check(f.WardHealth < ward && f.ShotsHit > 0, "Mira projectile physically hits the dream residue");  // the bolt hit the ward
            timeout = Time.time + 8;  // give up after 8 seconds
            while (f.WardHealth > 0 && Time.time < timeout)  // until the ward is broken
            {
                f.inputAttack = true;  // strike
                yield return null;  // wait a frame
            }

            Check(f.WardHealth == 0, "melee breaks the remaining residue");  // the ward is broken
            yield return MoveTo(108);  // walk to the second seal
            f.Interact();  // press E
            Check(f.SealTwo, "second seal requires destroyed residue");  // the second seal is taken
            yield return MoveTo(114);  // walk to Kael
            f.Interact();  // press E
            Check(f.Stage == 5, "Stage 4 automatically unlocks final Veyr fight");  // the final boss fight started
            yield return Capture("05-engine-battle");  // save a picture
            before = f.BossHealth;  // boss health before
            f.BossHit(28);  // hit him
            Check(before - f.BossHealth == 5, "engine conduits shield the real Veyr");  // the engines' shield cuts the damage to 5
            // Reposition to isolate each conduit while exercising the same live attack hitbox.
            foreach (var node in f.engineNodes)  // for every engine conduit
            {
                f.Player.position = new Vector2(node.transform.position.x - 1.2f, .1f);  // put the player next to it
                f.inputX = 1;  // step right (to face it)
                yield return new WaitForSeconds(.03f);  // for a moment
                f.inputX = 0;  // stop
                timeout = Time.time + 6;  // give up after 6 seconds
                while (node.health > 0 && Time.time < timeout && !f.Dead)  // until it is broken
                {
                    f.inputAttack = true;  // strike
                    if (f.BossPhase == 1 && f.Pattern == 0 && f.BossTimer < .16f)  // the slash is about to land
                    {
                        f.inputParry = true;  // parry
                    }

                    yield return null;  // wait a frame
                }

                Check(node.health == 0, "engine conduit broken through combat: " + node.transform.position.x);  // it is broken
            }

            Check(f.EnginesRemaining == 0, "all conduits remove Veyr's shield");  // no engines left
            before = f.BossHealth;  // boss health before
            f.BossHit(28);  // hit him
            Check(before - f.BossHealth >= 28, "unshielded Veyr takes full damage");  // full damage now
            yield return Fight();  // fight with the sword
            Check(f.Stage == 6, "defeating real Veyr begins last-chain rescue");  // the last stage started
            yield return Capture("06-rescue");  // save a picture
            foreach (var chain in f.chains)  // for every chain
            {
                f.Player.position = new Vector2(chain.transform.position.x - 1.2f, .1f);  // put the player next to it
                f.inputX = 1;  // step right (to face it)
                yield return new WaitForSeconds(.03f);  // for a moment
                f.inputX = 0;  // stop
                timeout = Time.time + 7;  // give up after 7 seconds
                while (chain.health > 0 && Time.time < timeout && !f.Dead)  // until it is broken
                {
                    if (chain.transform.position.y > 2 && f.Grounded)  // a high chain: jump
                    {
                        f.inputJump = true;  // jump
                    }

                    f.inputAttack = true;  // strike
                    yield return null;  // wait a frame
                }

                Check(chain.health == 0, "rescue chain broken: " + chain.transform.position.x);  // it is broken
            }

            yield return MoveTo(114);  // walk to Kael
            f.Interact();  // press E
            Check(f.Won && f.ChainsRemaining == 0, "all chains and final interaction complete the rescue");  // the rescue is complete
            int finalScore = f.Score;  // the score
            int finalLives = f.Lives;  // the lives
            f.Interact();  // press E again
            f.Retry();  // try to retry
            f.Kill("should be ignored after rescue");  // try to die
            Check(f.Won && f.Score == finalScore && f.Lives == finalLives, "rescue completion is one-shot and cannot be retried or killed");  // nothing changed after winning
            yield return Capture("06-ending");  // save a picture
            Check(f.AudioEvents > 20 && f.AudioPeak > 0, "sound effects and ambience produce audio output");  // sounds were played
            f.BeginStage(1);  // back to stage 1
            f.SetCheckpoint(new Vector2(10, .65f));  // save a checkpoint
            f.Player.position = new Vector2(10, -6);  // drop the player below the level
            yield return new WaitForSeconds(.2f);  // wait a moment
            Check(Mathf.Abs(f.Player.position.x - 10) < .1f && f.Player.position.y > 0, "fall returns to the latest checkpoint");  // back at the checkpoint
            int lives = f.Lives;  // lives before
            f.Kill("QA death");  // die
            Check(f.Dead && f.Lives == lives - 1, "death consumes one life");  // dead and one life less
            f.Retry();  // retry
            Check(!f.Dead && f.Health == f.MaximumHealth && f.Lives == lives - 1, "retry after death does not charge a second life");  // alive, full health, no extra life lost
            f.BeginStage(6);  // go to the last stage
            f.Player.position = new Vector2(114, .1f);  // put the player at Kael
            f.Interact();  // press E
            Check(!f.Won, "rescue cannot complete while chains remain");  // not won while chains remain
            foreach (var link in f.chains)  // for every chain
            {
                link.health = 0;  // break it
            }

            f.SuppressSceneChanges = false;  // allow scene changes now
            f.Interact();  // press E
            Vector3 captive = f.art.captive.transform.position;  // Kael's position
            DontDestroyOnLoad(gameObject);  // keep the checks alive when the scene changes
            yield return new WaitForSeconds(8);  // wait 8 seconds
            Check(f.art.captive.transform.position.x > captive.x && f.art.captive.GetComponent<Animator>().enabled, "freed Kael animates and departs with Mira");  // Kael walks out with Mira
            yield return Capture("06-departure");  // save a picture
            yield return new WaitForSeconds(5);  // wait 5 seconds
            Check(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "FinaleVictory", "ending loads the real victory scene");  // the victory scene loaded
            report += "COMPLETE: focused physics/combat checks and six-stage transition sequence passed. Test repositions actors for isolated combat/conduit/chain checks; this is not a human difficulty-balance certification.\n";  // all checks passed
            File.WriteAllText(Root + "/LEVEL6-CHECKS.txt", report);  // save the report
            EditorApplication.isPlaying = false;  // leave Play Mode
        }

        IEnumerator MoveTo(float x)  // walks the player to "x"
        {
            float end = Time.time + 12;  // give up after 12 seconds
            while (Mathf.Abs(f.Player.position.x - x) > .15f && Time.time < end && !f.Dead)  // until x is reached
            {
                f.inputX = Mathf.Sign(x - f.Player.position.x);  // walk towards it
                yield return null;  // wait a frame
            }

            f.inputX = 0;  // stop
            Check(!f.Dead && Mathf.Abs(f.Player.position.x - x) < .25f, "movement reaches x=" + x);  // it was reached alive
        }

        IEnumerator WalkStageOne()  // walks through stage 1, jumping over the gaps
        {
            float end = Time.time + 22;  // give up after 22 seconds
            while (f.Stage == 1 && Time.time < end && !f.Dead)  // until stage 1 ends
            {
                f.inputX = 1;  // walk right
                float x = f.Player.position.x;  // the player's x position
                if (f.Grounded && ((x > 5.15f && x < 6) || (x > 12.1f && x < 13) || (x > 18.1f && x < 19)))  // on the floor at a gap
                {
                    f.inputJump = true;  // jump
                }

                yield return null;  // wait a frame
            }

            f.inputX = 0;  // stop
        }

        IEnumerator Escape()  // runs through the collapse
        {
            float end = Time.time + 32;  // give up after 32 seconds
            while (f.Stage == 3 && Time.time < end && !f.Dead)  // until stage 3 ends
            {
                f.inputX = 1;  // walk right
                float x = f.Player.position.x;  // the player's x position
                if (f.Grounded && ((x > 76.1f && x < 77) || (x > 80.6f && x < 82.3f)))  // on the floor at a gap
                {
                    f.inputJump = true;  // jump
                }

                yield return null;  // wait a frame
            }

            f.inputX = 0;  // stop
        }

        IEnumerator Fight()  // fights the boss with simple rules
        {
            int stage = f.Stage;  // the stage of the fight
            float end = Time.time + 38;  // give up after 38 seconds
            while (f.Stage == stage && Time.time < end && !f.Dead)  // until the stage changes
            {
                float dx = f.BossBody.position.x - f.Player.position.x;  // distance to the boss
                float target = f.BossBody.position.x - Mathf.Sign(dx) * 1.5f;  // stand 1.5 units in front of him
                f.inputX = Mathf.Abs(f.Player.position.x - target) > .12f ? Mathf.Sign(target - f.Player.position.x) : 0;  // walk to that spot
                if (f.BossPhase == 1 && f.Pattern == 0 && f.BossTimer < .16f)  // the slash is about to land
                {
                    f.inputParry = true;  // parry
                }

                if (f.BossPhase == 1 && f.Pattern == 1 && f.BossTimer < .22f && f.Grounded)  // the wave is about to land
                {
                    f.inputJump = true;  // jump
                }

                if (Mathf.Abs(dx) < 2 && f.Facing == Mathf.Sign(dx) && f.Stamina > 33 && (f.BossPhase != 1 || f.Pattern != 0))  // close, facing him, with energy, and no slash coming
                {
                    f.inputAttack = true;  // strike
                }

                yield return null;  // wait a frame
            }

            f.inputX = 0;  // stop
            Check(!f.Dead, "player survives boss combat");  // the player survived
        }
    }
}
#endif  // end of the editor-only part

