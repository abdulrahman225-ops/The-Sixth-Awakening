using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Level 5 boss, 300 HP. An apparent copy of Kael that echoes a few of his moves after a short, readable delay.
// Echo Strike: when Kael swings his sword, the knight copies it a moment later (blue floor mark). Parry (K) or step back.
// Echo Leap: when Kael jumps, the knight leaps onto the spot Kael jumped from (white floor mark). Move away.
// Mirror Thrust: if Kael does nothing for a while, the knight lunges on its own (red floor mark).
// After every attack it stops to recover: that is the time to strike. Swinging at the air from far away
// makes it echo into empty space, so feints are rewarded.
// At half health a flash of the real throne room interrupts the fight and the echoes come faster.
public class MirrorKnight : BossController  // the Mirror Knight inherits everything from BossController
{
    public int echoDamage = 16;  // damage of the copied strike
    public int leapDamage = 18;  // damage of the copied leap
    public int thrustDamage = 14;  // damage of the thrust
    public float echoDelay = 0.8f;      //time between Kael's move and the knight's copy
    public float walkSpeed = 2f;  // how fast he walks
    public float keepDistance = 2.2f;  // the distance he tries to keep from Kael
    public float reach = 2.4f;  // how far his copied strike reaches
    public float thrustSpeed = 10f;  // how fast the thrust moves him
    public bool flashShown = false;  // true once the throne room flash has played
    public ParticleSystem shatter;      //Lab 4 particles: the mirror breaks when he falls

    // 0 = Echo Strike, 1 = Echo Leap, 2 = Mirror Thrust
    public int attackType = 0;  // which attack he is doing
    private float lastSeenAttack = 0f;  // time of the last strike of Kael's he copied
    private float lastSeenJump = 0f;  // time of the last jump of Kael's he copied
    private float direction = 1;  // which way the attack goes (-1 left, 1 right)
    private float targetX;  // where the copied leap lands

    protected override void Update()  // Update runs every frame (adds to BossController's Update)
    {
        base.Update();  // run BossController's Update first
        if (!active || PauseResume.paused) return;  // do nothing outside the fight or while paused

        bool angry = health < maxHealth / 2;  // below half health he gets faster
        if (angry && !flashShown)  // angry and the flash has not been shown yet
        {
            //the battle is interrupted by a flash of the real throne room
            flashShown = true;  // show it only once
            echoDelay = 0.6f;  // he copies faster from now on
            TruthFlash.Play();  // flash the real throne room
            MessageDisplay.Show("KAEL", "Chains... a throne room... Why do I see myself kneeling?", 3.5f);  // Kael's line during the flash
        }

        timer = timer - Time.deltaTime;  // count the current step down

        if (state == 0) //watch Kael and copy him
        {
            vulnerable = false;  // not open while watching (hits do normal damage)
            FacePlayer();  // look at Kael
            float distance = Mathf.Abs(player.transform.position.x - transform.position.x);  // how far away Kael is
            float step = 0;  // no step by default
            if (distance > keepDistance + 0.5f) step = DirectionToPlayer();  // too far: step closer
            else if (distance < keepDistance - 0.5f) step = -DirectionToPlayer();  // too close: step back
            transform.position = transform.position + new Vector3(step * walkSpeed * Time.deltaTime, 0, 0);  // move by the chosen step
            PlayLoop(step != 0 ? "walk" : "idle");  // walk animation when moving, idle when not

            bool kaelStruck = player.lastAttackTime > lastSeenAttack && Time.time - player.lastAttackTime < 0.5f;  // Kael swung his sword in the last half second and it was not copied yet
            bool kaelJumped = player.lastJumpTime > lastSeenJump && Time.time - player.lastJumpTime < 0.5f;  // Kael jumped in the last half second and it was not copied yet
            if (kaelStruck)  // if Kael struck
            {
                lastSeenAttack = player.lastAttackTime;  // remember this strike as copied
                BeginAttack(0);  // start the Echo Strike
            }
            else if (kaelJumped)  // if Kael jumped
            {
                lastSeenJump = player.lastJumpTime;  // remember this jump as copied
                BeginAttack(1);  // start the Echo Leap
            }
            else if (timer <= 0)  // if Kael did nothing for too long
            {
                BeginAttack(2);  // start the Mirror Thrust
            }
        }
        else if (state == 1) //warning: the floor mark shows where the copy will land
        {
            if (timer <= 0)  // when the warning ends
            {
                state = 2;  // attack step
                attackLanded = false;  // this attack has not hit yet
                warning.enabled = false;  // hide the floor mark
                if (AudioManager.instance != null)  // if the Audio Manager exists
                {
                    AudioManager.instance.PlaySingle(attackSound);  // play the attack sound
                }
                if (attackType == 1)  // if it is the leap
                {
                    timer = 0.45f;  // the leap lasts 0.45 seconds
                    anim.Play("jump", 0, 0);  // play the jump animation
                }
                else  // otherwise
                {
                    timer = 0.35f;  // the attack lasts 0.35 seconds
                    anim.Play("attack", 0, 0);  // play the attack animation
                }
                if (attackType == 0)  // if it is the copied strike
                {
                    //the echoed sword swing reaches in front of him
                    TryHitPlayer(transform.position.x, transform.position.x + direction * reach, echoDamage);  // check the strike against Kael
                }
            }
        }
        else if (state == 2) //attacking
        {
            if (attackType == 1)  // if it is the leap
            {
                //leap towards the spot where Kael jumped, then land on it
                float x = Mathf.MoveTowards(transform.position.x, targetX, 14f * Time.deltaTime);  // move towards the landing spot
                transform.position = new Vector3(x, transform.position.y, 0);  // put him there
                if (timer <= 0)  // when he lands
                {
                    anim.Play("attack", 0, 0);  // play the attack animation
                    TryHitPlayer(targetX - 1.2f, targetX + 1.2f, leapDamage);  // check the landing area against Kael
                }
            }
            else if (attackType == 2)  // if it is the thrust
            {
                transform.position = transform.position + new Vector3(direction * thrustSpeed * Time.deltaTime, 0, 0);  // lunge forward
                TryHitPlayer(transform.position.x - direction * 0.6f, transform.position.x + direction * 1.5f, thrustDamage); //his solid body stops at Kael's side, so the blade reaches past it
            }
            if (state == 2 && timer <= 0)  // still attacking and the time is up
            {
                StartRecovery(angry ? 0.9f : 1.2f); //he always stops after a copy
            }
        }
        else if (state == 3 || state == 4) //recovering or staggered: open to attacks
        {
            if (timer <= 0)  // when the rest ends
            {
                state = 0;  // back to watching
                vulnerable = false;  // the open window is over (normal damage again)
                timer = angry ? 1.8f : 2.6f; //time before he attacks on his own
            }
        }
    }

    void BeginAttack(int type)  // starts one of the three attacks
    {
        attackType = type;  // remember which attack
        state = 1;  // warning step
        direction = DirectionToPlayer();  // attack in Kael's direction
        anim.Play("idle");  // stand still during the warning
        if (type == 0)  // Echo Strike
        {
            timer = echoDelay;  // the copy comes after the echo delay
            ShowWarning(new Color(0.3f, 0.6f, 1f, 0.8f), transform.position.x + direction * reach / 2, reach);  // blue floor mark in front of him
            MessageDisplay.Show("", "He copies your strike - parry (K) or step back", 1.2f);  // tell the player how to avoid it
        }
        else if (type == 1)  // Echo Leap
        {
            timer = echoDelay;  // the copy comes after the echo delay
            targetX = player.transform.position.x;  // he will land where Kael is now
            ShowWarning(new Color(0.9f, 0.95f, 1f, 0.8f), targetX, 2.4f);  // white floor mark on the landing spot
            MessageDisplay.Show("", "He copies your jump - move off the mark", 1.2f);  // tell the player how to avoid it
        }
        else  // Mirror Thrust
        {
            timer = health < maxHealth / 2 ? 0.45f : 0.65f;  // a shorter warning when angry
            ShowWarning(new Color(1f, 0.15f, 0.1f, 0.8f), transform.position.x + direction * 2.5f, 5f);  // red floor mark in front of him
            MessageDisplay.Show("", "Mirror Thrust - parry (K) or dodge (Shift)", 1.2f);  // tell the player how to avoid it
        }
    }

    protected override void OnDefeated()  // what happens when the Mirror Knight falls
    {
        if (shatter != null)  // if the shatter particles were set
        {
            shatter.transform.position = transform.position + new Vector3(0, 1.2f, 0);  // put them on his chest
            shatter.Play();  // play the shatter effect
        }
        MessageDisplay.Show("MIRROR KNIGHT", "I only showed you what you refuse to see.", 5f);  // his last line
        Invoke("Vanish", 2.5f);  // remove him after 2.5 seconds
    }

    void Vanish()  // hides the knight and opens the exit
    {
        gameObject.SetActive(false);  // switch his object off
        LevelManager manager = FindObjectOfType<LevelManager>();  // find the Level Manager
        manager.OpenExit();  // the level's goal is done
        manager.SetObjective("The mirror is broken. Step through the mirror seal into the final dream.");  // new objective
    }
}
