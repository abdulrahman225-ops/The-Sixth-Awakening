using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes
using UnityEngine.UI;  // gives access to UI classes (Image, Text, Button)

// Lab 6 (health, lives, temporary immunity with sprite flicker),
// Lab 7 (collecting items, game over sound) and Lab 8 (health bar and score UI).
public class PlayerStats : MonoBehaviour  // the player health script, on Kael
{
    public int health = 150;  // health Kael has right now
    public int maxHealth = 150;  // health Kael starts with
    public int lives = 3;  // lives left

    private float flickerTime = 0f;  // time since the last flicker switch
    public float flickerDuration = 0.1f;  // time between flicker switches
    private SpriteRenderer spriteRenderer;  // Kael's picture (blinks while immune)

    public bool isImmune = false;  // true while Kael cannot be hurt
    private float immunityTime = 0f;  // how long Kael has been immune
    public float immunityDuration = 1.5f;  // how long immunity lasts after a hit

    public int coinsCollected = 0;   //memory score (Memory Records / fragments)

    public Image HealthBar;          //red fill image of the health bar
    public Text healthText;          //"HP 100 / 100"
    public Text scoreUI;             //"Memories 0"
    public Text livesUI;             //"Lives 3"

    public AudioClip hurt1;  // first hurt sound
    public AudioClip hurt2;  // second hurt sound
    public AudioClip gameOverSound;  // sound when the game is over

    void Start()  // Start runs once when the scene begins
    {
        spriteRenderer = this.gameObject.GetComponentInChildren<SpriteRenderer>();  // find Kael's Sprite Renderer
        UpdateUI();  // show the starting health, score and lives
    }

    void Update()  // Update runs once every frame
    {
        if (this.isImmune == true)  // while immune
        {
            SpriteFlicker();  // blink the sprite
            immunityTime = immunityTime + Time.deltaTime;  // count the immune time
            if (immunityTime >= immunityDuration)  // when immunity is over
            {
                this.isImmune = false;  // Kael can be hurt again
                this.spriteRenderer.enabled = true;  // make sure he is visible
            }
        }
    }

    void SpriteFlicker()  // switches the sprite on and off to blink
    {
        if (this.flickerTime < this.flickerDuration)  // not time to switch yet
        {
            this.flickerTime = this.flickerTime + Time.deltaTime;  // count up
        }
        else if (this.flickerTime >= this.flickerDuration)  // time to switch
        {
            spriteRenderer.enabled = !(spriteRenderer.enabled);  // show or hide the sprite
            this.flickerTime = 0;  // start counting again
        }
    }

    public void TakeDamage(int damage)  // lowers Kael's health
    {
        if (this.isImmune == false)  // only if Kael is not immune
        {
            this.health = this.health - damage;  // lose health
            if (this.health < 0)  // health cannot go below zero
                this.health = 0;  // set it to zero

            if (AudioManager.instance != null)  // if the Audio Manager exists
            {
                AudioManager.instance.RandomizeSfx(hurt1, hurt2);  // play one of the hurt sounds
            }

            if (this.lives > 1 && this.health == 0)  // no health left but lives remain
            {
                LoseLife();  // lose a life
            }
            else if (this.lives <= 1 && this.health == 0)  // no health and this was the last life
            {
                Debug.Log("Gameover");  // show in the Console that the game is over
                if (AudioManager.instance != null)  // if the Audio Manager exists
                {
                    AudioManager.instance.PlaySingle(gameOverSound);  // play the game over sound
                    AudioManager.instance.musicSource.Stop(); //stop the background music
                }
                NavigationController.GoToGameOverScene();  // load the Game Over screen
            }

            Debug.Log("Player Health:" + this.health.ToString());  // show the health in the Console
            Debug.Log("Player Lives:" + this.lives.ToString());  // show the lives in the Console
            UpdateUI();  // refresh the HUD
            PlayHitReaction();  // start the immunity
        }
    }

    // Damage that comes from somewhere (an enemy, a boss, a hazard): Kael is also knocked away from it, like Level 6.
    public void TakeDamage(int damage, Vector3 from)  // lowers health and knocks Kael away from "from"
    {
        if (this.isImmune == false && this.health - damage > 0)  // if the hit will hurt him but not kill him
        {
            GetComponent<PlayerController>().Knockback(from);  // knock him away
        }
        TakeDamage(damage);  // then take the damage as usual
    }

    // Falling off the rooftops or running out of health costs one life and returns to the checkpoint.
    public void LoseLife()  // costs one life and returns to the checkpoint
    {
        this.lives--;  // one life fewer
        if (this.lives <= 0)  // if no lives are left
        {
            if (AudioManager.instance != null)  // if the Audio Manager exists
            {
                AudioManager.instance.PlaySingle(gameOverSound);  // play the game over sound
                AudioManager.instance.musicSource.Stop();  // stop the music
            }
            NavigationController.GoToGameOverScene();  // load the Game Over screen
            return;  // stop here
        }
        this.health = maxHealth;  // full health again
        FindObjectOfType<LevelManager>().RespawnPlayer();  // back to the checkpoint
        UpdateUI();  // refresh the HUD
    }

    void PlayHitReaction()  // makes Kael immune after a hit
    {
        this.isImmune = true;  // immune now
        this.immunityTime = 0f;  // start counting from zero
    }

    // Used by the dodge: a short immunity without losing health.
    public void MakeImmune(float seconds)  // makes Kael immune for only the given seconds
    {
        this.isImmune = true;  // immune now
        this.immunityTime = immunityDuration - seconds;  // start part-way so it ends after "seconds"
    }

    public void CollectCoin(int coinValue)  // adds to the memory score
    {
        this.coinsCollected = this.coinsCollected + coinValue;  // add the value
        UpdateUI();  // refresh the HUD
    }

    public void UpdateUI()  // refreshes the HUD texts and health bar
    {
        if (HealthBar != null)  // if the health bar exists
        {
            HealthBar.fillAmount = health / (float)maxHealth; //Lab 8: shrink the red bar with health
        }
        if (healthText != null)  // if the health text exists
        {
            healthText.text = "HP " + health + " / " + maxHealth;  // write the health
        }
        if (scoreUI != null)  // if the score text exists
        {
            scoreUI.text = "Memories " + coinsCollected;  // write the score
        }
        if (livesUI != null)  // if the lives text exists
        {
            livesUI.text = "Lives " + lives;  // write the lives
        }
    }
}
