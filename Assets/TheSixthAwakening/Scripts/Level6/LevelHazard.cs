using UnityEngine;  // gives access to Unity's classes

namespace SixthAwakening.Finale  // groups the Level 6 scripts
{
    public sealed class LevelHazard : MonoBehaviour  // a Level 6 hazard: pulses, patrols, flies, follows or swings
    {
        public FinalLevel level;  // link to the Level 6 manager
        public int stage = 1;  // which stage it belongs to
        public enum Mode  // the ways a hazard can move
        {
            Pulse,  // turns on and off in place
            Patrol,  // walks left and right
            Flying,  // flies in a loop
            Following,  // follows Kael
            Pendulum,  // swings like a pendulum
            Spawned  // appears when Kael comes close
        }

        public Mode mode;  // how this hazard moves
        public float period = 3;  // seconds in one cycle
        public float phase;  // shifts its timer so hazards do not move together
        public float range = 2;  // how far it moves
        public int damage = 15;  // health it takes from Kael
        private Vector3 origin;  // where it starts
        private SpriteRenderer visual;  // its picture
        private bool started;  // true once Awake has run
        public bool Active { get; private set; }  // true while it hurts

        void Awake()  // Awake runs before Start
        {
            origin = transform.position;  // remember the start position
            visual = GetComponent<SpriteRenderer>();  // find the picture
            started = true;  // ready
        }

        public void ResetHazard()  // puts the hazard back (new attempt)
        {
            if (started)  // if Awake has run
            {
                transform.position = origin;  // back to the start
            }

            var target = GetComponent<DamageTarget>();  // if it can be damaged
            if (target)  // if so
            {
                target.ResetTarget();  // full health again
            }
        }

        void Update()  // Update runs once every frame
        {
            if (!level || level.Paused)  // no level, or paused
            {
                return;  // do nothing
            }

            bool inStage = level.Stage == stage;  // is this hazard's stage being played?
            float t = level.StageTime + phase, cycle = Mathf.Repeat(t, period);  // its time, and how far through the cycle it is
            Active = inStage && (mode != Mode.Pulse || cycle > period * .55f);  // in its stage, and pulses only hurt in the second half of the cycle
            if (mode == Mode.Spawned)  // spawned hazards
            {
                Active = inStage && level.Player.position.x > origin.x - 4;  // hurt only when Kael is close
            }

            if (visual)  // if it has a picture
            {
                visual.color = !inStage ? new Color(.25f, .2f, .35f, .2f) : Active ? new Color(1, .25f, .15f, .9f) : new Color(1, .7f, .2f, .35f);  // faint when not in its stage, red when it hurts, orange when safe
            }

            if (!inStage || !level.Interactive)  // not in its stage, or Kael cannot act
            {
                return;  // stop here
            }

            if (mode == Mode.Patrol)  // patrol
            {
                transform.position = origin + Vector3.right * Mathf.Sin(t * 1.4f) * range;  // walk left and right
            }

            if (mode == Mode.Flying)  // flying
            {
                transform.position = origin + new Vector3(Mathf.Sin(t) * range, Mathf.Sin(t * 2) * .6f, 0);  // fly in a figure-eight
            }

            if (mode == Mode.Following || mode == Mode.Spawned)  // following or spawned
            {
                float x = Mathf.Clamp(level.Player.position.x, origin.x - range, origin.x + range);  // Kael's x, kept inside its range
                transform.position = Vector3.MoveTowards(transform.position, new Vector3(x, origin.y + Mathf.Sin(t * 2) * .25f, 0), 1.8f * Time.deltaTime);  // drift towards him, bobbing a little
            }
        }

        void OnTriggerStay2D(Collider2D other)  // called every physics step while something is inside it
        {
            if (Active && other == level.PlayerCollider)  // Kael is inside while it hurts
            {
                level.Hurt(damage, transform.position);  // hurt him and knock him away
            }
        }

        void OnTriggerEnter2D(Collider2D other)  // called when something enters it
        {
            if (!Active || other != level.PlayerCollider)  // not hurting, or not Kael
            {
                return;  // stop here
            }

            if (mode == Mode.Flying && level.Player.velocity.y < -.2f && level.Player.position.y > transform.position.y + .1f)  // a flying hazard that Kael lands on from above
            {
                var target = GetComponent<DamageTarget>();  // can it be damaged?
                if (target)  // if so
                {
                    target.Hit(100);  // break it
                }

                level.Player.velocity = new Vector2(level.Player.velocity.x, 9);  // bounce Kael up
                level.Impact(transform.position, Color.cyan);  // cyan sparks
            }
        }
    }
}
