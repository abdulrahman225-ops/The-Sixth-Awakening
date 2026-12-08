using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes
using UnityEngine.UI;  // gives access to UI classes (Image, Text)

// Super class for the Level 1, 2, 3 and 5 bosses (same idea as Lab 6's EnemyController).
// Every boss attack follows the same readable pattern used in Levels 4 and 6:
//   warning (a coloured mark on the floor) -> attack -> recovery.
// Like Levels 4 and 6, the sword hurts the boss at any time; hits while he recovers or is staggered
// after a parry do 12 extra damage. Kael can jump over the boss but cannot walk through him.
public class BossController : MonoBehaviour  // the boss super class; every lab boss inherits from it
{
    public string bossName = "BOSS";  // name shown on the boss health frame
    public int maxHealth = 300;  // health the boss starts with
    public int health;  // health the boss has right now

    public GameObject bossHud;        //the boss health frame at the top right
    public Image healthBar;  // red fill image of the boss health bar
    public Text healthText;  // "HP 300 / 300" text on the boss health bar
    public SpriteRenderer warning;    //the floor mark shown before each attack
    public SpriteRenderer art;  // the boss's picture
    public Animator anim;  // plays the boss animations (idle, walk, attack, death)

    public float arenaMinX, arenaMaxX;  // left and right edges of the arena
    public float bodyHeight = 1.4f;    //height of the solid body: low enough for Kael to jump over
    public bool active = false;  // true while the fight is going on
    public bool vulnerable = false;  // true while the boss is open (recovering or staggered): hits do extra damage
    public bool defeated = false;  // true once the boss is beaten
    public bool holding = false;  // true while the boss waits for the player to read a message (no attacks, no damage)

    public AudioClip hitSound;  // sound when the sword hits the boss
    public AudioClip warningSound;  // sound when a floor warning appears
    public AudioClip attackSound;  // sound when the attack lands
    public AudioClip parrySound;  // sound of a successful parry

    // 0 = moving, 1 = warning, 2 = attacking, 3 = recovering, 4 = staggered
    protected int state = 0;  // which step of the attack pattern the boss is in
    protected float timer = 0f;  // counts down how long the current step lasts
    protected bool attackLanded = false;  // makes sure one attack only hits once
    protected PlayerController player;  // link to the player's movement script
    protected PlayerStats playerStats;  // link to the player's health script
    private Vector3 startPosition;  // where the boss stands at the start (used after a respawn)
    private float flashTime = 0f;  // how long the red hit flash still shows
    private BoxCollider2D solidBody;   //a solid box at the boss's feet, so Kael cannot walk through him but can jump over him
    private Collider2D playerBody;     //Kael's own collider

    protected virtual void Start()  // Start runs once when the scene begins (bosses can add to it with override)
    {
        player = FindObjectOfType<PlayerController>();  // find the player's movement script
        playerStats = FindObjectOfType<PlayerStats>();  // find the player's health script
        startPosition = transform.position;  // remember the starting position
        health = maxHealth;  // start with full health
        bossHud.SetActive(false);  // hide the boss health frame until the fight
        warning.enabled = false;  // hide the floor warning
        playerBody = player.GetComponent<Collider2D>();  // find Kael's collider
        MakeSolidBody();  // build the solid body
    }

    // Level 6 style body: the boss's trigger hit box stays for sword hits, and a solid box is added on a child
    // object so Kael bumps into the boss instead of passing through him. The solid box is only as tall as
    // bodyHeight, which is lower than Kael's jump (about 2.9 units), so he can jump over the boss.
    void MakeSolidBody()  // creates the solid body collider
    {
        BoxCollider2D hitBox = GetComponent<BoxCollider2D>();  // the boss's existing trigger hit box
        GameObject bodyObject = new GameObject("Solid Body");  // a new child object to hold the solid box
        bodyObject.transform.SetParent(transform, false);  // attach it to the boss without moving it
        solidBody = bodyObject.AddComponent<BoxCollider2D>();  // add a solid (non-trigger) box collider
        float height = Mathf.Min(hitBox.size.y, bodyHeight);  // the solid box is never taller than bodyHeight
        float bottom = hitBox.offset.y - hitBox.size.y * 0.5f;  // the bottom of the hit box (the boss's feet)
        solidBody.size = new Vector2(hitBox.size.x, height);  // as wide as the hit box, but lower
        solidBody.offset = new Vector2(hitBox.offset.x, bottom + height * 0.5f);  // standing on the same feet as the hit box
        PhysicsMaterial2D slippery = new PhysicsMaterial2D("No Friction");  // a physics material for the solid box
        slippery.friction = 0f;            //Kael slides down the boss's side instead of sticking to it
        solidBody.sharedMaterial = slippery;  // use the no-friction material on the solid box
    }

    void LateUpdate()  // LateUpdate runs every frame after all Update functions
    {
        if (solidBody == null || !solidBody.enabled) return;  // nothing to do if there is no solid body or it is switched off
        float halfWidth = solidBody.size.x * 0.5f * Mathf.Abs(transform.lossyScale.x);  // half of the boss's width in the world
        float top = transform.position.y + (solidBody.offset.y + solidBody.size.y * 0.5f) * Mathf.Abs(transform.lossyScale.y);  // height of the top of the boss's body
        float gap = halfWidth + playerBody.bounds.extents.x;  // closest the two centres can be while only touching
        float dx = player.transform.position.x - transform.position.x;  // how far Kael is from the boss (negative = on the left)
        if (Mathf.Abs(dx) >= gap) return;  //not touching

        float feet = playerBody.bounds.min.y;  // height of Kael's feet
        if (feet >= top - 0.2f)  // Kael is above the boss (jumping over him)
        {
            //he only needs help if he lands on the boss's head: slide him off forwards so he finishes the jump
            bool landing = feet < top + 0.3f && player.GetComponent<Rigidbody2D>().velocity.y <= 0.1f;  // falling onto the top of the boss
            if (landing)  // he would stand on the boss
            {
                player.SlideOff();  // push him off the way he is facing
            }
        }
        else  // otherwise they are side by side
        {
            //the boss walked or lunged into Kael: stop the boss at Kael's side instead of shoving him (Level 6 does the same)
            float side = dx >= 0 ? 1 : -1;  // which side Kael is on
            transform.position = new Vector3(player.transform.position.x - side * gap, transform.position.y, 0);  // move the boss back so he only touches Kael
        }
    }

    public void StartFight()  // called by the arena trigger to begin the fight
    {
        if (active || defeated) return;  // do nothing if the fight already started or the boss is beaten
        active = true;  // the fight is on
        health = maxHealth;  // full health for the new fight
        state = 0;  // start by moving
        timer = 1.5f;  // wait 1.5 seconds before the first attack
        bossHud.SetActive(true);  // show the boss health frame
        UpdateBar();  // fill the health bar
        FindObjectOfType<LevelManager>().StartBossMusic();  // switch to the boss music
    }

    public void TakeHit(int damage)  // called by the player's sword
    {
        if (!active || defeated) return;  // ignore hits outside the fight
        if (holding) return;  // the fight has not really started yet (the player is reading a message)
        if (vulnerable)  // the boss is open (recovering or staggered), like Level 6's stagger bonus
        {
            damage = damage + 12;  // 12 extra damage
        }
        health = health - damage;  // lose health
        if (health < 0) health = 0;  // health cannot go below zero
        flashTime = 0.12f;  // flash red for a moment
        if (AudioManager.instance != null)  // if the Audio Manager exists
        {
            AudioManager.instance.PlaySingle(hitSound);  // play the hit sound
        }
        UpdateBar();  // show the new health on the bar
        if (health == 0)  // if no health is left
        {
            Defeat();  // the boss is beaten
        }
    }

    void Defeat()  // ends the fight when health reaches zero
    {
        defeated = true;  // the boss is beaten
        active = false;  // the fight is over
        vulnerable = false;  // no more hits
        warning.enabled = false;  // hide the floor warning
        anim.Play("death");  // play the death animation
        bossHud.SetActive(false);  // hide the boss health frame
        solidBody.enabled = false;         //the fallen boss no longer blocks the way
        OnDefeated();  // let the boss do its own ending
    }

    // Each boss decides what happens after it falls (overridden in RedHuntress and Collector).
    protected virtual void OnDefeated()  // empty here; each boss fills it in
    {
    }

    // The player died during the fight: the boss returns to its place with full health.
    public void ResetBoss()  // puts the boss back after the player loses a life
    {
        if (defeated) return;  // a beaten boss stays beaten
        active = false;  // stop the fight
        vulnerable = false;  // guarded again
        state = 0;  // back to moving
        health = maxHealth;  // full health again
        transform.position = startPosition;  // back to the starting position
        warning.enabled = false;  // hide the floor warning
        bossHud.SetActive(false);  // hide the boss health frame
        anim.Play("idle");  // play the idle animation
    }

    protected void UpdateBar()  // refreshes the boss health bar
    {
        healthBar.fillAmount = health / (float)maxHealth;  // shrink the red bar to match the health left
        healthText.text = "HP " + health + " / " + maxHealth;  // write the health as text
    }

    // Plays a looping animation only when it changes, so walk/idle are not restarted every frame.
    protected void PlayLoop(string stateName)  // plays a looping animation by name
    {
        if (!anim.GetCurrentAnimatorStateInfo(0).IsName(stateName))  // only if that animation is not already playing
        {
            anim.Play(stateName);  // play it
        }
    }

    protected void FacePlayer()  // turns the boss to look at the player
    {
        art.flipX = player.transform.position.x < transform.position.x;  // flip the picture when the player is on the left
    }

    protected float DirectionToPlayer()  // returns -1 if the player is on the left, 1 if on the right
    {
        return player.transform.position.x < transform.position.x ? -1 : 1;  // compare the x positions
    }

    protected void ShowWarning(Color color, float centreX, float width)  // shows the coloured floor mark before an attack
    {
        warning.enabled = true;  // show the mark
        warning.color = color;  // set its colour (each attack has its own)
        warning.transform.position = new Vector3(centreX, warning.transform.position.y, 0);  // move it under the attack
        warning.transform.localScale = new Vector3(width, warning.transform.localScale.y, 1);  // stretch it to the attack's width
        if (AudioManager.instance != null)  // if the Audio Manager exists
        {
            AudioManager.instance.PlaySingle(warningSound);  // play the warning sound
        }
    }

    // Checks whether an attack reaching from fromX to toX hits the player. A facing parry staggers the boss instead.
    protected void TryHitPlayer(float fromX, float toX, int damage)  // checks the attack against the player
    {
        if (attackLanded) return;  // one attack can only land once
        float px = player.transform.position.x;  // the player's x position
        bool inside = px > Mathf.Min(fromX, toX) && px < Mathf.Max(fromX, toX);  // is the player between the two edges of the attack?
        bool lowEnough = player.transform.position.y < transform.position.y + 2.2f;  // is the player low enough to be hit (not high in a jump)?
        if (inside && lowEnough)  // if both are true
        {
            attackLanded = true;  // this attack has now landed
            if (player.CanParry(transform.position))  // if the player parried while facing the boss
            {
                if (AudioManager.instance != null)  // if the Audio Manager exists
                {
                    AudioManager.instance.PlaySingle(parrySound);  // play the parry sound
                }
                Stagger();  // the boss is staggered
            }
            else  // otherwise the player is hit
            {
                playerStats.TakeDamage(damage, transform.position);  // hurt the player and knock him away
            }
        }
    }

    protected void Stagger()  // the boss is stunned after a parry
    {
        state = 4;  // staggered step
        timer = 1.8f;  // stunned for 1.8 seconds
        vulnerable = true;  // open to attacks
        warning.enabled = false;  // hide the floor warning
        anim.Play("idle");  // stand still
        MessageDisplay.Show("", "PARRIED - strike now!", 1.5f);  // tell the player to strike
    }

    protected void StartRecovery(float seconds)  // the boss rests after an attack
    {
        state = 3;  // recovering step
        timer = seconds;  // rests for the given time
        vulnerable = true;  // open to attacks
        warning.enabled = false;  // hide the floor warning
        anim.Play("idle");  // stand still
    }

    protected virtual void Update()  // Update runs once every frame (bosses add their attacks with override)
    {
        //colour feedback: white flash when hit, grey while staggered, normal otherwise
        if (flashTime > 0)  // if the hit flash is still showing
        {
            flashTime = flashTime - Time.deltaTime;  // count the flash down
            art.color = new Color(1f, 0.55f, 0.55f);  // tint the boss red
        }
        else if (state == 4)  // if the boss is staggered
        {
            art.color = new Color(0.65f, 0.75f, 0.9f);  // tint the boss blue-grey
        }
        else  // otherwise
        {
            art.color = Color.white;  // normal colours
        }
        //keep the boss inside the arena
        float x = Mathf.Clamp(transform.position.x, arenaMinX, arenaMaxX);  // keep x between the arena edges
        transform.position = new Vector3(x, transform.position.y, 0);  // move the boss to the kept position
    }
}
