using UnityEngine;  // gives access to Unity's classes

namespace SixthAwakening.LevelFour  // groups the Level 4 scripts
{
    public sealed class SanctuaryPropAnimation : MonoBehaviour  // loops a short picture animation on a prop (candles, banners)
    {
        public Sprite[] frames;  // the animation pictures
        public float fps = 5;  // pictures per second
        private SpriteRenderer visual;  // the prop's Sprite Renderer
        void Awake()  // Awake runs before Start
        {
            visual = GetComponent<SpriteRenderer>();  // find the Sprite Renderer
        }

        void Update()  // Update runs once every frame
        {
            if (visual && frames != null && frames.Length > 0)  // if there is a renderer and some pictures
            {
                visual.sprite = frames[(int)(Time.time * fps) % frames.Length];  // show the picture for the current time, looping
            }
        }
    }
}
