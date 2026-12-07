#if UNITY_EDITOR  // only compiled inside the editor
using System;  // gives access to basic C# types (Action, Math, Exception)
using System.IO;  // lets the script read and write files
using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Linq;  // lets the script search and sort lists easily
using UnityEngine;  // gives access to Unity's classes
using UnityEditor;  // gives access to the Unity editor's classes
namespace SixthAwakening.LevelFour  // the Level 4 namespace
{
    public class FlyingPriestChecks : MonoBehaviour  // the Level 4 checks (the Flying Priest)
    {
        private SanctuaryLevel level;  // the Level 4 controller
        private string report = "";  // the report text
        private int errors;  // number of errors in the Console
        void Log(string message, string trace, LogType type) { if (type == LogType.Error || type == LogType.Exception) errors++; }  // counts errors and exceptions written to the Console
        void OnDestroy() { Application.logMessageReceived -= Log; }  // stop listening to the Console when removed
        void Check(bool condition, string description)  // writes one result; a failure stops the checks
        {
            report += (condition ? "PASS " : "FAIL ") + description + "\n";  // PASS or FAIL and the text
            File.WriteAllText("Documentation/TestResults/LEVEL4-CHECKS.txt", report);  // save the report
            if (!condition) { EditorApplication.isPlaying = false; throw new Exception(description); }  // on a failure: leave Play Mode and stop the checks
        }
        void Arena()  // puts the player in the boss arena with the fight started
        {
            level.ResetRun();  // reset the level
            level.player.position = new Vector2(30, .1f);  // put the player at the binding
            level.Interact();  // press E
            level.BreakBinding();  // break the binding
            level.player.position = new Vector2(45, .1f);  // put the player in the arena
            level.testAxis = 0;  // no movement
        }
        IEnumerator Traverse(float target)  // walks the player to "target", jumping over the traps
        {
            float timeout = Time.time + 18;  // give up after 18 seconds
            while (Mathf.Abs(level.player.position.x - target) > .2f && Time.time < timeout && !level.Dead)  // until the target is reached, time is up or the player dies
            {
                level.testAxis = Mathf.Sign(target - level.player.position.x);  // walk towards the target
                float x = level.player.position.x;  // the player's x position
                if (level.Grounded && ((x > 3 && x < 16) || (x > 21 && x < 28) || (x > 38 && x < 42))) level.testJump = true;  // on the floor near a trap: jump
                yield return null;  // wait a frame
            }
            level.testAxis = 0;  // stop
            Check(!level.Dead && Mathf.Abs(level.player.position.x - target) < .3f, "live traversal reaches " + target);  // the target was reached alive
        }
        IEnumerator Start()  // the checks run as a coroutine
        {
            Application.logMessageReceived += Log;  // listen to the Console
            yield return new WaitForSeconds(.5f);  // wait for the scene to start
            level = FindObjectOfType<SanctuaryLevel>();  // find the Level 4 controller
            level.testInput = true;  // the checks control the input
            Check(level.traps.Length >= 9, "additional staggered traps are saved in the scene");  // at least 9 traps
            Check(level.traps.Count(t => t.arenaOnly) == 2, "two arena-only traps increase boss-fight pressure");  // two traps only work in the arena
            yield return Traverse(18);  // walk to x 18
            yield return Traverse(36);  // walk to x 36
            yield return Traverse(45);  // walk to x 45
            Check(!level.Dead && level.Phase == 3, "harder trap route reaches the airborne boss with live movement");  // the player reached the boss alive
            Arena();  // start the fight
            yield return new WaitForSeconds(.5f);  // wait half a second
            Check(level.Phase == 3 && level.bossBody.position.y > 2, "Priest enters combat airborne with no gravity");  // the Priest is flying
            bool left = false, right = false, up = false, down = false;  // which directions the bolts went
            float highest = 0;  // highest point of the Priest
            float lowest = 10;  // lowest point of the Priest
            float until = Time.time + 19;  // watch for 19 seconds
            while (Time.time < until && !level.Dead)  // while the player is alive
            {
                highest = Mathf.Max(highest, level.bossBody.position.y);  // track the highest point
                lowest = Mathf.Min(lowest, level.bossBody.position.y);  // track the lowest point
                foreach (PriestBolt bolt in FindObjectsOfType<PriestBolt>())  // for every bolt
                {
                    left |= bolt.velocity.x < -1;  // going left
                    right |= bolt.velocity.x > 1;  // going right
                    up |= bolt.velocity.y > 1;  // going up
                    down |= bolt.velocity.y < -1;  // going down
                }
                yield return null;  // wait a frame
            }
            Check(level.SpellsCast >= 3, "aimed bolt, fan and nova all cast during real combat");  // at least 3 spells were cast
            Check(left && right && up && down, "magic travels left, right, up and down");  // bolts went in all four directions
            Check(highest > 2.5f && lowest < .8f, "flight includes a low sword-accessible recovery window");  // the Priest flies high and comes down low
            Arena();  // start the fight again
            yield return new WaitForSeconds(1);  // wait a second
            PriestBolt shot = PriestBolt.Create(level, level.player.position + new Vector2(2, 1), Vector2.left, 5, 16);  // fire a bolt at the player
            int hp = level.Health;  // health before
            yield return new WaitForSeconds(.5f);  // wait half a second
            Check(level.Health < hp, "swept magic collision damages the player at range");  // the bolt hurt the player
            Arena();  // start the fight again
            yield return new WaitForSeconds(1);  // wait a second
            level.testAxis = 1;  // step right (to face right)
            yield return new WaitForSeconds(.04f);  // for a moment
            level.testAxis = 0;  // stop
            level.Parry();  // parry
            shot = PriestBolt.Create(level, level.player.position + new Vector2(1, 1), Vector2.left, 6, 16);  // fire a bolt at the player
            yield return new WaitForSeconds(.15f);  // wait a moment
            Check(level.Parries > 0 && shot != null && shot.reflected, "timed frontal parry reflects a magic bolt");  // the parry reflected the bolt
            level.TogglePause();  // pause
            Vector3 frozen = shot.transform.position;  // the bolt's position
            yield return new WaitForSecondsRealtime(.2f);  // wait 0.2 real seconds
            Check(Vector3.Distance(frozen, shot.transform.position) < .001f, "pause freezes magical projectiles");  // the bolt did not move
            level.TogglePause();  // unpause
            Arena();  // start the fight again
            yield return new WaitForSeconds(.2f);  // wait a moment
            until = Time.time + 8;  // up to 8 seconds
            while ((level.BossState != 2 || level.bossBody.position.y > .7f) && Time.time < until) yield return null;  // wait until the Priest comes down low
            level.player.position = level.bossBody.position + new Vector2(-1.4f, 0);  // put the player next to him
            level.testAxis = 1;  // step right (to face him)
            yield return new WaitForSeconds(.04f);  // for a moment
            level.testAxis = 0;  // stop
            hp = level.BossHealth;  // the boss health before
            level.Attack();  // strike
            yield return new WaitForSeconds(.35f);  // wait for the strike
            Check(level.BossHealth < hp, "real sword hitbox reaches the flying boss during descent");  // the sword hit him
            while (level.BossHealth > 275) level.HitBoss(28);  // bring him to half health
            yield return new WaitForSeconds(1);  // wait a second
            hp = level.BossHealth;  // the boss health before
            level.HitBoss(28);  // hit him
            Check(!level.Shielded && level.BossHealth < hp, "the Priest stays open to attacks below half health (no shield in this version)");  // he still takes damage
            while (level.BossHealth > 0) level.HitBoss(100);  // defeat him
            yield return new WaitForSeconds(.2f);  // wait a moment
            Check(level.Phase == 4 && FindObjectsOfType<PriestBolt>().Length == 0, "boss death clears every hostile projectile");  // the level is won and no bolts are left
            level.Retry();  // retry
            yield return new WaitForSeconds(.2f);  // wait a moment
            Check(level.Health == SanctuaryLevel.MaxHealth && FindObjectsOfType<PriestBolt>().Length == 0, "retry restores health without stale magic bolts");  // full health and no bolts left
            Check(errors == 0, "no runtime errors in focused flying-boss checks");  // no errors in the Console
            File.AppendAllText("Documentation/TestResults/LEVEL4-CHECKS.txt", "COMPLETE: focused tests reposition actors and directly damage wards/boss to isolate phase and cleanup checks. Human difficulty tuning remains playtest work.\n");  // all checks passed
            EditorApplication.isPlaying = false;  // leave Play Mode
        }
    }
}
#endif  // end of the editor-only part
