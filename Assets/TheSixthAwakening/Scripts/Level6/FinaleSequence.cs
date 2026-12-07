using UnityEngine;  // gives access to Unity's classes
using SixthAwakening;  // lets it use the shared health scripts

namespace SixthAwakening.LevelSix  // groups the Level 6 layout helpers
{
    public sealed class FinaleSequence : MonoBehaviour  // the earlier Level 6 stage flow (stage 1 run, boss, collapse, rescue); kept in the scene for its art links
    {
        public DreamApproach approach;  // the stage 1 movement script
        public GameObject dreamArena;  // the dream arena objects
        public GameObject throneRoom;  // the real throne room objects
        public GameObject boss;  // the Dream Sovereign
        public GameObject kaelVisual;  // Kael's picture object
        public GameObject miraVisual;  // Mira's picture object
        public GameObject captive;  // chained Kael in the throne room
        public SpriteRenderer dreamBackground;  // dream background
        public SpriteRenderer realBackground;  // real background
        public SpriteRenderer warning;  // the attack warning mark
        public SpriteRenderer ward;  // the dream residue ward
        public SpriteRenderer anchorOne;  // the blue seal
        public SpriteRenderer anchorTwo;  // the gold seal
        public Animator bossAnimator;  // plays the boss's animations
        public Animator miraAnimator;  // plays Mira's animations
        public int Stage { get; private set; } = 1;  // which stage is being played
        public int BossHealth { get; private set; } = 240;  // the boss's health
        public bool Dead { get; private set; }  // true when the player has no health
        public bool StageFourComplete { get; private set; }  // true once stage 4 is finished
        public bool Grounded { get; private set; }  // true while standing on the floor
        public int Parries { get; private set; }  // successful parries
        public int Hits { get; private set; }  // sword hits landed
        public bool AnchorOne { get; private set; }  // true once the blue seal is used
        public bool AnchorTwo { get; private set; }  // true once the gold seal is used
        public int WardHealth { get; private set; } = 3;  // hits left on the ward
        public int BossPhase { get; private set; }  // the boss's attack step
        public bool Shockwave { get; private set; }  // true when the boss's attack is a shockwave
        public float BossTimer { get; private set; }  // time left in the boss's step
        public string Cue { get; private set; } = "";  // the hint text shown on screen
        public float CollapseTime { get; private set; }  // time spent in the collapse stage

        public bool testInput;  // true when the tests drive the player
        public float testAxis;  // test left/right input
        public bool testJump;  // test jump input
        public bool testAttack;  // test strike input
        public bool testParry;  // test parry input
        public bool testInteract;  // test use input
        private Rigidbody2D body;  // the player's physics body
        private Collider2D shape;  // the player's collider
        private HealthComponent hp;  // the player's health
        private Animator actorAnimator;  // plays the player's animations
        private SpriteRenderer actorRenderer;  // the player's picture
        private RaycastHit2D[] contacts = new RaycastHit2D[8];  // reusable list for ground checks
        private float axis;  // left/right input this frame
        private float buffer;  // time left to use a jump press
        private float coyote;  // time left to jump after leaving a ledge
        private float attackReady;  // earliest time for the next strike
        private float attackUntil;  // when the current strike ends
        private float parryUntil;  // when the parry ends
        private float parryReady;  // earliest time for the next parry
        private int facing = 1;  // 1 = facing right, -1 = facing left
        private int cycle;  // counts boss attacks
        private string state;  // the animation playing now
        private readonly string[] reveal =  // the lines shown during the collapse
        {
            "VEYR: You have reached this throne before.",  // line 1
            "KAEL: Mira died here. I saw it.",  // line 2
            "MIRA: Kael. Listen to my voice. I am still here.",  // line 3
            "The memory fractures. A death remembered becomes a prison maintained.",  // line 4
            "Beyond the illusion, Mira reaches the real throne room.",  // line 5
            "Kael is alive, bound to the engine. The dream was never the whole truth."  // line 6
        };
        void Awake()  // Awake runs before Start
        {
            miraVisual.SetActive(false);  // hide Mira
            body = approach.GetComponent<Rigidbody2D>();  // find the player's body
            shape = approach.GetComponent<Collider2D>();  // find the player's collider
            hp = approach.health;  // find the player's health
            dreamArena.SetActive(false);  // hide the arena
            throneRoom.SetActive(false);  // hide the throne room
            actorAnimator = approach.animator;  // Kael's animations
            actorRenderer = approach.visual;  // Kael's picture
        }

        void Update()  // Update runs once every frame
        {
            if (Stage == 1)  // stage 1
            {
                if (approach.Complete)  // when stage 1 is done
                {
                    BeginStage2();  // start stage 2
                }

                return;  // stop here
            }

            if (Stage == 3)  // stage 3 (collapse)
            {
                CollapseTime += Time.deltaTime;  // count the time
                Cue = reveal[Mathf.Min(5, (int)(CollapseTime / 3))];  // show the line for this moment
                if (CollapseTime >= 19 || (CollapseTime > 2 && Input.GetKeyDown(KeyCode.Return)))  // after 19 seconds, or Enter after 2 seconds
                {
                    BeginStage4();  // start stage 4
                }

                return;  // stop here
            }

            if (!testInput && Input.GetKeyDown(KeyCode.R))  // R pressed (not in tests)
            {
                if (Stage == 2)  // in stage 2
                {
                    BeginStage2();  // restart stage 2
                }
                else  // in stage 4
                {
                    BeginStage4();  // restart stage 4
                }
            }

            if (Dead || StageFourComplete)  // dead or finished
            {
                axis = 0;  // no input
                body.velocity = Vector2.zero;  // stand still
                return;  // stop here
            }

            if (testInput)  // in a test
            {
                axis = testAxis;  // use the test input
            }
            else  // otherwise
            {
                axis = Input.GetAxisRaw("Horizontal");  // read the A/D or arrow keys
            }

            if (Mathf.Abs(axis) > .01f)  // moving
            {
                if (axis > 0)  // right
                {
                    facing = 1;  // face right
                }
                else  // left
                {
                    facing = -1;  // face left
                }

                actorRenderer.flipX = facing < 0;  // flip the picture to match
            }

            if (testInput ? testJump : Input.GetKeyDown(KeyCode.Space))  // jump pressed
            {
                buffer = .14f;  // remember it for 0.14 seconds
            }

            if (testInput ? testParry : Input.GetKeyDown(KeyCode.K))  // parry pressed
            {
                Parry();  // parry
            }

            if (testInput ? testAttack : Input.GetKeyDown(KeyCode.J))  // strike pressed
            {
                Attack();  // strike
            }

            if (Stage == 4 && (testInput ? testInteract : Input.GetKeyDown(KeyCode.E)))  // E pressed in stage 4
            {
                Interact();  // use a seal
            }

            testJump = testAttack = testParry = testInteract = false;  // test buttons only count once
            if (Stage == 2)  // in stage 2
            {
                UpdateBoss();  // run the boss
            }

            if (Stage == 4 && !StageFourComplete)  // stage 4 not finished
            {
                if (!AnchorOne)  // blue seal not used
                {
                    Cue = "Reach the blue memory seal and press E.";  // hint
                }
                else  // otherwise
                {
                    if (WardHealth > 0)  // ward still standing
                    {
                        Cue = "Break the dream residue with J to release the second seal.";  // hint
                    }
                    else  // otherwise
                    {
                        if (!AnchorTwo)  // gold seal not used
                        {
                            Cue = "Press E beside the golden seal.";  // hint
                        }
                        else  // otherwise
                        {
                            Cue = "Reach Kael at the engine and press E.";  // hint
                        }
                    }
                }
            }

            if (body.position.y < -5)  // fell below the level
            {
                hp.ApplyDamage(25);  // a fall costs 25 health
                body.position = new Vector2(Stage == 2 ? 48 : 92, .1f);  // back to the stage start
                body.velocity = Vector2.zero;  // stand still
            }

            if (hp.IsDead)  // no health left
            {
                Dead = true;  // dead
                Cue = "The dream closes around you. Press R to retry this stage.";  // hint
                body.velocity = Vector2.zero;  // stand still
                actorAnimator.Play("death", 0, 0);  // death animation
                return;  // stop here
            }

            string next = Time.time < attackUntil ? "attack" : !Grounded ? "jump" : Mathf.Abs(axis) > .01f ? "run" : "idle";  // pick the animation: attack, jump, run or idle
            if (state != next)  // if it changed
            {
                actorAnimator.Play(next);  // play it
                state = next;  // remember it
            }

            actorRenderer.color = Time.time < parryUntil ? new Color(.45f, .9f, 1) : Color.white;  // cyan while parrying
        }

        void FixedUpdate()  // FixedUpdate runs at a steady rate with the physics
        {
            if (Stage == 1)  // stage 1 uses DreamApproach instead
            {
                return;  // stop here
            }

            if (Stage == 3 || Dead || StageFourComplete)  // collapse, dead or finished
            {
                body.velocity = Vector2.zero;  // stand still
                return;  // stop here
            }

            var f = new ContactFilter2D();  // settings for the ground check
            f.SetLayerMask(1 << 30);  // only the Level 6 gameplay layer (30)
            f.useTriggers = false;  // ignore triggers
            int n = shape.Cast(Vector2.down, f, contacts, .09f);  // test a little below the feet
            Grounded = false;  // not on the floor until proven
            for (int i = 0; i < n; i++)  // for every thing found
            {
                if (contacts[i].normal.y > .6f && body.velocity.y < .1f)  // a floor facing up while not rising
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
            if (buffer > 0 && coyote > 0)  // a jump was pressed recently and jumping is allowed
            {
                body.velocity = new Vector2(body.velocity.x, 9);  // jump
                buffer = 0;  // buffer used
                coyote = 0;  // coyote time used
            }

            var p = body.position;  // current position
            p.x = Mathf.Clamp(p.x, Stage == 2 ? 44 : 89, Stage == 2 ? 70 : 117);  // keep it inside this stage's limits
            body.position = p;  // apply it
        }

        void LateUpdate()  // LateUpdate runs after everything has moved
        {
            if (Stage == 1)  // stage 1 uses DreamApproach's camera
            {
                return;  // stop here
            }

            float x = Stage == 4 ? Mathf.Clamp(body.position.x, 97, 109) : Stage == 3 ? 57 : Mathf.Clamp(body.position.x, 52, 62);  // camera x for this stage
            Vector3 shake = Stage == 3 ? new Vector3(Mathf.Sin(Time.time * 29), Mathf.Cos(Time.time * 23), 0) * .08f : Vector3.zero;  // shake during the collapse
            approach.view.transform.position = new Vector3(x, 2, -10) + shake;  // move the camera
            if (Stage == 4)  // in stage 4
            {
                realBackground.transform.position = new Vector3(x, 2, 5);  // keep the background behind the camera
            }
        }

        void ResetActor(float x)  // puts the player back at a stage start
        {
            hp.ResetHealth();  // full health
            Dead = false;  // alive
            StageFourComplete = false;  // not finished
            body.simulated = true;  // physics on
            body.position = new Vector2(x, .1f);  // move there
            body.velocity = Vector2.zero;  // stand still
            axis = buffer = coyote = 0;  // clear the input
            attackReady = attackUntil = parryUntil = parryReady = 0;  // clear the timers
            state = null;  // replay the animation
            facing = 1;  // face right
        }

        public void BeginStage2()  // starts the boss stage
        {
            Stage = 2;  // stage 2
            approach.enabled = false;  // stage 1 movement off
            approach.backdrop.gameObject.SetActive(false);  // hide the stage 1 background
            dreamArena.SetActive(true);  // show the arena
            throneRoom.SetActive(false);  // hide the throne room
            miraVisual.SetActive(false);  // hide Mira
            kaelVisual.SetActive(true);  // show Kael
            actorAnimator = approach.animator;  // Kael's animations
            actorRenderer = approach.visual;  // Kael's picture
            ResetActor(48);  // Kael at the arena start
            BossHealth = 240;  // full boss health
            BossPhase = 0;  // boss waiting
            BossTimer = 1.8f;  // 1.8 seconds before the first attack
            cycle = 0;  // attack count at zero
            boss.SetActive(true);  // show the boss
            boss.transform.position = new Vector3(61, 0, 0);  // boss at his start
            bossAnimator.Play("idle");  // idle animation
            warning.enabled = false;  // no warning
            Cue = "Dream Sovereign: J attacks, K parries the sweep. Jump over the wave.";  // hint
        }

        public void Parry()  // raises the parry
        {
            if (Time.time < parryReady)  // too soon
            {
                return;  // stop here
            }

            parryUntil = Time.time + .25f;  // the parry lasts 0.25 seconds
            parryReady = Time.time + .65f;  // next parry in 0.65 seconds
        }

        public void Attack()  // starts a sword strike
        {
            if (Time.time < attackReady)  // too soon
            {
                return;  // stop here
            }

            attackReady = Time.time + .45f;  // next strike in 0.45 seconds
            var sound = GetComponent<FinaleAudio>();  // find the audio script
            if (sound)  // if it exists
            {
                sound.Play(sound.strike);  // swing sound
            }

            attackUntil = Time.time + .35f;  // the strike lasts 0.35 seconds
            state = null;  // replay the animation
            actorAnimator.Play("attack", 0, 0);  // strike animation
            if (Stage == 2 && BossHealth > 0 && Mathf.Abs(body.position.x - boss.transform.position.x) < 2.8f && Mathf.Abs(body.position.y) < 2 && facing == System.Math.Sign(boss.transform.position.x - body.position.x))  // the boss is close, at the same height, and in front of the player
            {
                DamageBoss(BossPhase == 3 ? 40 : 24);  // damage him (more while he is exposed)
            }

            if (Stage == 4 && Mathf.Abs(body.position.x - 104) < 2.3f && facing > 0 && WardHealth > 0)  // next to the ward, facing it, and it is still standing
            {
                WardHealth--;  // one hit off the ward
                ward.color = new Color(1, .5f, .2f, WardHealth / 3f);  // fade it with each hit
                ward.enabled = WardHealth > 0;  // hide it when broken
            }
        }

        void DamageBoss(int amount)  // damages the boss
        {
            BossHealth = Mathf.Max(0, BossHealth - amount);  // lose health, not below zero
            Hits++;  // one more hit
            if (BossHealth == 0)  // if he has no health left
            {
                BeginStage3();  // start the collapse
            }
        }

        public void BeginStage3()  // starts the collapse stage
        {
            Stage = 3;  // stage 3
            approach.enabled = false;  // stage 1 movement off
            dreamArena.SetActive(true);  // show the arena
            throneRoom.SetActive(false);  // hide the throne room
            CollapseTime = 0;  // collapse timer at zero
            body.velocity = Vector2.zero;  // stand still
            body.simulated = false;  // physics off
            warning.enabled = false;  // no warning
            bossAnimator.Play("death");  // boss death animation
            Cue = reveal[0];  // first line
        }

        void UpdateBoss()  // runs the boss
        {
            if (Stage != 2)  // only in stage 2
            {
                return;  // stop here
            }

            BossTimer -= Time.deltaTime;  // count down
            float bx = boss.transform.position.x;  // the boss's x
            if (BossPhase == 0)  // walking
            {
                Cue = "Close in and strike. Watch for the Sovereign's tell.";  // hint
                bossAnimator.Play("walk");  // walk animation
                if (Mathf.Abs(body.position.x - bx) > 2)  // if the player is more than 2 units away
                {
                    boss.transform.position += Vector3.right * Mathf.Sign(body.position.x - bx) * 2 * Time.deltaTime;  // walk towards the player
                }

                if (BossTimer <= 0)  // when the wait is over
                {
                    Shockwave = (cycle++ % 2) == 1;  // every second attack is a shockwave
                    BossPhase = 1;  // warning step
                    if (Shockwave)  // shockwave
                    {
                        BossTimer = 1.15f;  // longer warning
                    }
                    else  // sweep
                    {
                        BossTimer = .9f;  // shorter warning
                    }

                    bossAnimator.Play("attack", 0, 0);  // attack animation
                }
            }
            else if (BossPhase == 1)  // warning step
            {
                if (Shockwave)  // shockwave
                {
                    Cue = "GOLD WAVE — JUMP";  // hint
                }
                else  // sweep
                {
                    Cue = "RED SWEEP — PARRY (K) OR RETREAT";  // hint
                }

                warning.enabled = true;  // show the warning
                warning.color = Shockwave ? new Color(1, .7f, .1f, .65f) : new Color(1, .15f, .15f, .65f);  // gold for the wave, red for the sweep
                warning.transform.position = new Vector3(Shockwave ? 57 : bx, .15f, 0);  // the wave covers the arena, the sweep is under the boss
                warning.transform.localScale = new Vector3(Shockwave ? 26 : 6, .12f, 1);  // the wave is wide, the sweep is narrow
                if (BossTimer <= 0)  // when the warning ends
                {
                    bool near = Mathf.Abs(body.position.x - bx) < 3.2f;  // is the player close?
                    bool hit = Shockwave ? body.position.y < .8f : near && body.position.y < 1.7f;  // the wave hits anyone on the floor, the sweep anyone close and low
                    if (hit && !Shockwave && Time.time < parryUntil && facing == System.Math.Sign(bx - body.position.x))  // a sweep that the player parried while facing the boss
                    {
                        Parries++;  // one more parry
                        BossPhase = 3;  // exposed step
                        BossTimer = 2.2f;  // for 2.2 seconds
                        Cue = "PARRY — the Sovereign is exposed!";  // hint
                    }
                    else  // otherwise
                    {
                        if (hit)  // if the attack hit
                        {
                            hp.ApplyDamage(20);  // the player loses 20 health
                        }

                        BossPhase = 2;  // recovery step
                        BossTimer = 1.15f;  // for 1.15 seconds
                    }

                    warning.enabled = false;  // hide the warning
                    bossAnimator.Play("idle");  // idle animation
                }
            }
            else if (BossTimer <= 0)  // recovery or exposed step is over
            {
                BossPhase = 0;  // back to walking
                if (BossHealth <= 120)  // below half health
                {
                    BossTimer = 1.2f;  // shorter wait
                }
                else  // otherwise
                {
                    BossTimer = 1.8f;  // normal wait
                }
            }

            boss.GetComponent<SpriteRenderer>().flipX = body.position.x < boss.transform.position.x;  // the boss faces the player
        }

        public void BeginStage4()  // starts the rescue stage with Mira
        {
            Stage = 4;  // stage 4
            approach.enabled = false;  // stage 1 movement off
            approach.backdrop.gameObject.SetActive(false);  // hide the stage 1 background
            dreamArena.SetActive(false);  // hide the arena
            throneRoom.SetActive(true);  // show the throne room
            kaelVisual.SetActive(false);  // hide Kael
            miraVisual.SetActive(true);  // show Mira
            actorAnimator = miraAnimator;  // Mira's animations
            actorRenderer = miraVisual.GetComponent<SpriteRenderer>();  // Mira's picture
            ResetActor(92);  // Mira at the stage start
            AnchorOne = AnchorTwo = false;  // seals not used
            WardHealth = 3;  // full ward
            ward.enabled = true;  // show the ward
            ward.color = new Color(.8f, .4f, 1);  // violet
            anchorOne.color = Color.cyan;  // blue seal colour
            anchorTwo.color = new Color(1, .7f, .2f);  // gold seal colour
        }

        public void Interact()  // E pressed: use a seal or reach Kael
        {
            float x = body.position.x;  // the player's x
            if (Mathf.Abs(x - 97) < 1.6f)  // next to the blue seal
            {
                AnchorOne = true;  // blue seal used
                anchorOne.color = Color.green;  // turn it green
            }

            if (Mathf.Abs(x - 108) < 1.6f && AnchorOne && WardHealth == 0)  // next to the gold seal, after the blue one and the ward
            {
                AnchorTwo = true;  // gold seal used
                anchorTwo.color = Color.green;  // turn it green
            }

            if (Mathf.Abs(x - 114) < 1.8f && AnchorOne && AnchorTwo)  // next to Kael with both seals used
            {
                StageFourComplete = true;  // stage 4 done
                Cue = "Mira has reached Kael. The engine still holds him. Stage 5: confront the real Veyr.";  // hint
            }
        }

        void OnGUI()  // OnGUI draws the stage panels
        {
            if (Stage == 1)  // stage 1 has its own panel
            {
                return;  // stop here
            }

            var old = GUI.matrix;  // remember the drawing matrix
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(Screen.width / 1280f, Screen.height / 720f, 1));  // scale the 1280 x 720 layout to the window
            var text = new GUIStyle(GUI.skin.label)  // normal text style
            {
                fontSize = 20,  // size
                wordWrap = true  // long lines wrap
            };
            var title = new GUIStyle(text)  // title style
            {
                fontSize = 27,  // bigger
                fontStyle = FontStyle.Bold  // bold
            };
            GUI.Box(new Rect(20, 18, 560, 114), "");  // top-left box
            GUI.Label(new Rect(36, 28, 540, 40), Stage == 2 ? "02 / THE DREAM SOVEREIGN" : Stage == 3 ? "03 / THE COLLAPSE" : "04 / MIRA'S AWAKENING", title);  // stage title
            GUI.Label(new Rect(36, 72, 530, 30), (Stage == 4 ? "MIRA" : "KAEL") + "   " + hp.Current + " / " + hp.Maximum, text);  // name and health
            Bar(new Rect(36, 109, 520, 8), hp.Ratio, new Color(.7f, .16f, .2f));  // health bar
            if (Stage == 2)  // in stage 2
            {
                GUI.Box(new Rect(350, 550, 580, 65), "");  // boss box
                GUI.Label(new Rect(365, 555, 555, 30), "DREAM SOVEREIGN  " + BossHealth + " / 240", text);  // boss health
                Bar(new Rect(365, 592, 550, 9), BossHealth / 240f, new Color(.75f, .45f, .15f));  // boss bar
            }

            GUI.Box(new Rect(20, 630, 1240, 72), "");  // bottom box
            GUI.Label(new Rect(35, 637, 1210, 32), Cue, text);  // the hint
            GUI.Label(new Rect(35, 670, 1210, 28), "A/D: move   SPACE: jump   J: strike   K: parry   E: interact   R: retry stage", text);  // the controls
            if (Stage == 3)  // in the collapse
            {
                float fade = Mathf.Clamp01((CollapseTime - 16) / 3);  // darken in the last 3 seconds
                GUI.color = new Color(.02f, .03f, .07f, .65f + fade * .35f);  // dark see-through colour
                GUI.DrawTexture(new Rect(0, 140, 1280, 480), Texture2D.whiteTexture);  // dark band
                GUI.color = Color.white;  // white again
                GUI.Label(new Rect(180, 300, 920, 130), Cue, title);  // the collapse line
                GUI.Label(new Rect(180, 460, 920, 40), "ENTER: skip to Mira's awakening", text);  // skip hint
            }

            if (Dead || StageFourComplete)  // dead or finished
            {
                GUI.Box(new Rect(275, 260, 730, 190), "");  // centre box
                GUI.Label(new Rect(300, 280, 680, 50), Dead ? "THE DREAM CLAIMS YOU" : "STAGE 4 COMPLETE", title);  // title
                GUI.Label(new Rect(300, 340, 680, 95), Cue, text);  // the hint
            }

            GUI.matrix = old;  // put the drawing matrix back
        }

        void Bar(Rect rect, float ratio, Color color)  // draws a bar with a dark background
        {
            GUI.color = new Color(.1f, .1f, .1f);  // dark colour
            GUI.DrawTexture(rect, Texture2D.whiteTexture);  // background
            GUI.color = color;  // bar colour
            rect.width *= ratio;  // shorten it to the fraction
            GUI.DrawTexture(rect, Texture2D.whiteTexture);  // draw it
            GUI.color = Color.white;  // white again
        }
    }
}
