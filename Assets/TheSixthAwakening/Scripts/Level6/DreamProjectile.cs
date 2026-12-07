using UnityEngine;  // gives access to Unity's classes

namespace SixthAwakening.Finale  // groups the Level 6 scripts
{
    public sealed class DreamProjectile : MonoBehaviour  // a magic shot in Level 6 (enemy shots and Mira's bolts)
    {
        private FinalLevel level;  // link to the Level 6 manager
        private Vector2 velocity;  // direction and speed
        private bool friendly;  // true if it belongs to Kael's side
        private int type;  // 0 normal, 1 heavy (cannot be parried), 2 homing, 3 aimed at Mira
        private float life;  // seconds left before it disappears
        private float age;  // seconds since it was fired
        private SpriteRenderer visual;  // the shot's picture
        private readonly RaycastHit2D[] hits = new RaycastHit2D[16];  // reusable list for hits
        public bool Friendly  // tells other scripts whose side the shot is on
        {
            get  // worked out every time it is read
            {
                return friendly;  // the stored value
            }
        }

        public void Init(FinalLevel owner, Vector2 direction, bool ally, int pattern)  // sets up a new shot (called when it is fired)
        {
            level = owner;  // link to the level
            velocity = direction;  // speed and direction
            friendly = ally;  // whose side
            type = pattern;  // which kind
            life = 6;  // lasts 6 seconds
            visual = GetComponent<SpriteRenderer>();  // find the picture
            visual.color = ally ? Color.cyan : type == 1 ? new Color(1, .65f, .1f) : Color.magenta;  // cyan for friendly, orange for heavy, pink for the rest
        }

        void FixedUpdate()  // FixedUpdate runs at a steady rate with the physics
        {
            if (!level)  // if it was not set up
            {
                return;  // do nothing
            }

            if (level.Paused || !level.Interactive)  // while paused or while Kael cannot act
            {
                return;  // wait
            }

            life -= Time.fixedDeltaTime;  // count its life down
            if (life <= 0)  // if its life is over
            {
                Destroy(gameObject);  // remove it
                return;  // stop here
            }

            age += Time.fixedDeltaTime;  // count its age
            if (type == 2 && !friendly && age < 1.5f)  // a homing enemy shot in its first 1.5 seconds
            {
                Vector2 target = (level.Player.position + Vector2.up) - (Vector2)transform.position;  // direction to Kael's chest
                velocity = Vector2.Lerp(velocity, target.normalized * 5, Time.fixedDeltaTime * .7f);  // slowly turn towards him
            }

            Vector2 displacement = velocity * Time.fixedDeltaTime;  // how far it moves this step
            int count = Physics2D.CircleCastNonAlloc(transform.position, .16f, displacement.normalized, hits, displacement.magnitude, 1 << 30);  // check everything along the way on layer 30 (Level 6 gameplay)
            for (int i = 0; i < count; i++)  // for every hit
            {
                var hit = hits[i].collider;  // the collider that was hit
                if (hit.gameObject == gameObject)  // if it is the shot itself
                {
                    continue;  // skip it
                }

                if (!friendly && hit == level.PlayerCollider)  // an enemy shot reaches Kael
                {
                    if (type != 1 && level.TryParry(transform.position))  // not heavy, and Kael parried it
                    {
                        friendly = true;  // it is Kael's now
                        velocity = -velocity.normalized * 10;  // send it back fast
                        visual.color = Color.cyan;  // turn it cyan
                        return;  // stop here
                    }

                    level.Hurt(type == 1 ? 18 : 16, transform.position);  // hurt Kael (heavier for heavy shots) and knock him away
                    Destroy(gameObject);  // remove the shot
                    return;  // stop here
                }

                var target = hit.GetComponentInParent<DamageTarget>();  // is it a target Kael can damage?
                if (friendly && target)  // a friendly shot hits a target
                {
                    target.Hit(24);  // damage it
                    level.ProjectileHit();  // count the hit
                    level.Impact(hit.bounds.center, Color.cyan);  // sparks at the target
                    Destroy(gameObject);  // remove the shot
                    return;  // stop here
                }

                if (!hit.isTrigger && hit != level.PlayerCollider && !target && type != 1)  // it hit a wall or floor (heavy shots pass through)
                {
                    Destroy(gameObject);  // remove the shot
                    return;  // stop here
                }
            }

            transform.position += (Vector3)displacement;  // move the shot
            if (type == 3 && !friendly && Vector2.Distance(transform.position, new Vector2(114, 1)) < .6f)  // an enemy shot aimed at Mira reaches her
            {
                level.DamageCaptive(12);  // hurt Mira
                Destroy(gameObject);  // remove the shot
            }
        }
    }
}
