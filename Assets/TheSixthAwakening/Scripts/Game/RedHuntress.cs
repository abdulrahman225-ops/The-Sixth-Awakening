using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Level 2 boss, 300 HP like the other bosses.
// Lunge: she stamps her front foot (red floor mark), then lunges forward. Parry it or dodge, then counter.
// Retreat Cut: she turns her shoulder (gold floor mark), slashes and jumps back. Do not chase her.
// After every attack she stops for a moment: that recovery is the time to strike.
public class RedHuntress : BossController  // the Red Huntress inherits everything from BossController
{
    public int lungeDamage = 15;  // damage of the lunge
    public int retreatDamage = 12;  // damage of the retreat cut
    public float keepDistance = 3.5f;  // the distance she tries to keep from Kael
    public float walkSpeed = 2.5f;  // how fast she walks
    public float lungeSpeed = 11f;  // how fast she lunges
    public float retreatSpeed = 8f;  // how fast she jumps back

    private int attackCount = 0;  // how many attacks she has started
    private bool retreatAttack = false;  // true while the current attack is a retreat cut
    private float direction = 1;  // which way the attack goes (-1 left, 1 right)
    private float attackStartX;  // where she stood when the attack started

    protected override void Update()  // Update runs every frame (adds to BossController's Update)
    {
        base.Update();  // run BossController's Update first
        if (!active || PauseResume.paused) return;  // do nothing outside the fight or while paused

        bool angry = health < maxHealth / 2;    //below half health she attacks sooner
        timer = timer - Time.deltaTime;  // count the current step down

        if (state == 0) //keep her distance and watch
        {
            vulnerable = false;  // not open while watching (hits do normal damage)
            FacePlayer();  // look at Kael
            float distance = Mathf.Abs(player.transform.position.x - transform.position.x);  // how far away Kael is
            float step = 0;  // no step by default
            if (distance > keepDistance + 0.5f) step = DirectionToPlayer();  // too far: step closer
            else if (distance < keepDistance - 0.5f) step = -DirectionToPlayer();  // too close: step back
            transform.position = transform.position + new Vector3(step * walkSpeed * Time.deltaTime, 0, 0);  // move by the chosen step
            PlayLoop(step != 0 ? "walk" : "idle");  // walk animation when moving, idle when not

            if (timer <= 0)  // when the wait is over
            {
                state = 1;  // warning step
                attackCount++;  // one more attack
                retreatAttack = attackCount % 3 == 0;   //every third attack is a Retreat Cut
                direction = DirectionToPlayer();  // attack in Kael's direction
                timer = angry ? 0.45f : 0.65f;  // length of the warning
                anim.Play("idle");  // stand still during the warning
                if (retreatAttack)  // if it is a retreat cut
                {
                    ShowWarning(new Color(1f, 0.75f, 0.1f, 0.8f), transform.position.x + direction * 1.4f, 2.8f);  // gold floor mark close in front of her
                    MessageDisplay.Show("", "She turns her shoulder - do not chase", 1.2f);  // tell the player how to avoid it
                }
                else  // otherwise it is a lunge
                {
                    ShowWarning(new Color(1f, 0.15f, 0.1f, 0.8f), transform.position.x + direction * 2.5f, 5f);  // red floor mark far in front of her
                    MessageDisplay.Show("", "She plants her foot - parry (K) or dodge (Shift)", 1.2f);  // tell the player how to avoid it
                }
            }
        }
        else if (state == 1) //warning: the floor mark shows where the attack will land
        {
            if (timer <= 0)  // when the warning ends
            {
                state = 2;  // attack step
                attackLanded = false;  // this attack has not hit yet
                attackStartX = transform.position.x;  // remember where she started
                timer = 0.35f;  // the attack lasts 0.35 seconds
                warning.enabled = false;  // hide the floor mark
                anim.Play("attack", 0, 0);  // play the attack animation
                if (AudioManager.instance != null)  // if the Audio Manager exists
                {
                    AudioManager.instance.PlaySingle(attackSound);  // play the attack sound
                }
                if (retreatAttack)  // if it is a retreat cut
                {
                    //the slash hits the space in front of her as she jumps back
                    TryHitPlayer(attackStartX, attackStartX + direction * 2.6f, retreatDamage);  // check the slash against Kael
                }
            }
        }
        else if (state == 2) //attacking
        {
            if (retreatAttack)  // if it is a retreat cut
            {
                transform.position = transform.position - new Vector3(direction * retreatSpeed * Time.deltaTime, 0, 0);  // jump back
                //anyone chasing her into the slash is punished
                TryHitPlayer(transform.position.x, transform.position.x + direction * 1.6f, retreatDamage);  // check the area in front of her
            }
            else  // otherwise it is a lunge
            {
                transform.position = transform.position + new Vector3(direction * lungeSpeed * Time.deltaTime, 0, 0);  // lunge forward
                TryHitPlayer(transform.position.x - direction * 0.6f, transform.position.x + direction * 1.5f, lungeDamage); //her solid body stops at Kael's side, so the blade reaches past it
            }
            if (state == 2 && timer <= 0)  // still attacking and the time is up
            {
                StartRecovery(angry ? 0.9f : 1.2f); //she stops after every hit or miss
            }
        }
        else if (state == 3 || state == 4) //recovering or staggered: open to attacks
        {
            if (timer <= 0)  // when the rest ends
            {
                state = 0;  // back to watching
                vulnerable = false;  // the open window is over (normal damage again)
                timer = angry ? 0.9f : 1.4f;  // wait before the next attack
            }
        }
    }

    protected override void OnDefeated()  // what happens when the Red Huntress falls
    {
        MessageDisplay.Show("RED HUNTRESS", "Who was beside you when the city fell?", 5f);  // her last line
        Invoke("Vanish", 2.5f);  // remove her after 2.5 seconds
    }

    void Vanish()  // hides her and opens the exit
    {
        gameObject.SetActive(false);  // switch her object off
        LevelManager manager = FindObjectOfType<LevelManager>();  // find the Level Manager
        manager.OpenExit();  // the level's goal is done
        manager.SetObjective("She is gone. The broken roof hatch leads down to the archive.");  // new objective
    }
}
