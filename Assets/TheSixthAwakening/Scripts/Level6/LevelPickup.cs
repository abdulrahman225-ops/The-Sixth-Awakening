using UnityEngine;  // gives access to Unity's classes

namespace SixthAwakening.Finale  // groups the Level 6 scripts
{
    public sealed class LevelPickup : MonoBehaviour  // a collectable item in Level 6
    {
        public FinalLevel level;  // link to the Level 6 manager
        public string id;  // the item's name for the inventory
        public int stage = 1;  // which stage it belongs to
        public int value = 5;  // points it is worth
        public int healing;  // health it gives back
        public int stamina;  // energy it gives back
        void OnTriggerEnter2D(Collider2D other)  // called when something enters the item
        {
            if (other == level.PlayerCollider && level.Interactive)  // Kael touches it while he can act
            {
                level.Collect(this);  // let the level collect it
            }
        }
    }
}
