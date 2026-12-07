using UnityEngine;  // gives access to Unity's classes
using UnityEngine.Events;  // lets the script use UnityEvents

namespace SixthAwakening.LevelFour  // groups the Level 4 scripts
{
    public sealed class SanctuaryLevel : MonoBehaviour  // the Level 4 manager: Kael, the Mercy Priest, the story and the HUD values
    {
        public float AttackAge { get { return attackAge; } }  // how long ago Kael's strike started (read by the feedback script)
        public Rigidbody2D player;  // Kael's physics body
        public Rigidbody2D bossBody;  // the Priest's physics body
        public Collider2D playerBody;  // Kael's collider
        public Collider2D bossCollider;  // the Priest's collider
        public Animator playerAnimator;  // plays Kael's animations
        public Animator bossAnimator;  // plays the Priest's animations
        public SpriteRenderer playerArt;  // Kael's picture
        public SpriteRenderer bossArt;  // the Priest's picture
        public SpriteRenderer falseMira;  // the false Mira's picture
        public SpriteRenderer background;  // the background picture
        public SpriteRenderer warning;  // the floor warning under the next spell
        public SpriteRenderer mirror;  // the mirror exit's picture
        public SpriteRenderer binding;  // the binding at the altar
        public SanctuaryTarget[] wards;  // the two violet ward crystals
        public SanctuaryTrap[] traps;  // the floor traps
        public Camera view;  // the level's camera
        public AudioClip ambience;  // background sound loop
        public AudioClip strike;  // sword swing sound
        public AudioClip impact;  // hit sound
        public AudioClip parry;  // parry sound
        public AudioClip seal;  // checkpoint and seal sound
        public AudioClip warningSound;  // spell warning sound
        public UnityEvent onCompleted = new UnityEvent();  // run by other scripts when the level is finished (Level4Exit uses it)
        public int Lives { get; private set; } = 3;  // lives left (3 at the start)
        public const int MaxHealth = 150; // Kael's maximum health
        public int Health { get; private set; } = MaxHealth;  // Kael's health right now
        public int BossHealth { get; private set; } = 300;  // the Priest's health
        public int Phase { get; private set; } = 1;  // 1 = altar, 2 = way to the arena, 3 = boss fight
        public bool Questioned { get; private set; }  // true once the false Mira has spoken
        public bool Refused { get; private set; }  // true once Kael has refused her
        public bool Completed { get; private set; }  // true once the Priest is beaten and Kael left
        public bool Paused { get; private set; }  // true while the pause screen shows

        public bool Dead  // true when Kael has no health left
        {
            get  // worked out every time it is read
            {
                return Health <= 0;  // no health left
            }
        }

        public bool Grounded { get; private set; }  // true while Kael stands on the floor

        public bool Shielded  // true while the Priest is shielded
        {
            get  // worked out every time it is read
            {
                // The Priest remains vulnerable throughout the fight.
                return false;  // never shielded
            }
        }

        public string Objective { get; private set; }  // the objective text on the HUD
        public int Facing { get; private set; } = 1;  // 1 = facing right, -1 = facing left
        public int BossPattern { get; private set; }  // which spell comes next (0 aimed, 1 fan, 2 nova)
        public int BossState { get; private set; }  // 0 = flying, 1 = getting ready to cast, 2 = low recovery, 3 = descending
        public float BossTimer { get; private set; }  // time left in the Priest's current state

        public bool testInput;  // true when the tests drive Kael instead of the keyboard
        public float testAxis;  // test left/right input
        public bool testJump;  // test jump input
        public bool testStrike;  // test strike input
        public bool testParry;  // test parry input
        public float Stamina { get; private set; } = 100;  // energy for strikes, parries and dodges
        public int Hits { get; private set; }  // sword hits landed
        public int Parries { get; private set; }  // successful parries
        public int DamageEvents { get; private set; }  // times Kael was hurt

        // Lab 2: movement values are visible in the Inspector.
        public float moveSpeed = 5.5f;  // running speed
        public float jumpSpeed = 12f;  // jump speed
        public float dodgeSpeed = 10f;  // dodge speed
        private float dodgeUntil;  // when the current dodge ends
        public int SpellsCast { get; private set; }  // spells the Priest has cast
        public bool Parrying { get { return Time.time < parryUntil; } }  // true while the parry is up
        private Vector2 spellAim;  // where the current spell aims
        private float flightClock;  // the Priest's flight timer
        private float axis;  // left/right input this frame
        private float attackAge = 10;  // time since the strike started
        private float nextAttack;  // earliest time for the next strike
        private float parryUntil;  // when the parry ends
        private float nextParry;  // earliest time for the next parry
        private float immunity;  // Kael cannot be hurt until this time
        private float stunUntil;  // Kael cannot move until this time
        private float hitStop;  // the game freezes for a moment until this time after a big hit
        private float phaseClock;  // time spent in the current phase
        private float bossDeathAt;  // when the Priest's death animation finishes
        private float checkpoint = 0;  // x position Kael returns to after losing a life
        private float checkpointCooldown;  // earliest time a checkpoint can be used again
        private float shakeUntil;  // the camera shakes until this time
        private int patternCount;  // spells cast in the current pattern
        private bool shieldsSpawned;  // true once the wards were shown
        private bool swingHit;  // true once the current strike has hit
        private bool checkpointOne;  // true once the first awakening checkpoint is used
        private bool checkpointTwo;  // true once the second awakening checkpoint is used
        private string animationState;  // the animation playing now
        private AudioSource effects;  // plays sound effects
        private AudioSource music;  // plays the background loop
        private readonly RaycastHit2D[] cast = new RaycastHit2D[12];  // reusable list for ground checks
        private readonly Collider2D[] targets = new Collider2D[20];  // reusable list for sword hits
        private readonly System.Collections.Generic.HashSet<SanctuaryTarget> hitTargets = new System.Collections.Generic.HashSet<SanctuaryTarget>();  // targets the current strike already hit
        public bool Active  // true while Kael can be controlled
        {
            get  // worked out every time it is read
            {
                return !Dead && !Paused && !Completed && Time.time >= hitStop;  // alive, not paused, not finished and not in a hit freeze
            }
        }

        void Awake()  // Awake runs before Start
        {
            effects = gameObject.AddComponent<AudioSource>();  // add a sound effect player
            effects.playOnAwake = false;  // do not play anything at the start
            music = gameObject.AddComponent<AudioSource>();  // add a music player
            music.clip = ambience;  // use the background loop
            music.loop = true;  // loop it
            music.volume = .12f;  // quiet
            if (ambience)  // if a loop was set
            {
                music.Play();  // play it
            }

            ResetRun();  // start a fresh run
            gameObject.AddComponent<SanctuaryChallenge>();  // add the moving ledges and trapdoors
        }

        void OnDisable()  // called when the level is closed
        {
            Time.timeScale = 1;  // time runs normally
            AudioListener.pause = false;  // sound is not paused
        }

        public void Sound(AudioClip clip)  // plays a sound effect
        {
            if (clip)  // if a clip was given
            {
                effects.PlayOneShot(clip, .6f);  // play it at 60% volume
            }
        }

        public void ResetRun()  // starts the whole level again (new run, 3 lives)
        {
            Lives = 3;  // 3 lives
            Health = MaxHealth;  // full health
            Stamina = 100;  // full energy
            BossHealth = 300;  // full boss health
            Phase = 1;  // back to the altar phase
            Questioned = Refused = Completed = shieldsSpawned = false;  // story and boss state back to the start
            checkpointOne = checkpointTwo = false;  // checkpoints not used
            checkpoint = 0;  // back to the start of the level
            Facing = 1;  // face right
            patternCount = Hits = Parries = DamageEvents = 0;  // reset the counters
            foreach (SixthAwakening.Finale.LevelCheckpoint marker in FindObjectsOfType<SixthAwakening.Finale.LevelCheckpoint>())  // every checkpoint marker
            {
                if (marker.sanctuary == this) marker.ResetCheckpoint();  // reset the ones that belong to this level
            }
            ResetActors();  // put Kael and the Priest back
        }

        void ResetActors()  // puts Kael and the Priest back at the last checkpoint
        {
            GetComponent<SanctuaryChallenge>()?.ResetHazards();  // put the trapdoors in new places
            Health = MaxHealth;  // full health
            Stamina = 100;  // full energy
            dodgeUntil = 0;  // no dodge
            checkpointCooldown = 0;  // checkpoint can be used
            axis = 0;  // no input
            phaseClock = 0;  // phase timer at zero
            Paused = false;  // not paused
            Time.timeScale = 1;  // time runs normally
            AudioListener.pause = false;  // sound is not paused
            player.position = new Vector2(checkpoint, .1f);  // Kael at the checkpoint
            player.velocity = Vector2.zero;  // Kael stands still
            foreach (PriestBolt bolt in FindObjectsOfType<PriestBolt>())  // every magic bolt
            {
                if (bolt.level == this) Destroy(bolt.gameObject);  // remove this level's bolts
            }
            SpellsCast = 0;  // no spells cast yet
            flightClock = 0;  // flight timer at zero
            bossBody.position = new Vector2(62, 2.6f);  // the Priest back to his start
            bossCollider.enabled = true;  // his collider on
            bossArt.enabled = true;  // his picture shown
            bossArt.color = Color.white;  // normal colours
            BossState = 0;  // flying
            BossTimer = 1.4f;  // 1.4 seconds before his first spell
            attackAge = 10;  // no strike in progress
            nextAttack = nextParry = parryUntil = stunUntil = hitStop = 0;  // all timers clear
            immunity = Time.time + .8f;  // a short safe moment after returning
            warning.enabled = false;  // no spell warning
            playerArt.color = Color.white;  // Kael in normal colours
            falseMira.enabled = !Refused;  // the false Mira shows until she is refused
            binding.enabled = !Refused;  // the binding shows until she is refused
            mirror.color = new Color(.3f, .3f, .4f, .4f);  // dim mirror
            foreach (var w in wards)  // every ward crystal
            {
                w.ResetTarget(false);  // hide it until the fight
            }

            foreach (var t in traps)  // every floor trap
            {
                t.ResetTrap();  // restart its timer
            }

            animationState = null;  // replay the animation from scratch
        }

        public void LoseLife()  // costs one life; with none left the level starts over
        {
            if (Completed) return;  // nothing happens after the level is complete
            Lives--;  // one life fewer
            if (Lives <= 0) ResetRun();  // no lives left: start over
            else Retry();  // otherwise back to the checkpoint
        }

        public void Retry()  // back to the last checkpoint
        {
            if (Completed)  // nothing happens after the level is complete
            {
                return;  // stop here
            }

            BossHealth = 300;  // full boss health
            shieldsSpawned = false;  // wards hidden again
            if (Refused)  // if Kael already refused the false Mira
            {
                Phase = 2;  // continue from the way to the arena
            }
            else  // otherwise
            {
                Phase = 1;  // back to the altar phase
            }

            ResetActors();  // put Kael and the Priest back
        }

        void Update()  // Update runs once every frame
        {
            if (!testInput && Input.GetKeyDown(KeyCode.Escape))  // Escape pressed (not in tests)
            {
                TogglePause();  // pause or resume
            }

            if (Paused)  // while paused
            {
                return;  // do nothing else
            }

            if (!testInput && Input.GetKeyDown(KeyCode.R))  // R pressed (not in tests)
            {
                if (Completed)  // if the level is complete
                {
                    ResetRun();  // play it again
                }
                else  // otherwise
                {
                    Retry();  // back to the last checkpoint
                }

                return;  // stop here
            }

            if (Dead || Completed)  // dead or finished
            {
                return;  // do nothing else
            }

            // The memory speaks when Kael reaches the altar, so the route is not hidden.
            if (Phase == 1 && player.position.x >= 35)  // Kael reached the altar
            {
                Questioned = true;  // the false Mira has spoken
                BreakBinding();  // Kael refuses her
            }
            phaseClock += Time.deltaTime;  // count the time in this phase
            if (!Active)  // if Kael cannot be controlled right now
            {
                return;  // stop here
            }

            Stamina = Mathf.Min(100, Stamina + 22 * Time.deltaTime);  // refill energy, up to 100
            if (testInput)  // in a test
            {
                axis = testAxis;  // use the test input
            }
            else  // otherwise
            {
                axis = Input.GetAxisRaw("Horizontal");  // read the A/D or arrow keys
            }

            if (Mathf.Abs(axis) > .05f && attackAge > .35f)  // moving and not in the middle of a strike
            {
                if (axis > 0)  // moving right
                {
                    Facing = 1;  // face right
                }
                else  // moving left
                {
                    Facing = -1;  // face left
                }

                playerArt.flipX = Facing < 0;  // flip the picture to face the right way
            }

            if ((testInput ? testJump : Input.GetKeyDown(KeyCode.Space)) && Grounded)  // jump pressed while on the floor
            {
                player.velocity = new Vector2(player.velocity.x, jumpSpeed);  // jump up, keeping the running speed
                Grounded = false;  // in the air now
            }

            if (testInput ? testStrike : Input.GetKeyDown(KeyCode.J))  // strike pressed
            {
                Attack();  // strike
            }

            if (testInput ? testParry : Input.GetKeyDown(KeyCode.K))  // parry pressed
            {
                Parry();  // parry
            }

            if (!testInput && Input.GetKeyDown(KeyCode.E))  // E pressed (not in tests)
            {
                Interact();  // use a checkpoint
            }

            if (!testInput && Input.GetKeyDown(KeyCode.LeftShift))  // Left Shift pressed (not in tests)
            {
                Dash();  // dodge
            }

            testJump = testStrike = testParry = false;  // test buttons only count for one frame
            attackAge += Time.deltaTime;  // time since the strike started
            if (attackAge >= .12f && attackAge <= .28f)  // in the middle of the strike
            {
                ResolveStrike();  // check what the sword hits
            }

            if (Phase == 2 && player.position.x >= 44)  // Kael reached the arena on the way phase
            {
                Phase = 3;  // the boss fight starts
                BossTimer = 1.4f;  // 1.4 seconds before the first spell
                Sound(warningSound);  // play the warning sound
            }

            if (Phase == 3)  // during the boss fight
            {
                UpdateBoss();  // run the Priest
            }

            if (Phase == 4 && Time.time > bossDeathAt)  // the Priest is beaten and his death animation is over
            {
                bossArt.enabled = false;  // hide him
                Objective = "The reunion was a lie. Enter the mirror passage on the right [E].";  // tell Kael where to go
            }

            if (player.position.y < -5)  // Kael fell below the level
            {
                LoseLife();  // lose a life
            }

            if (Phase == 1)  // altar phase objectives
            {
                if (phaseClock < 6)  // during the first 6 seconds
                {
                    Objective = "MERCY PRIEST: No one is lost beneath this roof. Reach the altar and find Mira.";  // the Priest's welcome
                }
                else  // after that
                {
                    if (Questioned)  // if the false Mira has spoken
                    {
                        Objective = "FALSE MIRA: Put down the sword.  KAEL: She told me to stay awake. Break the altar binding [J].";  // her plea and Kael's answer
                    }
                    else  // otherwise
                    {
                        Objective = "Jump the broken masonry. At the altar: E to question Mira, or keep moving right to reject the illusion.";  // how to reach the altar
                    }
                }
            }

            if (Phase == 2)  // way to the arena objective
            {
                Objective = "KAEL: She would never ask me to disappear. Pass the awakening checkpoint, then continue right to confront the Mercy Priest.";  // Kael's line and where to go
            }

            if (Phase == 3)  // boss fight objectives
            {
                if (Shielded)  // if shielded (never in this version)
                {
                    Objective = "Break both violet ward crystals to remove the Priest's shield.";  // break the wards
                }
                else  // otherwise
                {
                    if (BossState == 1)  // if the Priest is getting ready to cast
                    {
                        if (BossPattern == 0)  // aimed spell
                        {
                            Objective = "AIMED HEX — move after the gold aim locks, or face the orb and parry [K].";  // how to avoid the aimed spell
                        }
                        else  // otherwise
                        {
                            if (BossPattern == 1)  // fan spell
                            {
                                Objective = "TRIPLE HEX — jump or dodge through the spreading bolts.";  // how to avoid the fan
                            }
                            else  // otherwise
                            {
                                Objective = "NOVA — magic bursts in every direction. Find a gap or parry.";  // how to avoid the nova
                            }
                        }
                    }
                    else  // otherwise
                    {
                        if (BossState == 3)  // if the Priest is coming down
                        {
                            Objective = "PRIEST DESCENDING — close in and strike [J]!";  // strike now
                        }
                        else  // otherwise
                        {
                            Objective = "The Priest flies between casts. Jump-strike him or punish his low recovery.";  // general fight hint
                        }
                    }
                }
            }

            string state = attackAge < .5f ? "attack" : !Grounded ? "jump" : Mathf.Abs(axis) > .05f ? "run" : "idle";  // pick Kael's animation: attack, jump, run or idle
            if (animationState != state)  // only if it changed
            {
                playerAnimator.Play(state, 0, 0);  // play it from the start
                animationState = state;  // remember it
            }

            playerArt.color = Time.time < immunity ? new Color(1, 1, 1, .5f + .5f * Mathf.Abs(Mathf.Sin(Time.time * 25))) : Color.white;  // blink while immune, normal colours otherwise
        }

        // Lab 2: Rigidbody2D movement belongs in the physics update.
        void FixedUpdate()  // FixedUpdate runs at a steady rate with the physics
        {
            if (!Active)  // if Kael cannot be controlled
            {
                if (!Paused)  // and the game is not paused
                {
                    player.velocity = Vector2.zero;  // stop Kael
                }

                return;  // stop here
            }

            if (Phase == 3) MoveFlyingBoss();  // move the flying Priest during the boss fight
            var filter = new ContactFilter2D();  // settings for the ground check
            filter.SetLayerMask(1 << 29);  // only the gameplay layer (29)
            filter.useTriggers = false;  // ignore triggers
            Grounded = false;  // not on the floor until proven
            int count = playerBody.Cast(Vector2.down, filter, cast, .08f);  // test a little below Kael's feet
            for (int i = 0; i < count; i++)  // for every thing found
            {
                if (cast[i].normal.y > .7f && cast[i].collider != bossCollider && player.velocity.y < .3f)  // a floor facing up (not the Priest) while Kael is not rising
                {
                    Grounded = true;  // Kael is on the floor
                }
            }

            if (Time.time >= stunUntil)  // if Kael is not stunned
            {
                float speed = moveSpeed;  // normal running speed
                if (attackAge < .35f)  // while striking
                {
                    speed = 1.6f;  // move slowly
                }

                float horizontalSpeed = axis * speed;  // speed from the left/right input
                if (Time.time < dodgeUntil)  // while dodging
                {
                    horizontalSpeed = Facing * dodgeSpeed;  // dash in the facing direction
                }

                player.velocity = new Vector2(horizontalSpeed, player.velocity.y);  // apply the speed, keeping the vertical speed
            }

            float low = Phase == 3 ? 44 : -3;  // left limit for this phase
            float high = Phase == 1 ? 37 : Phase == 2 ? 75 : Phase == 3 ? 73 : 82;  // right limit for this phase
            player.position = new Vector2(Mathf.Clamp(player.position.x, low, high), player.position.y);  // keep Kael inside the limits
        }

        // Spend stamina and briefly avoid damage without disabling body collision.
        public void Dash()  // dodges: a short dash with a moment of immunity
        {
            if (!Active || Stamina < 25 || Time.time < dodgeUntil + .5f)  // not allowed now, too little energy, or too soon after the last dodge
            {
                return;  // stop here
            }

            Stamina -= 25;  // costs 25 energy
            dodgeUntil = Time.time + .17f;  // the dash lasts 0.17 seconds
            immunity = Mathf.Max(immunity, dodgeUntil);  // immune until the dash ends
        }

        // Lab 7: input starts an attack; the active hitbox applies damage once.
        public void Attack()  // starts a sword strike
        {
            if (!Active || Time.time < nextAttack || Stamina < 14)  // not allowed now, too soon, or too little energy
            {
                return;  // stop here
            }

            Stamina -= 14;  // costs 14 energy
            attackAge = 0;  // the strike starts now
            nextAttack = Time.time + .58f;  // next strike in 0.58 seconds
            swingHit = false;  // the Priest was not hit by this strike yet
            hitTargets.Clear();  // no targets hit by this strike yet
            Sound(strike);  // swing sound
        }

        void ResolveStrike()  // checks what the sword hits
        {
            int count = Physics2D.OverlapBoxNonAlloc(player.position + new Vector2(Facing * 1.1f, 1), new Vector2(1.7f, 1.7f), 0, targets, 1 << 29);  // everything in the box in front of Kael on the gameplay layer
            for (int i = 0; i < count; i++)  // for every thing found
            {
                var target = targets[i].GetComponent<SanctuaryTarget>();  // is it a ward or the binding?
                if (target && hitTargets.Add(target))  // a target not hit by this strike yet
                {
                    target.Hit(28);  // damage it
                }

                if (targets[i] == bossCollider && !swingHit)  // the Priest, not hit by this strike yet
                {
                    swingHit = true;  // he has been hit by this strike
                    HitBoss(28);  // damage him
                }
            }
        }

        public void HitBoss(int amount)  // damages the Priest
        {
            if (Phase != 3 || BossHealth <= 0)  // only during the fight while he has health
            {
                return;  // stop here
            }

            BossHealth = Mathf.Max(0, BossHealth - amount - (BossState == 3 ? 12 : 0));  // lose health (12 more while he is descending)
            Hits++;  // one more hit
            Sound(impact);  // hit sound
            hitStop = Time.time + .045f;  // freeze the game for a moment
            shakeUntil = Time.time + .12f;  // shake the camera
            if (BossHealth == 0)  // if he has no health left
            {
                Phase = 4;  // the Priest is beaten
                bossCollider.enabled = false;  // his collider off
                warning.enabled = false;  // hide the spell warning
                bossAnimator.Play("death", 0, 0);  // play his death animation
                bossDeathAt = Time.time + 1.2f;  // the animation takes 1.2 seconds
                mirror.color = Color.cyan;  // light the mirror exit
                checkpoint = 74;  // checkpoint by the mirror
                Objective = "The Priest's promise dissolves. Mira was never here.";  // story line
                Sound(seal);  // seal sound
            }
        }

        public void Parry()  // raises the parry
        {
            if (!Active || Stamina < 18 || Time.time < nextParry)  // not allowed now, too little energy, or too soon
            {
                return;  // stop here
            }

            Stamina -= 18;  // costs 18 energy
            parryUntil = Time.time + .22f;  // the parry lasts 0.22 seconds
            nextParry = Time.time + .65f;  // next parry in 0.65 seconds
        }

        // Lab 6: damage, immunity, flicker and knockback.
        public void Hurt(int damage)  // hurts Kael (pushed back from the way he faces)
        {
            Hurt(damage, player.position + new Vector2(Facing, 0));  // treat the hit as coming from in front of him
        }

        // Same knockback as Level 6: Kael is thrown 4 units sideways and 2 up, away from what hit him.
        public void Hurt(int damage, Vector2 from)  // hurts Kael and knocks him away from "from"
        {
            if (!Active || Time.time < immunity)  // not allowed now, or still immune
            {
                return;  // stop here
            }

            Health = Mathf.Max(0, Health - damage);  // lose health, not below zero
            DamageEvents++;  // one more damage event
            immunity = Time.time + .8f;  // immune for 0.8 seconds
            stunUntil = Time.time + .16f;  // cannot steer for 0.16 seconds (Level 6 knockback length)
            player.velocity = new Vector2(player.position.x >= from.x ? 4 : -4, 2);  // knocked away from the hit and up (Level 6 values)
            Sound(impact);  // hit sound
            shakeUntil = Time.time + .15f;  // shake the camera
            if (Dead)  // if no health is left
            {
                LoseLife();  // lose a life
            }
        }

        public void BreakBinding()  // Kael breaks the binding and refuses the false Mira
        {
            if (Phase != 1 || !Questioned || Refused)  // only at the altar, after she spoke, and only once
            {
                return;  // stop here
            }

            Refused = true;  // refused
            falseMira.enabled = false;  // hide the false Mira
            binding.enabled = false;  // hide the binding
            Phase = 2;  // on to the way to the arena
            checkpoint = 35;  // checkpoint at the altar
            Health = MaxHealth;  // full health
            Sound(seal);  // seal sound
        }

        // Shared checkpoints call this automatically when the player touches them.
        public void SetCheckpoint(Vector2 point)  // saves a checkpoint
        {
            checkpoint = point.x;  // remember its x position
            Health = MaxHealth;  // full health
            Sound(seal);  // seal sound
        }

        public void Interact()  // E pressed: talk at the altar or use a checkpoint
        {
            if (!Active)  // only while Kael can be controlled
            {
                return;  // stop here
            }

            float x = player.position.x;  // Kael's x position
            if (Phase == 1 && Mathf.Abs(x - 30) < 2)  // at the altar during the altar phase
            {
                Questioned = true;  // the false Mira speaks
                Sound(seal);  // seal sound
            }

            if ((Mathf.Abs(x - 18) < 1.6f || Mathf.Abs(x - 36) < 1.6f) && Time.time > checkpointCooldown)  // next to one of the awakening checkpoints and not too soon
            {
                bool first = x < 25 ? !checkpointOne : !checkpointTwo;  // true the first time this checkpoint is used
                if (x < 25)  // the first checkpoint
                {
                    checkpointOne = true;  // it is used
                }
                else  // the second checkpoint
                {
                    checkpointTwo = true;  // it is used
                }

                if (x < 25)  // the first checkpoint
                {
                    checkpoint = 18;  // return here after losing a life
                }
                else  // the second checkpoint
                {
                    checkpoint = 36;  // return here after losing a life
                }

                if (first)  // the first time it is used
                {
                    Health = MaxHealth;  // full health
                }

                checkpointCooldown = Time.time + 1;  // wait 1 second before it can be used again
                Sound(seal);  // seal sound
            }

            if (Refused && Phase == 2 && Mathf.Abs(x - 18) < 1.6f)  // after refusing, the first checkpoint takes Kael ahead
            {
                player.position = new Vector2(36, .1f);  // move him to the second checkpoint
                checkpoint = 36;  // return here after losing a life
            }

            if (Phase == 4 && x > 77 && Time.time > bossDeathAt)  // the Priest is beaten, Kael is at the mirror and the death animation is over
            {
                Completed = true;  // the level is complete
                player.velocity = Vector2.zero;  // Kael stands still
                Objective = "LEVEL 4 COMPLETE — Kael refused the lie. The mirror route is open.";  // completion text
                Sound(seal);  // seal sound
                onCompleted.Invoke();  // tell other scripts the level is done
            }
        }

        public void TogglePause()  // pauses or resumes the level
        {
            if (Dead || Completed)  // not while dead or finished
            {
                return;  // stop here
            }

            Paused = !Paused;  // switch the pause on or off
            Time.timeScale = Paused ? 0 : 1;  // freeze or run the time
            AudioListener.pause = Paused;  // pause or run the sound
        }

        // Kinematic flight is updated with physics, separately from spell timers.
        void MoveFlyingBoss()  // flies the Priest
        {
            flightClock += Time.fixedDeltaTime;  // advance the flight timer
            float height = 2.6f + Mathf.Sin(flightClock * 1.8f) * .55f;  // bob up and down
            float targetX = bossBody.position.x;  // stay at the same x by default
            if (BossState != 1)  // unless he is getting ready to cast
            {
                float side = Mathf.Sign(bossBody.position.x - player.position.x);  // which side of Kael he is on
                if (side == 0) side = 1;  // if exactly above, use the right side
                                // Advance toward Kael; stay still only while telegraphing a cast.
                float distance = BossState == 0 ? 2.5f : 1.25f;  // further away while flying, closer while low
                targetX = Mathf.Clamp(player.position.x + side * distance, 44.5f, 72.5f);  // where to fly, inside the arena
            }
            if (BossState == 2 || BossState == 3)  // while low or descending
            {
                height = Mathf.Clamp(player.position.y + .45f, .45f, 3.2f);  // fly down near Kael's height
            }
            Vector2 target = new Vector2(targetX, height);  // the point to fly to
            bossBody.MovePosition(Vector2.MoveTowards(bossBody.position, target, 3.8f * Time.fixedDeltaTime));  // fly towards it at 3.8 units per second
            bossArt.flipX = player.position.x < bossBody.position.x;  // face Kael
        }

        void UpdateBoss()  // runs the Priest's attack cycle
        {
            BossTimer -= Time.deltaTime;  // count the current state down
            if (BossState == 0 && BossTimer <= 0)  // flying and the wait is over
            {
                BossPattern = patternCount++ % 3;  // next spell in turn: aimed, fan, nova
                BossState = 1;  // getting ready to cast
                BossTimer = BossHealth <= 150 ? .9f : 1.2f;  // shorter warning below half health
                // Lock the aim before firing, allowing the player to evade it.
                spellAim = playerBody.bounds.center;  // aim at Kael now
                warning.enabled = true;  // show the warning
                warning.transform.position = spellAim;  // put it where the spell aims
                warning.transform.localScale = new Vector3(.45f, .12f, 1);  // a small flat mark
                warning.color = BossPattern == 2 ? Color.magenta : new Color(1, .7f, .1f);  // pink for the nova, orange for the others
                bossAnimator.Play("idle");  // idle animation
                Sound(warningSound);  // warning sound
            }
            else if (BossState == 1 && BossTimer <= 0)  // getting ready and the warning is over
            {
                CastSpell();  // cast the spell
                warning.enabled = false;  // hide the warning
                BossState = 2;  // low recovery
                BossTimer = BossHealth <= 150 ? 2.5f : 3f;  // shorter rest below half health
                bossAnimator.Play("attack", 0, 0);  // attack animation
            }
            else if ((BossState == 2 || BossState == 3) && BossTimer <= 0)  // resting or descending and the time is up
            {
                if (BossHealth <= 150 && !shieldsSpawned)  // below half health and the wards were not shown yet
                {
                    shieldsSpawned = true;  // only once
                    // Half health increases spell pace without granting invulnerability.
                    foreach (SanctuaryTarget ward in wards) ward.ResetTarget(false);  // reset every ward
                    Sound(seal);  // seal sound
                }
                BossState = 0;  // back to flying
                BossTimer = BossHealth <= 150 ? 1f : 1.4f;  // shorter wait below half health
                bossAnimator.Play("idle");  // idle animation
            }
        }

        void CastSpell()  // fires the current spell
        {
            Vector2 origin = bossBody.position + Vector2.up * 1.2f;  // the Priest's hands
            Vector2 direction = (spellAim - origin).normalized;  // direction to the aimed spot
            if (BossPattern == 0)  // aimed spell
            {
                PriestBolt.Create(this, origin, direction, 7, 16);  // one fast bolt
            }
            else if (BossPattern == 1)  // fan spell
            {
                for (int i = -1; i <= 1; i++)  // three bolts
                {
                    Vector2 spread = Quaternion.Euler(0, 0, i * 18) * direction;  // turn each 18 degrees apart
                    PriestBolt.Create(this, origin, spread, 6, 14);  // fire it
                }
            }
            else  // nova
            {
                for (int i = 0; i < 12; i++)  // twelve bolts
                {
                    Vector2 radial = Quaternion.Euler(0, 0, i * 30 + 15) * Vector2.right;  // every 30 degrees around him
                    PriestBolt.Create(this, origin, radial, 4.5f, 12);  // fire it
                }
            }
            SpellsCast++;  // one more spell
            Sound(strike);  // cast sound
        }

        public bool ReceiveMagic(Vector2 origin, int amount)  // a bolt reached Kael: true if he parried it
        {
            if (!Active) return false;  // no effect while Kael cannot be controlled
            if (Parrying && Facing == Mathf.Sign(origin.x - player.position.x))  // parrying and facing the bolt
            {
                Parries++;  // one more parry
                Sound(parry);  // parry sound
                return true;  // parried
            }
            Hurt(amount, origin);  // hurt Kael and knock him away from the bolt
            return false;  // not parried
        }

        public void ReflectedMagicHit()  // a parried bolt hit the Priest
        {
            HitBoss(45);  // damage him
            if (Phase == 3)  // during the fight
            {
                BossState = 3;  // he comes down
                BossTimer = 2.2f;  // for 2.2 seconds
                warning.enabled = false;  // hide the spell warning
            }
        }

        void LateUpdate()  // LateUpdate runs after everything has moved
        {
            if (!view)  // if no camera is set
            {
                return;  // stop here
            }

            float x = Mathf.Clamp(player.position.x, 6, 73);  // follow Kael inside the level limits
            view.transform.position = Vector3.Lerp(view.transform.position, new Vector3(x, 2, -10), 1 - Mathf.Exp(-9 * Time.unscaledDeltaTime));  // move the camera smoothly towards Kael
            if (Time.time < shakeUntil && !Paused)  // while shaking and not paused
            {
                view.transform.position += new Vector3(Random.Range(-.04f, .04f), Random.Range(-.04f, .04f), 0);  // move it a tiny random amount
            }
        }
    }
}




