using UnityEngine;  // gives access to Unity's classes

namespace SixthAwakening.LevelFour  // groups the Level 4 scripts so their names do not clash with other levels
{
    public class PriestBolt : MonoBehaviour  // one magic bolt fired by the Mercy Priest
    {
        public SanctuaryLevel level;  // link to the Level 4 manager
        public Vector2 velocity;  // direction and speed of the bolt
        public int damage;  // health it takes from Kael
        public bool reflected;  // true after Kael parried it back at the Priest
        private float lifetime;  // how long the bolt has existed
        private SpriteRenderer art;  // the bolt's picture
        private static Sprite magicSprite;  // the glowing dot picture, made once and shared by all bolts
        static Sprite MagicSprite()  // makes (or returns) the glowing dot picture
        {
            if (magicSprite != null) return magicSprite;  // already made: reuse it
            Texture2D texture = new Texture2D(32, 32, TextureFormat.RGBA32, false);  // a new empty 32 x 32 picture
            texture.filterMode = FilterMode.Bilinear;  // smooth scaling
            for (int y = 0; y < 32; y++)  // every row
            {
                for (int x = 0; x < 32; x++)  // every column
                {
                    float distance = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f));  // how far this pixel is from the centre
                    float alpha = Mathf.Clamp01((16 - distance) / 6);  // solid in the middle, fading to clear at the edge
                    texture.SetPixel(x, y, new Color(1, 1, 1, alpha));  // white pixel with that see-through value
                }
            }
            texture.Apply();  // save the pixels into the picture
            magicSprite = Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(.5f, .5f), 100);  // turn the picture into a sprite
            return magicSprite;  // give it back
        }
        public static PriestBolt Create(SanctuaryLevel owner, Vector2 origin, Vector2 direction, float speed, int amount)  // creates a new bolt (called by the Priest's spells)
        {
            GameObject obj = new GameObject("Priest magic bolt");  // a new empty object
            obj.transform.position = origin;  // place it at the spell's origin
            SpriteRenderer renderer = obj.AddComponent<SpriteRenderer>();  // add a Sprite Renderer
            renderer.sprite = MagicSprite();  // use the glowing dot picture
            renderer.sharedMaterial = owner.warning.sharedMaterial;  // same material as the floor warning
            renderer.color = new Color(1, .25f, .85f);  // pink-violet colour
            renderer.sortingOrder = 25;  // draw it above the level art
            obj.transform.localScale = new Vector3(.32f / renderer.sprite.bounds.size.x, .32f / renderer.sprite.bounds.size.y, 1);  // scale it to 0.32 units wide and high
            PriestBolt bolt = obj.AddComponent<PriestBolt>();  // add this script to it
            bolt.level = owner;  // link it to the level
            bolt.velocity = direction.normalized * speed;  // set its speed and direction
            bolt.damage = amount;  // set its damage
            bolt.art = renderer;  // remember its picture
            return bolt;  // give the new bolt back
        }
        void Update()  // Update runs once every frame
        {
            if (!level || level.Dead || level.Completed || level.Phase != 3)  // the level is gone, over, or not in the boss phase
            {
                Destroy(gameObject);  // remove the bolt
                return;  // stop here
            }
            if (level.Paused) return;  // do not move while paused
            lifetime += Time.deltaTime;  // count its age
            if (lifetime > 8) { Destroy(gameObject); return; }  // remove it after 8 seconds
            Vector2 origin = transform.position;  // where it is now
            float distance = velocity.magnitude * Time.deltaTime;  // how far it moves this frame
            // Sweep the whole step so fast shots cannot tunnel through the player.
            RaycastHit2D[] hits = Physics2D.CircleCastAll(origin, .16f, velocity.normalized, distance, 1 << 29);  // check everything along the way on layer 29 (the sanctuary layer)
            foreach (RaycastHit2D hit in hits)  // go through every hit
            {
                if (!reflected && hit.collider == level.bossCollider) continue;  // an enemy bolt passes through the Priest
                if (reflected && hit.collider == level.playerBody) continue;  // a parried bolt passes through Kael
                if (!reflected && hit.collider == level.playerBody)  // an enemy bolt reaches Kael
                {
                    if (level.ReceiveMagic(origin, damage))  // if Kael parried it
                    {
                        reflected = true;  // it now flies back
                        velocity = ((Vector2)level.bossCollider.bounds.center - origin).normalized * 10;  // aim it at the Priest
                        art.color = Color.cyan;  // turn it cyan
                        transform.position = origin + velocity.normalized * .25f;  // move it out of Kael
                        return;  // stop here
                    }
                    Burst();  // otherwise it bursts on Kael
                    return;  // stop here
                }
                if (reflected && hit.collider == level.bossCollider)  // a parried bolt reaches the Priest
                {
                    level.ReflectedMagicHit();  // damage the Priest
                    Burst();  // burst
                    return;  // stop here
                }
                if (!hit.collider.isTrigger && hit.collider != level.playerBody && hit.collider != level.bossCollider)  // it hit a wall or the floor
                {
                    Burst();  // burst
                    return;  // stop here
                }
            }
            transform.position = origin + velocity * Time.deltaTime;  // move the bolt
            transform.Rotate(0, 0, 160 * Time.deltaTime);  // spin it
        }
        void Burst()  // shows the burst effect and removes the bolt
        {
            SanctuaryFeedback feedback = FindObjectOfType<SanctuaryFeedback>();  // find the feedback effects
            if (feedback) feedback.Burst(transform.position);  // play a burst if they exist
            Destroy(gameObject);  // remove the bolt
        }
    }
}
