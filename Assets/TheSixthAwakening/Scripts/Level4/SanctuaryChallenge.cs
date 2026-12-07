using UnityEngine;  // gives access to Unity's classes
using System.Collections.Generic;  // lets the script use lists and dictionaries

namespace SixthAwakening.LevelFour  // groups the Level 4 scripts
{
    // Shared timer freezes with pause; each arena ledge has its own cycle.
    public sealed class SanctuaryMovingGround : MonoBehaviour  // a ledge that slides from side to side (and in the arena appears and vanishes)
    {
        public SanctuaryLevel level;  // link to the Level 4 manager
        public bool changing;  // true for the arena ledges that appear and vanish
        private Vector3 origin;  // the centre the ledge slides around
        private Collider2D surface;  // the ledge's collider
        private SpriteRenderer art;  // the ledge's picture
        private float clock;  // the ledge's own timer (stops while paused)
        private float cycle;  // seconds the ledge stays before moving to a new spot
        private int slot;  // which ledge this is (0, 1, 2...)

        public void Setup(SanctuaryLevel owner, bool random, int index)  // sets up the ledge (called by SanctuaryChallenge)
        {
            level = owner;  // link to the level
            changing = random;  // changing or fixed ledge
            slot = index;  // its number
            origin = transform.position;  // start centre
            surface = GetComponent<Collider2D>();  // find its collider
            art = GetComponent<SpriteRenderer>();  // find its picture
            cycle = 6 + index;  // each ledge has a different cycle
        }

        private void FixedUpdate()  // FixedUpdate runs at a steady rate with the physics
        {
            if (!level || !level.Active) return;  // do nothing if the level is not being played
            if (changing && level.Phase != 3)  // changing ledges only exist during the boss fight
            {
                surface.enabled = false;  // no collider
                art.enabled = false;  // hidden
                return;  // stop here
            }
            clock += Time.fixedDeltaTime;  // advance the ledge's timer
            if (changing && clock >= cycle + 2)  // a changing ledge whose cycle is over
            {
                clock = 0;  // restart the timer
                cycle = Random.Range(6f, 9f);  // new random cycle length
                origin = new Vector3(48 + slot * 8 + Random.Range(-1f, 1f), Random.Range(1.5f, 2.8f), 0);  // new random spot in its part of the arena
            }
            bool visible = !changing || clock < cycle;  // hidden only at the end of a changing ledge's cycle
            bool solid = visible && (!changing || clock > 1);  // solid once it has been visible for a second
            Bounds bounds = surface.bounds;  // the ledge's edges
            bool riding = surface.enabled && level.player.velocity.y <= .3f &&  // Kael is standing on the ledge: not rising...
                Mathf.Abs(level.playerBody.bounds.min.y - bounds.max.y) < .15f &&  // ...his feet are at its top...
                level.playerBody.bounds.max.x > bounds.min.x && level.playerBody.bounds.min.x < bounds.max.x;  // ...and he is over it
            Vector3 next = origin + Vector3.right * Mathf.Sin(clock * .8f + slot) * 1.5f;  // next position: sliding left and right
            if (riding && solid) level.player.position += (Vector2)(next - transform.position);  // carry Kael with the ledge
            transform.position = next;  // move the ledge
            surface.enabled = solid;  // solid or not
            art.enabled = visible;  // shown or hidden
            float alpha = changing && (clock < 1 || clock > cycle - 1.2f) ? .35f + .35f * Mathf.Abs(Mathf.Sin(clock * 12)) : 1;  // flicker while appearing or about to vanish
            art.color = new Color(1, 1, 1, alpha);  // apply the see-through value
        }
    }

    public sealed class SanctuaryChallenge : MonoBehaviour  // adds the moving ledges and random trapdoors to Level 4
    {
        private SanctuaryLevel level;  // link to the Level 4 manager
        private readonly List<SpriteRenderer> doors = new List<SpriteRenderer>();  // the trapdoor pictures
        private readonly List<Collider2D> ignored = new List<Collider2D>();  // floors Kael is falling through
        private float fallTime;  // when the fall ends
        private bool falling;  // true while Kael falls through a trapdoor

        private void Start()  // Start runs once when the scene begins
        {
            level = GetComponent<SanctuaryLevel>();  // find the Level 4 manager on this object
            SpriteRenderer template = null;  // the ledge to copy
            int index = 0;  // counts the fixed ledges
            foreach (SpriteRenderer sprite in FindObjectsOfType<SpriteRenderer>())  // go through every picture in the scene
            {
                if (sprite.name != "Optional sanctuary gallery") continue;  // skip anything that is not a gallery ledge
                template = sprite;  // remember it as the one to copy
                sprite.gameObject.AddComponent<SanctuaryMovingGround>().Setup(level, false, index++);  // make it a sliding ledge
            }
            if (template)  // if a ledge was found
            {
                for (int i = 0; i < 3; i++)  // make 3 arena ledges
                {
                    GameObject platform = Instantiate(template.gameObject);  // copy the ledge
                    platform.name = "Changing arena platform " + (i + 1);  // name it
                    platform.transform.position = new Vector3(48 + i * 8, 2, 0);  // place it in the arena
                    platform.GetComponent<SanctuaryMovingGround>().Setup(level, true, i);  // make it a changing ledge
                }
            }
            Texture2D texture = Resources.Load<Texture2D>("SanctuaryTrapdoor");  // load the trapdoor picture
            if (texture)  // if it loaded
            {
                Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100);  // turn it into a sprite
                for (int i = 0; i < 5; i++)  // make 5 trapdoors
                {
                    GameObject door = new GameObject("Random trapdoor " + (i + 1));  // a new empty object
                    // The sanctuary camera renders only the gameplay layer (29).
                    door.layer = 29;  // put it on the gameplay layer
                    door.transform.SetParent(transform);  // keep it under this object
                    SpriteRenderer art = door.AddComponent<SpriteRenderer>();  // add a Sprite Renderer
                    art.sprite = sprite;  // use the trapdoor picture
                    art.sortingOrder = 20;  // draw it above the floor
                    // Drawn flat and set into the floor, not standing on top of it.
                    door.transform.localScale = new Vector3(DoorWidth / sprite.bounds.size.x, DoorHeight / sprite.bounds.size.y, 1);  // scale it to the door's size
                    doors.Add(art);  // remember it
                }
            }
            ResetHazards();  // place the trapdoors
        }

        public void ResetHazards()  // places the trapdoors again (also after a lost life)
        {
            if (!level) return;  // do nothing before Start
            foreach (Collider2D floor in ignored)  // every floor Kael was falling through
            {
                if (floor) Physics2D.IgnoreCollision(level.playerBody, floor, false);  // make it solid for Kael again
            }
            ignored.Clear();  // forget them
            falling = false;  // not falling
            List<Vector2> blocked = BlockedSpans();  // places doors must avoid
            List<float> placed = new List<float>();  // places used by doors already set
            for (int i = 0; i < doors.Count; i++)  // for each door
            {
                float x = 0, surface = 0;  // its x and the floor height there
                bool found = false;  // no place found yet
                // Spread the doors along the route: each one is picked inside its own slice, then checked.
                float sliceStart = RouteStart + i * (RouteEnd - RouteStart) / doors.Count;  // start of this door's slice of the route
                float sliceEnd = sliceStart + (RouteEnd - RouteStart) / doors.Count;  // end of this door's slice
                for (int attempt = 0; attempt < 60 && !found; attempt++)  // try up to 60 places
                {
                    x = attempt < 40 ? Random.Range(sliceStart, sliceEnd) : Random.Range(RouteStart, RouteEnd);  // first in its slice, then anywhere on the route
                    found = Clear(x, blocked, placed) && FloorAt(x, out surface);  // good if nothing is in the way and there is floor under it
                }

                doors[i].gameObject.SetActive(found);  // show the door only if a place was found
                if (!found) continue;  // skip it otherwise
                placed.Add(x);  // remember its place
                // Top edge flush with the walkable surface.
                doors[i].transform.position = new Vector3(x, surface + .02f - DoorHeight / 2, 0);  // set it into the floor
                doors[i].color = Color.white;  // normal colour
            }
        }

        // The pre-arena corridor (x 4-42) is filled by binding pools, checkpoints and the False Mira beat,
        // so in practice the doors land on the open arena floor between its pools.
        private const float DoorWidth = 2.2f, DoorHeight = .42f, RouteStart = 5, RouteEnd = 72, Gap = 5, Margin = .8f;  // door size, route limits, space between doors, space around blocked places

        // Places a door must keep away from: pools, checkpoints, the story beats, the arena entrance and the exit.
        private List<Vector2> BlockedSpans()  // lists the places doors must stay away from
        {
            var spans = new List<Vector2>  // the fixed places
            {
                new Vector2(-10, 4),   // level start
                new Vector2(27, 35),   // False Mira, altar binding and the refusal beat
                new Vector2(41, 47),   // arena entrance (boss fight starts at x = 44)
                new Vector2(74, 100),  // mirror exit passage
            };
            foreach (SanctuaryTrap trap in FindObjectsOfType<SanctuaryTrap>())  // every floor trap
            {
                Bounds b = trap.GetComponent<Collider2D>() ? trap.GetComponent<Collider2D>().bounds :  // the trap's collider edges, if it has one...
                    trap.GetComponent<Renderer>() ? trap.GetComponent<Renderer>().bounds : new Bounds(trap.transform.position, Vector3.one);  // ...or its picture's edges, or a 1 unit box
                spans.Add(new Vector2(b.min.x, b.max.x));  // block that span
            }
            foreach (SixthAwakening.Finale.LevelCheckpoint marker in FindObjectsOfType<SixthAwakening.Finale.LevelCheckpoint>())  // every checkpoint
            {
                float cx = marker.transform.position.x;  // its x position
                spans.Add(new Vector2(cx - 1, cx + 1));  // block 1 unit on each side
            }
            foreach (float cx in new[] { 18f, 36f })  // the two awakening checkpoints
            {
                spans.Add(new Vector2(cx - 1, cx + 1)); // awakening checkpoints (E to activate)
            }
            return spans;  // give the list back
        }

        private static bool Clear(float x, List<Vector2> blocked, List<float> placed)  // true if a door at x keeps clear of blocked places and other doors
        {
            float half = DoorWidth / 2 + Margin;  // half the door plus the margin
            foreach (Vector2 span in blocked)  // every blocked place
            {
                if (x + half > span.x && x - half < span.y) return false;  // overlap: not clear
            }
            foreach (float other in placed)  // every door already placed
            {
                if (Mathf.Abs(other - x) < Gap) return false;  // too close: not clear
            }
            return true;  // clear
        }

        // The door must sit on continuous static floor across its whole width (never over a gap).
        private static bool FloorAt(float x, out float surface)  // true if there is solid floor under the whole door; gives back the floor height
        {
            surface = 0;  // no height yet
            float[] probes = { x - DoorWidth / 2, x, x + DoorWidth / 2 };  // check the left edge, middle and right edge
            for (int p = 0; p < probes.Length; p++)  // for each check
            {
                float top = float.NaN;  // no floor found yet
                foreach (RaycastHit2D hit in Physics2D.RaycastAll(new Vector2(probes[p], 1.2f), Vector2.down, 3f))  // everything below that point
                {
                    Collider2D c = hit.collider;  // the collider that was hit
                    if (c.isTrigger || c.attachedRigidbody || c.GetComponent<SanctuaryMovingGround>()) continue;  // skip triggers, moving bodies and sliding ledges
                    top = hit.point.y;  // the floor's height
                    break;  // stop at the first floor
                }
                if (float.IsNaN(top) || top < -.6f || top > .6f) return false;  // no floor, or a floor at the wrong height: not allowed
                if (p == 1) surface = top;  // use the middle's height
            }
            return true;  // floor under the whole door
        }

        private void Update()  // Update runs once every frame
        {
            if (!level.Active) return;  // do nothing if the level is not being played
            if (falling)  // while Kael falls through a trapdoor
            {
                // Restore collision only after the checkpoint reset.
                level.player.velocity = new Vector2(0, -6);  // keep him falling
                if (Time.time >= fallTime) level.LoseLife();  // when the fall ends, lose a life
                return;  // stop here
            }
            foreach (SpriteRenderer door in doors)  // every trapdoor
            {
                if (!door.gameObject.activeSelf) continue;  // skip doors that were not placed
                if (Mathf.Abs(level.player.position.x - door.transform.position.x) > .75f ||  // skip it unless Kael is on it...
                    level.player.position.y > .3f || !level.Grounded) continue;  // ...at floor level and standing
                falling = true;  // Kael falls
                fallTime = Time.time + 1;  // the fall lasts 1 second
                door.color = new Color(.25f, .1f, .3f, .5f);  // darken the open door
                foreach (Collider2D floor in FindObjectsOfType<Collider2D>())  // every collider in the scene
                {
                    if (floor == level.playerBody || floor.isTrigger || floor.attachedRigidbody) continue;  // skip Kael, triggers and moving bodies
                    Physics2D.IgnoreCollision(level.playerBody, floor, true);  // let Kael fall through it
                    ignored.Add(floor);  // remember it
                }
                level.Sound(level.impact);  // play the impact sound
                break;  // only one door at a time
            }
        }
    }
}
