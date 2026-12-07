using UnityEngine;  // gives access to Unity's classes
namespace SixthAwakening.LevelFour  // groups the Level 4 scripts
{
    public sealed class SanctuaryTrap : MonoBehaviour  // a floor trap that glows and burns on a repeating timer
    {
        public SanctuaryLevel level;  // link to the Level 4 manager
        public float offset;  // shifts this trap's timer so traps do not fire together
        public float cycle = 3.5f;  // seconds in one full cycle
        public float activeDuration = 1.2f;  // seconds of the cycle that burn
        public int damage = 12;  // health lost while standing on it when hot
        public bool arenaOnly;  // true if it only works during the boss fight
        private SpriteRenderer art;  // the trap's picture
        private float start;  // time the timer started
        public bool Hot  // true while the trap burns
        {
            get  // worked out every time it is read
            {
                if (arenaOnly && level.Phase != 3) return false;  // arena traps are off before the boss fight
                return Mathf.Repeat(Time.time - start + offset, cycle) > cycle - activeDuration;  // hot during the last part of each cycle
            }
        }
        public void ResetTrap() { start = Time.time; }  // restarts the timer
        void Awake() { art = GetComponent<SpriteRenderer>(); start = Time.time; }  // Awake runs before Start: find the picture and start the timer
        void Update()  // Update runs once every frame
        {
            if (art) art.color = Hot ? new Color(.8f, .2f, 1, .85f) : new Color(1, .7f, .2f, .35f);  // violet when hot, faint orange when safe
        }
        void OnTriggerStay2D(Collider2D other)  // called every physics step while something is inside the trap
        {
            if (other == level.playerBody && Hot) level.Hurt(damage, transform.position);  // hurt Kael and knock him off the trap if he is inside while it is hot
        }
    }
}
