using UnityEngine;  // gives access to Unity's classes

namespace SixthAwakening.LevelFour  // groups the Level 4 scripts
{
    // Presentation only: combat and health remain in SanctuaryLevel.
    public class SanctuaryFeedback : MonoBehaviour  // sword trail, sparks and movement sounds for Level 4
    {
        public SanctuaryLevel level;  // link to the Level 4 manager
        public SpriteRenderer slash;  // the sword slash picture
        public ParticleSystem sparks;  // the spark particles
        public AudioClip step;  // footstep sound
        public AudioClip jump;  // jump sound
        public AudioClip land;  // landing sound
        public AudioClip complete;  // level complete sound
        private float nextStep;  // earliest time for the next footstep
        private bool grounded;  // was Kael on the ground last frame?
        private int hits;  // sword hits counted last frame
        private int damage;  // damage events counted last frame
        private int parries;  // parries counted last frame
        private bool finished;  // was the level complete last frame?
        public void Burst(Vector3 point)  // plays a burst of sparks at a point
        {
            sparks.transform.position = point;  // move the sparks there
            sparks.Emit(12);  // release 12 sparks
        }
        void LateUpdate()  // LateUpdate runs after the level has updated
        {
            if (level.Paused) return;  // do nothing while paused
            slash.enabled = level.Active && level.AttackAge >= .12f && level.AttackAge <= .28f;  // show the slash only in the middle of a strike
            if (slash.enabled)  // if the slash is showing
            {
                slash.transform.position = level.player.position + new Vector2(level.Facing * 1.05f, 1);  // put it in front of Kael
                slash.transform.localScale = new Vector3(1.7f, .15f, 1);  // long and thin
                slash.transform.rotation = Quaternion.Euler(0, 0, level.Facing * (45 - 180 * (level.AttackAge - .13f)));  // swing it down through the strike
            }
            if (level.Active)  // while the level is being played
            {
                if (grounded && !level.Grounded && level.player.velocity.y > 1) level.Sound(jump);  // Kael just left the ground going up: jump sound
                if (!grounded && level.Grounded) level.Sound(land);  // Kael just landed: landing sound
                if (level.Grounded && Mathf.Abs(level.player.velocity.x) > 1 && Time.time > nextStep)  // walking on the ground and a step is due
                {
                    level.Sound(step);  // footstep sound
                    nextStep = Time.time + .3f;  // next step in 0.3 seconds
                }
            }
            grounded = level.Grounded;  // remember for next frame
            if (hits != level.Hits || parries != level.Parries)  // a new sword hit or parry happened
            {
                sparks.transform.position = level.player.position + new Vector2(level.Facing, 1);  // sparks in front of Kael
                sparks.Emit(12);  // release them
            }
            if (damage != level.DamageEvents)  // Kael was just hurt
            {
                sparks.transform.position = level.player.position + Vector2.up;  // sparks on Kael
                sparks.Emit(12);  // release them
            }
            hits = level.Hits;  // remember the hit count
            damage = level.DamageEvents;  // remember the damage count
            parries = level.Parries;  // remember the parry count
            if (level.Completed && !finished) level.Sound(complete);  // the level was just completed: play the complete sound
            finished = level.Completed;  // remember for next frame
        }
    }
}
