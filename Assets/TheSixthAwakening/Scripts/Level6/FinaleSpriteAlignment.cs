using UnityEngine;  // gives access to Unity's classes

namespace SixthAwakening.Finale  // groups the Level 6 scripts
{
    // Local sprite replacements preserve source art and animation-controller references.
    [ExecuteAlways, DefaultExecutionOrder(500)]  // also runs in the editor, after other scripts
    public sealed class FinaleSpriteAlignment : MonoBehaviour  // swaps an animation picture for a better-lined-up copy
    {
        public Sprite[] originals;  // pictures the animation uses
        public Sprite[] aligned;  // lined-up copies, in the same order
        void LateUpdate()  // LateUpdate runs after the animation has picked a picture
        {
            var r = GetComponent<SpriteRenderer>();  // the Sprite Renderer
            if (!r || !r.sprite || originals == null)  // nothing to swap
            {
                return;  // stop here
            }

            for (int i = 0; i < originals.Length; i++)  // every original picture
            {
                if (r.sprite == originals[i])  // if it is showing now
                {
                    r.sprite = aligned[i];  // show the lined-up copy instead
                    break;  // done
                }
            }
        }
    }
}
