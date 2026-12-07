using UnityEngine;  // gives access to Unity's classes

namespace SixthAwakening.Finale  // groups the Level 6 scripts
{
    public sealed class DamageTarget : MonoBehaviour  // something in Level 6 that Kael's sword can damage
    {
        public FinalLevel level;  // link to the Level 6 manager
        public enum Kind  // the kinds of target
        {
            Boss,  // the Dream Sovereign or Veyr
            Engine,  // one of the dream engines
            Chain,  // a chain holding Mira
            Ward,  // the stage 4 ward
            Construct  // a dream construct enemy
        }

        public Kind kind;  // what kind this target is
        public int maximum = 70;  // health it starts with
        public int health = 70;  // health it has now
        public void ResetTarget()  // puts the target back (new attempt)
        {
            health = maximum;  // full health
            foreach (var r in GetComponentsInChildren<SpriteRenderer>())  // every picture of the target
            {
                r.enabled = true;  // show it
            }

            foreach (var c in GetComponentsInChildren<Collider2D>())  // every collider of the target
            {
                c.enabled = true;  // switch it on
            }
        }

        public void Hit(int amount)  // called when Kael's sword hits it
        {
            if (!level || !level.Interactive || health <= 0)  // no level, Kael cannot act, or already broken
            {
                return;  // stop here
            }

            if (kind == Kind.Boss)  // if it is the boss
            {
                level.BossHit(amount);  // the level handles boss damage
                return;  // stop here
            }

            if (kind == Kind.Ward)  // if it is the ward
            {
                level.DamageWard();  // the level handles ward damage
                health = level.WardHealth;  // copy the ward's health from the level
            }
            else  // otherwise
            {
                health = Mathf.Max(0, health - amount);  // lose health, not below zero
            }

            if (health == 0)  // if it is broken now
            {
                foreach (var r in GetComponentsInChildren<SpriteRenderer>())  // every picture
                {
                    r.enabled = false;  // hide it
                }

                foreach (var c in GetComponentsInChildren<Collider2D>())  // every collider
                {
                    c.enabled = false;  // switch it off
                }
            }
        }
    }
}
