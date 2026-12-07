using UnityEngine;  // gives access to Unity's classes

namespace SixthAwakening.LevelSix  // groups the Level 6 layout helpers
{
    // Saved in the scene for editing; the runtime uses the real actors and backdrop.
    public sealed class EditLayoutOnly : MonoBehaviour  // hides an object that is only there to help edit the scene
    {
        void Awake()  // Awake runs before Start
        {
            gameObject.SetActive(false);  // switch the object off when the game runs
        }
    }
}
