using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 5 (Hinge Joint 2D): a weak rooftop ledge. When Kael stands on it, it cracks for 2 seconds
// and then swings down like a trapdoor around its hinge. It is put back when the player respawns.
public class CrumblingLedge : MonoBehaviour  // the crumbling ledge script, attached to each weak ledge
{
    public float crackTime = 2f;          //how long the ledge shakes before it gives way
    public AudioClip crackSound;  // sound when the ledge starts to crack
    public Transform art;                 //the ledge tiles (shaken and reddened while cracking)

    private Rigidbody2D body;  // the ledge's physics body
    private HingeJoint2D hinge;  // the hinge the ledge swings around
    private SpriteRenderer[] tiles;  // every tile picture of the ledge
    private Vector3 startPosition;  // where the ledge starts (to put it back later)
    private Quaternion startRotation;  // how the ledge is turned at the start
    private bool cracking = false;  // true while the ledge is shaking
    private float crackTimer = 0f;  // time left before the ledge falls

    void Start()  // Start runs once when the scene begins
    {
        body = GetComponent<Rigidbody2D>();  // find the Rigidbody 2D
        hinge = GetComponent<HingeJoint2D>();  // find the Hinge Joint 2D
        tiles = art.GetComponentsInChildren<SpriteRenderer>();  // find all the tile pictures
        startPosition = transform.position;  // remember the start position
        startRotation = transform.rotation;  // remember the start rotation
        ResetLedge();  // make sure the ledge starts fixed in place
    }

    void OnCollisionEnter2D(Collision2D collision)  // called when something solid touches the ledge
    {
        if (collision.gameObject.tag == "Player" && !cracking && body.bodyType == RigidbodyType2D.Kinematic)  // the player steps on a ledge that is still fixed and not already cracking
        {
            cracking = true;  // start cracking
            crackTimer = crackTime;  // full crack time
            if (AudioManager.instance != null)  // if the Audio Manager exists
            {
                AudioManager.instance.PlaySingle(crackSound);  // play the crack sound
            }
        }
    }

    void Update()  // Update runs once every frame
    {
        if (cracking)  // while the ledge is cracking
        {
            crackTimer = crackTimer - Time.deltaTime;  // count down
            //shake and redden so the player can see the ledge is about to fall
            art.localPosition = new Vector3(Random.Range(-0.04f, 0.04f), 0, 0);  // shake the tiles a little
            SetColour(Color.Lerp(Color.white, new Color(1f, 0.45f, 0.3f), 1 - crackTimer / crackTime));  // turn the tiles redder as the time runs out
            if (crackTimer <= 0)  // when time is up
            {
                cracking = false;  // stop cracking
                art.localPosition = Vector3.zero;  // tiles back in place
                body.bodyType = RigidbodyType2D.Dynamic; //gravity now pulls the free end down
                hinge.enabled = true;                    //the hinge keeps the other end fixed
            }
        }
    }

    void SetColour(Color colour)  // tints every tile
    {
        foreach (SpriteRenderer tile in tiles)  // go through every tile
        {
            tile.color = colour;  // set its colour
        }
    }

    public void ResetLedge()  // puts the ledge back (called on respawn)
    {
        cracking = false;  // not cracking
        hinge.enabled = false;  // hinge off so it cannot swing
        body.bodyType = RigidbodyType2D.Kinematic;  // kinematic: the ledge stays still
        body.velocity = Vector2.zero;  // no movement
        body.angularVelocity = 0;  // no spinning
        transform.position = startPosition;  // back to the start position
        transform.rotation = startRotation;  // back to the start rotation
        art.localPosition = Vector3.zero;  // tiles back in place
        SetColour(Color.white);  // normal colour
    }
}
