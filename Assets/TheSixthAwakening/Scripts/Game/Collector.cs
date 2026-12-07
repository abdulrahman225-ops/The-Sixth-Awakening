using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Level 3 boss. He shuffles close and attacks with his hand at close range.
// A REAL attack: he raises his arm and the bottle above him lights up (teal floor mark).
// A FAKE sign: other bottles in the hall light up on their own, but nothing happens.
// After each attack he needs time to recover: that is the moment to strike.
// When he falls he drops the last Memory Record (Mira's recording).
public class Collector : BossController  // the Collector inherits everything from BossController
{
    public int swipeDamage = 18;  // damage of one hand swipe
    public float reach = 2.3f;  // how far the swipe reaches
    public float walkSpeed = 1.2f;  // how fast he shuffles
    public SpriteRenderer heldBottle;        //the bottle above him that lights before a real attack
    public SpriteRenderer[] decoyBottles;    //bottles in the hall that light up as decoys
    public GameObject finalRecord;           //appears where he falls

    private float direction = 1;  // which way the attack goes (-1 left, 1 right)
    private int swipesLeft = 0;  // how many swipes are left in this attack
    private float decoyTimer = 2f;  // time until the next decoy bottle lights up

    protected override void Start()  // Start runs once (adds to BossController's Start)
    {
        base.Start();  // run BossController's Start first
        heldBottle.color = new Color(0.5f, 0.6f, 0.6f, 0.6f);  // his bottle starts dim
        finalRecord.SetActive(false);  // hide the last Memory Record until he falls
    }

    protected override void Update()  // Update runs every frame (adds to BossController's Update)
    {
        base.Update();  // run BossController's Update first
        if (!active || PauseResume.paused) return;  // do nothing outside the fight or while paused

        bool angry = health < maxHealth / 2;  // below half health he gets faster
        timer = timer - Time.deltaTime;  // count the current step down
        UpdateDecoys();  // light the decoy bottles

        if (state == 0) //shuffle towards Kael
        {
            vulnerable = false;  // not open while walking (hits do normal damage)
            FacePlayer();  // look at Kael
            float distance = Mathf.Abs(player.transform.position.x - transform.position.x);  // how far away Kael is
            if (distance > reach - 0.4f)  // if Kael is out of reach
            {
                transform.position = transform.position + new Vector3(DirectionToPlayer() * walkSpeed * Time.deltaTime, 0, 0);  // shuffle towards him
                PlayLoop("walk");  // play the walk animation
            }
            else  // otherwise
            {
                PlayLoop("idle");  // stand still
            }
            if (timer <= 0 && distance < reach + 1.5f)  // when the wait is over and Kael is close enough
            {
                state = 1;  // go to the warning step
                direction = DirectionToPlayer();  // attack in Kael's direction
                timer = angry ? 0.6f : 0.85f;  // length of the warning
                swipesLeft = angry ? 2 : 1;               //below half health he swipes twice
                heldBottle.color = new Color(0.4f, 1f, 0.9f); //the real tell: his bottle lights up
                anim.Play("attack", 0, 0);  // start the attack animation
                anim.speed = 0;                           //hold the raised arm while warning
                ShowWarning(new Color(0.3f, 1f, 0.85f, 0.75f), transform.position.x + direction * reach / 2, reach);  // show the teal floor mark
            }
        }
        else if (state == 1) //warning
        {
            if (timer <= 0)  // when the warning ends
            {
                state = 2;  // go to the swipe step
                timer = 0.3f;  // the swipe lasts 0.3 seconds
                attackLanded = false;  // this swipe has not hit yet
                anim.speed = 1;  // let the animation move again
                anim.Play("attack", 0, 0.3f);  // play the swipe from the raised arm
                warning.enabled = false;  // hide the floor mark
                if (AudioManager.instance != null)  // if the Audio Manager exists
                {
                    AudioManager.instance.PlaySingle(attackSound);  // play the attack sound
                }
                TryHitPlayer(transform.position.x, transform.position.x + direction * reach, swipeDamage);  // check if the swipe hits Kael
            }
        }
        else if (state == 2) //swiping
        {
            if (timer <= 0)  // when the swipe ends
            {
                swipesLeft--;  // one swipe used
                if (swipesLeft > 0)  // if he has another swipe
                {
                    state = 1;                 //a quick second swipe
                    timer = 0.35f;  // a short warning
                    direction = DirectionToPlayer();  // turn towards Kael again
                    ShowWarning(new Color(0.3f, 1f, 0.85f, 0.75f), transform.position.x + direction * reach / 2, reach);  // show the floor mark again
                }
                else  // otherwise the attack is over
                {
                    heldBottle.color = new Color(0.5f, 0.6f, 0.6f, 0.6f);  // dim his bottle
                    StartRecovery(angry ? 1.0f : 1.4f);  // rest, shorter when angry
                }
            }
        }
        else if (state == 3 || state == 4) //recovering or staggered
        {
            anim.speed = 1;  // animation at normal speed
            heldBottle.color = new Color(0.5f, 0.6f, 0.6f, 0.6f);  // his bottle is dim
            if (timer <= 0)  // when the rest ends
            {
                state = 0;  // back to walking
                vulnerable = false;  // the open window is over (normal damage again)
                timer = angry ? 0.8f : 1.3f;  // wait before the next attack
            }
        }
    }

    // Decoy bottles glow at random, without any attack - the "fake voices" from the report.
    void UpdateDecoys()  // lights up a random decoy bottle
    {
        decoyTimer = decoyTimer - Time.deltaTime;  // count down
        if (decoyTimer <= 0)  // when it is time
        {
            decoyTimer = Random.Range(1.5f, 3f);  // pick a new random wait
            int pick = Random.Range(0, decoyBottles.Length);  // pick one bottle
            for (int i = 0; i < decoyBottles.Length; i++)  // go through every decoy bottle
            {
                decoyBottles[i].color = i == pick ? new Color(0.4f, 1f, 0.9f) : new Color(0.5f, 0.6f, 0.6f, 0.6f);  // light the picked one, dim the others
            }
        }
    }

    protected override void OnDefeated()  // what happens when the Collector falls
    {
        anim.speed = 1;  // animation at normal speed
        heldBottle.enabled = false;  // hide his bottle
        finalRecord.transform.position = new Vector3(transform.position.x, 0.9f, 0);  // put the last Memory Record where he fell
        finalRecord.SetActive(true);  // show the record
        FindObjectOfType<LevelManager>().SetObjective("Pick up the last Memory Record the Collector dropped.");  // tell the player to pick it up
        Invoke("Vanish", 2f);  // remove him after 2 seconds
    }

    void Vanish()  // hides the Collector
    {
        gameObject.SetActive(false);  // switch his object off
    }
}
