using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 5 (animated particle effect): a sealed glass voice vessel in Level 3.
// Jumping into it from below (or striking it) swaps the sprite to a shattered one, then removes it
// and releases what was trapped inside (a Memory Record).
public class BrickBreak : MonoBehaviour  // the breakable vessel script
{
    public Sprite explodedBlock;          //the shattered vessel
    public GameObject hiddenItem;         //appears when the vessel breaks
    public AudioClip breakSound;  // sound played when the vessel shatters
    private SpriteRenderer spriteRenderer;  // the component that draws the vessel's picture
    private bool broken = false;  // stops the vessel from breaking twice

    void Start()  // Start runs once when the scene begins
    {
        spriteRenderer = GetComponent<SpriteRenderer>();  // find the vessel's Sprite Renderer
        if (hiddenItem != null)  // if the vessel hides an item
        {
            hiddenItem.SetActive(false);  // hide the item until the vessel breaks
        }
    }

    void OnCollisionEnter2D(Collision2D collision)  // called when something solid bumps into the vessel
    {
        //the player hits it from below: his y position is lower than the vessel's
        if (collision.gameObject.tag == "Player" && collision.transform.position.y < transform.position.y)  // only the player, and only when he hits it from below
        {
            Break();  // shatter the vessel
        }
    }

    public void Break()  // breaks the vessel (also called by the player's sword)
    {
        if (broken) return;  // do nothing if it is already broken
        broken = true;  // remember that it is broken
        spriteRenderer.sprite = explodedBlock;  // swap to the shattered picture
        if (AudioManager.instance != null)  // if the Audio Manager exists
        {
            AudioManager.instance.PlaySingle(breakSound);  // play the breaking sound
        }
        if (hiddenItem != null)  // if the vessel hides an item
        {
            hiddenItem.SetActive(true);  // show the item
        }
        Destroy(gameObject, 0.4f); //remove the shattered vessel after a moment
    }
}
