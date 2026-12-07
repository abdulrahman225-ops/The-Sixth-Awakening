using UnityEngine;  // gives access to Unity's classes
using SixthAwakening;  // lets it use the shared health scripts

namespace SixthAwakening.LevelSix  // groups the Level 6 layout helpers
{
    public sealed class DreamApproach : MonoBehaviour  // Level 6 stage 1 movement: run, jump, checkpoint and falls (used by FinaleSequence)
    {
        public Camera view;  // the camera
        public Transform backdrop;  // the background picture
        public Animator animator;  // plays Kael's animations
        public SpriteRenderer visual;  // Kael's picture
        public HealthComponent health;  // Kael's health
        public bool testInput;  // true when the tests drive Kael
        public float testAxis;  // test left/right input
        public bool testJump;  // test jump input
        public bool Checkpoint { get; private set; }  // true once the checkpoint is reached
        public bool Complete { get; private set; }  // true once the stage end is reached
        public bool Grounded { get; private set; }  // true while Kael stands on the floor

        private Rigidbody2D body;  // Kael's physics body
        private Collider2D shape;  // Kael's collider
        private readonly RaycastHit2D[] hits = new RaycastHit2D[8];  // reusable list for ground checks
        private float axis;  // left/right input this frame
        private float buffer;  // time left to use a jump press (jump buffer)
        private float coyote;  // time left to jump after leaving a ledge (coyote time)
        private string animationState;  // the animation playing now
        private Vector3 spawn = new Vector3(-4, .1f, 0);  // where Kael comes back after a fall
        void Awake()  // Awake runs before Start
        {
            body = GetComponent<Rigidbody2D>();  // find the Rigidbody 2D
            shape = GetComponent<Collider2D>();  // find the collider
        }

        // Read input and advance the current stage.
        void Update()  // Update runs once every frame
        {
            if (Complete)  // if the stage is complete
            {
                axis = 0;  // no movement
            }
            else  // otherwise
            {
                if (testInput)  // in a test
                {
                    axis = testAxis;  // use the test input
                }
                else  // otherwise
                {
                    axis = Input.GetAxisRaw("Horizontal");  // read the A/D or arrow keys
                }
            }

            if ((testInput ? testJump : Input.GetKeyDown(KeyCode.Space)) && !Complete)  // jump pressed and not complete
            {
                buffer = .14f;  // remember it for 0.14 seconds
            }

            testJump = false;  // test jump only counts once
            if (!testInput && Input.GetKeyDown(KeyCode.R))  // R pressed (not in tests)
            {
                health.ResetHealth();  // full health
                Respawn();  // back to the checkpoint
                Complete = false;  // not complete
            }

            if (transform.position.x > 9 && transform.position.x < 13 && transform.position.y >= .4f && transform.position.y < 2.5f)  // Kael is standing on the checkpoint ledge
            {
                Checkpoint = true;  // checkpoint reached
                spawn = new Vector3(10, .65f, 0);  // come back here after a fall
            }

            if (transform.position.x >= 26 && transform.position.y > .3f && transform.position.y < 3)  // Kael reached the end ledge
            {
                Complete = true;  // stage complete
            }

            if (transform.position.y < -5)  // Kael fell below the level
            {
                health.ApplyDamage(25);  // a fall costs 25 health
                if (health.IsDead)  // if that killed him
                {
                    health.ResetHealth();  // full health again
                }

                Respawn();  // back to the checkpoint
            }

            string next = !Grounded ? "jump" : Mathf.Abs(axis) > .01f ? "run" : "idle";  // pick the animation: jump, run or idle
            if (animator && animationState != next)  // if it changed
            {
                animator.Play(next);  // play it
                animationState = next;  // remember it
            }

            if (visual && Mathf.Abs(axis) > .01f)  // when moving
            {
                visual.flipX = axis < 0;  // face the way he moves
            }
        }

        // Lab 2: apply movement and grounded checks at the physics timestep.
        void FixedUpdate()  // FixedUpdate runs at a steady rate with the physics
        {
            var filter = new ContactFilter2D();  // settings for the ground check
            filter.SetLayerMask(1 << 30);  // only the Level 6 gameplay layer (30)
            filter.useTriggers = false;  // ignore triggers
            int n = shape.Cast(Vector2.down, filter, hits, .09f);  // test a little below Kael's feet
            Grounded = false;  // not on the floor until proven
            for (int i = 0; i < n; i++)  // for every thing found
            {
                if (hits[i].normal.y > .6f && body.velocity.y < .1f)  // a floor facing up while not rising
                {
                    Grounded = true;  // on the floor
                }
            }

            if (Grounded)  // on the floor
            {
                coyote = .1f;  // allow a jump for 0.1 seconds after leaving it
            }
            else  // in the air
            {
                coyote = coyote - Time.fixedDeltaTime;  // count that time down
            }

            buffer -= Time.fixedDeltaTime;  // count the jump buffer down
            body.velocity = new Vector2(axis * 5.5f, body.velocity.y);  // run at 5.5 units per second
            if (buffer > 0 && coyote > 0)  // a jump was pressed recently and Kael may still jump
            {
                body.velocity = new Vector2(body.velocity.x, 9);  // jump
                buffer = 0;  // buffer used
                coyote = 0;  // coyote time used
                Grounded = false;  // in the air
            }
        }

        void Respawn()  // puts Kael back at the checkpoint
        {
            body.position = spawn;  // move him there
            body.velocity = Vector2.zero;  // stand still
            buffer = 0;  // clear the jump buffer
            coyote = 0;  // clear the coyote time
        }

        // Lab 4: follow the player after movement has finished.
        void LateUpdate()  // LateUpdate runs after everything has moved
        {
            if (!view)  // no camera
            {
                return;  // stop here
            }

            view.transform.position = new Vector3(Mathf.Clamp(transform.position.x, 0, 24), 2, -10);  // follow Kael inside the stage limits
            if (backdrop)  // if there is a background
            {
                backdrop.position = new Vector3(view.transform.position.x, 2, 5);  // keep it behind the camera
            }
        }

        void OnGUI()  // OnGUI draws the stage 1 panel
        {
            var old = GUI.matrix;  // remember the drawing matrix
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(Screen.width / 1280f, Screen.height / 720f, 1));  // scale the 1280 x 720 layout to the window
            var title = new GUIStyle(GUI.skin.label)  // big bold title style
            {
                fontSize = 25,  // big
                fontStyle = FontStyle.Bold  // bold
            };
            var copy = new GUIStyle(GUI.skin.label)  // normal text style
            {
                fontSize = 18,  // normal size
                wordWrap = true  // long lines wrap
            };
            GUI.Box(new Rect(22, 20, 465, 130), "");  // the top-left box
            GUI.Label(new Rect(38, 29, 440, 36), "LEVEL 6 / 01 — THE FRACTURE", title);  // stage title
            GUI.Label(new Rect(38, 67, 430, 30), "KAEL   " + health.Current + " / " + health.Maximum, copy);  // Kael's health
            GUI.color = new Color(.65f, .17f, .2f);  // red colour
            GUI.DrawTexture(new Rect(38, 101, 420 * health.Ratio, 12), Texture2D.whiteTexture);  // the health bar
            GUI.color = Color.white;  // white again
            GUI.Label(new Rect(38, 119, 430, 30), Checkpoint ? "Memory anchor reached — checkpoint saved" : "Reach the memory anchor beyond the first gap", copy);  // checkpoint state
            GUI.Box(new Rect(22, 645, 690, 52), "");  // the bottom box
            GUI.Label(new Rect(36, 655, 670, 35), "A / D or arrows: move    SPACE: jump    R: restore at checkpoint", copy);  // controls
            if (Complete)  // when complete
            {
                GUI.Box(new Rect(330, 250, 620, 175), "");  // the centre box
                GUI.Label(new Rect(355, 270, 570, 40), "STAGE 1 COMPLETE", title);  // complete title
                GUI.Label(new Rect(355, 315, 565, 90), "Kael reaches the sealed dream arena.\nThe Dream Sovereign encounter begins in Stage 2.\nStage 2 is planned, not implemented yet.", copy);  // complete text
            }

            GUI.matrix = old;  // put the drawing matrix back
        }
    }
}
