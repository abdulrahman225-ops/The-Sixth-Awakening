using UnityEngine;  // gives access to Unity's classes
using SixthAwakening.LevelFour;  // lets it talk to the Level 4 manager

namespace SixthAwakening.Finale  // groups the Level 6 scripts
{
    // Both chapters use the same trigger, saved position and activation colour.
    public sealed class LevelCheckpoint : MonoBehaviour  // a checkpoint sign used in Levels 4 and 6
    {
        public FinalLevel level;  // link to the Level 6 manager (empty in Level 4)
        public SanctuaryLevel sanctuary;  // link to the Level 4 manager (empty in Level 6)
        public Vector2 respawn;  // where Kael comes back after losing a life
        private bool reached;  // true once Kael touched it
        private Color restingColor;  // the sign's normal colour
        void Awake()  // Awake runs before Start
        {
            restingColor = GetComponent<SpriteRenderer>().color;  // remember the normal colour
        }
        public void ResetCheckpoint()  // makes the checkpoint unused again
        {
            reached = false;  // not reached
            if (restingColor == default(Color)) restingColor = GetComponent<SpriteRenderer>().color;  // if the colour was not saved yet, save it now
            GetComponent<SpriteRenderer>().color = restingColor;  // normal colour
        }
        void OnTriggerEnter2D(Collider2D other)  // called when something enters the checkpoint
        {
            if (reached) return;  // only once (respawning on it after a fall does not heal again)
            if (sanctuary != null)  // in Level 4
            {
                if (other != sanctuary.playerBody) return;  // only Kael
                sanctuary.SetCheckpoint(respawn);  // save this checkpoint in Level 4 (restores full health)
            }
            else  // in Level 6
            {
                if (level == null || other != level.PlayerCollider || level.Stage != 1) return;  // only Kael, only in stage 1
                level.SetCheckpoint(respawn);  // save this checkpoint in Level 6 (restores full health)
            }
            reached = true;  // reached now
            GetComponent<SpriteRenderer>().color = new Color(.85f, 1, .9f);  // light up the sign
        }
    }
}
