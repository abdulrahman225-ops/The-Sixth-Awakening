using UnityEngine;  // gives access to Unity's classes

namespace SixthAwakening.LevelFour  // groups the Level 4 scripts
{
    public sealed class SanctuaryTarget : MonoBehaviour  // a ward crystal, or the false Mira's binding, that Kael can strike
    {
        public SanctuaryLevel level;  // link to the Level 4 manager
        public bool binding;  // true for the false Mira's binding
        public int Health { get; private set; } = 56;  // hits left before the crystal breaks

        public void ResetTarget(bool visible)  // puts the crystal back
        {
            Health = 56;  // full health again
            GetComponent<SpriteRenderer>().enabled = visible;  // show or hide its picture
            GetComponent<Collider2D>().enabled = visible;  // switch its collider on or off
        }

        public void Hit(int damage)  // called when Kael's sword hits it
        {
            if (binding)  // if it is the binding
            {
                if (level.Questioned && !level.Refused)  // Kael has heard her and refused
                {
                    FindObjectOfType<SanctuaryFeedback>().Burst(transform.position);  // show a burst
                    level.Sound(level.impact);  // play the impact sound
                }
                level.BreakBinding();  // break the binding
                return;  // stop here
            }

            if (Health <= 0)  // already broken
            {
                return;  // stop here
            }

            FindObjectOfType<SanctuaryFeedback>().Burst(transform.position);  // show a burst
            Health = Mathf.Max(0, Health - damage);  // lose health
            level.Sound(level.impact);  // play the impact sound
            if (Health == 0)  // if it is broken now
            {
                GetComponent<SpriteRenderer>().enabled = false;  // hide it
                GetComponent<Collider2D>().enabled = false;  // switch off its collider
            }
        }
    }
}
