using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Level 1 boss, the warden of the Shifting Prison. His two attacks take turns:
// Heavy Swing: he raises his chain (orange floor mark). Parry it (K) or dodge (Shift), then counter.
// Low Sweep: he drags the chain along the floor (blue floor mark). Jump over it (Space).
// After every attack he stops to recover: that is the time to strike.
public class IronGaoler : BossController  // the Iron Gaoler inherits everything from BossController
{
    public int swingDamage = 24;  // damage of the heavy chain swing
    public int sweepDamage = 20;  // damage of the low sweep
    public float attackRange = 2.5f;     //how far in front of him the chain reaches
    public float walkSpeed = 1.05f;      //slow and heavy
    public float windupTime = 1.25f;     //how long the floor mark shows before the chain lands
    public float recoveryTime = 1.3f;  // how long he rests after an attack
    public PrisonGateController exitGate; //opens when he falls

    private bool sweepNext = false;  // true when the next attack will be the low sweep
    private bool sweepAttack = false;  // true while the current attack is the low sweep
    private bool jumpCueShown = false;  // makes sure "JUMP NOW!" only shows once per sweep
    private bool wasActive = false;  // was the fight on last frame? (to spot when it starts)
    private float direction = 1;  // which way the attack goes (-1 left, 1 right)

    protected override void Update()  // Update runs every frame (adds to BossController's Update)
    {
        base.Update();  // run BossController's Update first

        //his first line when the fight starts (again after every respawn)
        if (active && !wasActive)  // the fight has just started
        {
            MessageDisplay.Show("IRON GAOLER", "Mira is dead. Accept your sentence.", 4f);  // show his opening line
        }
        wasActive = active;  // remember for next frame

        //the attack animation is slowed down during the warning, so put the speed back otherwise
        if (state != 1 && anim.speed != 1f)  // not in the warning step but the animation is still slowed
        {
            anim.speed = 1f;  // normal animation speed
        }
        holding = false;  // not waiting unless a message is showing (checked below)
        if (!active || PauseResume.paused) return;  // do nothing outside the fight or while paused

        //a message is on the scroll (like his opening line): he waits so the player can read it, then fights
        if (state == 0 && MessageDisplay.IsShowing())  // walking step (not in the middle of an attack) and a message is showing
        {
            holding = true;  // hold the fight (hits are ignored too)
            vulnerable = false;  // not open while waiting
            FacePlayer();  // keep looking at Kael
            PlayLoop("idle");  // stand still
            return;  // skip the attack pattern this frame (the attack timer does not count down)
        }

        bool angry = health < maxHealth / 2;    //below half health he recovers faster
        timer = timer - Time.deltaTime;  // count the current step down

        if (state == 0) //walk towards Kael
        {
            vulnerable = false;  // not open while walking (hits do normal damage)
            FacePlayer();  // look at Kael
            float distance = Mathf.Abs(player.transform.position.x - transform.position.x);  // how far away Kael is
            if (distance > attackRange - 0.6f)  // if Kael is out of reach
            {
                transform.position = transform.position + new Vector3(DirectionToPlayer() * walkSpeed * Time.deltaTime, 0, 0);  // walk towards him
                PlayLoop("walk");  // play the walk animation
            }
            else  // otherwise
            {
                PlayLoop("idle");  // stand still
            }

            if (timer <= 0 && distance < attackRange + 1.5f)  // when the wait is over and Kael is close enough
            {
                BeginWarning();  // start an attack
            }
        }
        else if (state == 1) //warning: the floor mark shows where the chain will land
        {
            art.color = sweepAttack ? new Color(0.72f, 0.89f, 1f) : new Color(1f, 0.72f, 0.42f);  // tint him blue for a sweep, orange for a swing
            if (sweepAttack && !jumpCueShown && timer <= 0.35f)  // a sweep, the cue was not shown yet, and the chain is about to land
            {
                jumpCueShown = true;  // the cue has been shown
                MessageDisplay.Show("", "JUMP NOW!", 0.6f);  // tell the player to jump
            }
            if (timer <= 0)  // when the warning ends
            {
                Strike();  // the chain lands
            }
        }
        else if (state == 2) //the chain follows through
        {
            if (timer <= 0)  // when the follow-through ends
            {
                StartRecovery(angry ? 1f : recoveryTime);  // rest, shorter when angry
            }
        }
        else if (state == 3 || state == 4) //recovering or staggered: open to attacks
        {
            if (timer <= 0)  // when the rest ends
            {
                state = 0;  // back to walking
                vulnerable = false;  // the open window is over (normal damage again)
                timer = angry ? 0.6f : 1f;  // wait before the next attack
            }
        }
    }

    void BeginWarning()  // starts the warning for the next attack
    {
        state = 1;  // warning step
        timer = windupTime;  // the warning lasts the wind-up time
        direction = DirectionToPlayer();  // attack in Kael's direction
        sweepAttack = sweepNext;  // use the attack that is next in turn
        sweepNext = !sweepNext;              //the two attacks take turns
        jumpCueShown = false;  // the jump cue has not been shown yet

        //play the attack slowly so the chain lands exactly when the warning ends (impact frame at 0.25 s)
        anim.speed = 0.25f / windupTime;  // slow the animation to fit the wind-up
        anim.Play(sweepAttack ? "lowSweep" : "attack", 0, 0);  // play the sweep or swing animation from the start

        float centre = transform.position.x + direction * attackRange * 0.5f;  // middle of the area the chain will cover
        if (sweepAttack)  // if it is a sweep
        {
            ShowWarning(new Color(0.35f, 0.65f, 1f, 0.8f), centre, attackRange + 0.4f);  // blue floor mark
            MessageDisplay.Show("", "Low sweep - jump over the chain (Space)", windupTime);  // tell the player how to avoid it
        }
        else  // otherwise it is a heavy swing
        {
            ShowWarning(new Color(1f, 0.55f, 0.1f, 0.8f), centre, attackRange + 0.4f);  // orange floor mark
            MessageDisplay.Show("", "Heavy swing - parry (K) or dodge (Shift)", windupTime);  // tell the player how to avoid it
        }
    }

    void Strike()  // the chain lands
    {
        state = 2;  // follow-through step
        timer = 0.3f;  // lasts 0.3 seconds
        attackLanded = false;  // this attack has not hit yet
        warning.enabled = false;  // hide the floor mark
        anim.speed = 1f;  // normal animation speed
        if (AudioManager.instance != null)  // if the Audio Manager exists
        {
            AudioManager.instance.PlaySingle(attackSound);  // play the attack sound
        }

        float x = transform.position.x;  // his x position
        if (sweepAttack)  // if it is a sweep
        {
            //the sweep cannot be parried: only Kael's feet leaving the floor saves him
            float px = player.transform.position.x;  // Kael's x position
            bool inside = px > Mathf.Min(x - direction * 0.3f, x + direction * attackRange) && px < Mathf.Max(x - direction * 0.3f, x + direction * attackRange);  // is Kael inside the sweep's area?
            if (inside && player.IsGrounded())  // inside and standing on the ground
            {
                playerStats.TakeDamage(sweepDamage, transform.position);  // hurt Kael and knock him away
            }
        }
        else  // otherwise it is a swing
        {
            //a facing parry staggers him (handled in BossController), a dodge makes Kael immune
            TryHitPlayer(x - direction * 0.3f, x + direction * attackRange, swingDamage);  // check the swing against Kael (a parry staggers him)
        }
    }

    protected override void OnDefeated()  // what happens when the Iron Gaoler falls
    {
        MessageDisplay.Show("", "The Iron Gaoler falls. The exit gate is opening.", 4f);  // tell the player
        if (exitGate != null)  // if an exit gate was set
        {
            exitGate.OpenGate();  // open it
        }
        LevelManager manager = FindObjectOfType<LevelManager>();  // find the Level Manager
        manager.OpenExit();  // the level's goal is done
        manager.SetObjective("The exit gate is open. Leave the prison.");  // new objective
        Invoke("ShowChainVision", 4.5f);  // show the chain vision after 4.5 seconds
    }

    // A first crack in the dream: Kael glimpses the chain he is really wearing.
    void ShowChainVision()  // shows Kael's vision of the chain
    {
        MessageDisplay.Show("", "For an instant, Kael sees a chain on his wrist. Then it vanishes.", 5f);  // show the vision text for 5 seconds
    }
}
