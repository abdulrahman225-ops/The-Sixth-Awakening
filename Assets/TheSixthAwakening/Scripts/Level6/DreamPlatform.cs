using UnityEngine;  // gives access to Unity's classes

namespace SixthAwakening.Finale  // groups the Level 6 scripts
{
    public sealed class DreamPlatform : MonoBehaviour  // a Level 6 platform that floats up and down, or tips over on a hinge
    {
        public FinalLevel level;  // link to the Level 6 manager
        public bool hinged;  // true for a hinged platform that drops
        public float range = .65f;  // how far a floating platform moves
        public float speed = 1;  // how fast a floating platform moves
        private Vector2 origin;  // where the platform starts
        private Rigidbody2D body;  // the platform's physics body
        private HingeJoint2D hinge;  // the hinge (for hinged platforms)
        private float releaseAt = -1;  // when the hinge lets go (-1 = not yet)
        private float resetAt;  // when the platform is put back
        void Awake()  // Awake runs before Start
        {
            body = GetComponent<Rigidbody2D>();  // find the Rigidbody 2D
            hinge = GetComponent<HingeJoint2D>();  // find the Hinge Joint 2D
            origin = body.position;  // remember the start position
        }

        void FixedUpdate()  // FixedUpdate runs at a steady rate with the physics
        {
            if (level.Paused)  // while paused
            {
                return;  // do nothing
            }

            if (hinged)  // hinged platform
            {
                if (releaseAt > 0 && Time.time > releaseAt)  // Kael stood on it and the delay is over
                {
                    hinge.useMotor = true;  // the motor swings it down
                    if (Time.time > resetAt)  // when it is time to put it back
                    {
                        body.simulated = false;  // stop physics for a moment
                        body.position = origin;  // back to the start position
                        body.rotation = 0;  // flat again
                        body.simulated = true;  // physics on again
                        hinge.useMotor = false;  // motor off
                        releaseAt = -1;  // ready to drop again
                    }
                }
            }
            else  // floating platform
            {
                Vector2 next = origin + Vector2.up * Mathf.Sin(Time.time * speed) * range;  // next position on the up and down wave
                Vector2 delta = next - body.position;  // how far it moves this step
                if (level.Grounded && Mathf.Abs(level.Player.position.x - body.position.x) < 1 && Mathf.Abs(level.Player.position.y - body.position.y) < .25f)  // Kael is standing on it
                {
                    level.Player.position += delta;  // carry him with it
                }

                body.MovePosition(next);  // move the platform
            }
        }

        void OnCollisionEnter2D(Collision2D hit)  // called when something solid touches the platform
        {
            if (!hinged || hit.collider != level.PlayerCollider || releaseAt > 0)  // only hinged platforms, only Kael, and only once
            {
                return;  // stop here
            }

            releaseAt = Time.time + .45f;  // drop after 0.45 seconds
            resetAt = Time.time + 3;  // put it back after 3 seconds
        }
    }
}
