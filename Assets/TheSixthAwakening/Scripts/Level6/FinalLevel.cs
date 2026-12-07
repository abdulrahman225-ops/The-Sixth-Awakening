using System;  // gives access to basic C# types (Action, Math, Exception)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes
using UnityEngine.SceneManagement;  // lets the script load scenes
using SixthAwakening.LevelSix;  // lets it use FinaleSequence, DreamApproach and FinaleAudio

namespace SixthAwakening.Finale  // groups the Level 6 scripts
{
    public static class RunState  // values that stay between Level 6 reloads in one play session (static: one shared copy)
    {
        public static int checkpoint = 1;  // the stage to start from after a reload
        public static int score;  // memory score
        public static int lives = 3;  // lives left
        public static float seconds;  // time played in Level 6
        public static readonly HashSet<string> items = new HashSet<string>();  // ids of the items picked up
        public static void NewRun()  // clears everything for a fresh Level 6 run
        {
            checkpoint = 1;  // start at stage 1
            score = 0;  // no score
            lives = 3;  // 3 lives
            seconds = 0;  // no time
            items.Clear();  // no items
        }
    }

    [DefaultExecutionOrder(-50)]  // runs before most other scripts each frame
    public sealed class FinalLevel : MonoBehaviour  // the Level 6 manager: player, stages, boss, Mira, hazards, pickups and HUD values
    {
        public FinaleSequence art;  // the art and objects of the scene (FinaleSequence holds the links)
        public GameObject collapseRoute;  // the collapsing route of stage 3
        public GameObject realBoss;  // the real Veyr (stage 5)
        public GameObject stageOneHazards;  // the stage 1 hazards
        public SpriteRenderer slash;  // the sword slash picture
        public ParticleSystem sparks;  // the spark particles
        public DreamProjectile projectilePrefab;  // the magic shot to copy when firing
        public DamageTarget[] engineNodes;  // the dream engine nodes (stage 5)
        public DamageTarget[] chains;  // the chains holding Kael (stage 6)
        public LevelHazard[] hazards;  // every hazard in the level
        public LevelPickup[] pickups;  // every pickup in the level
        public LevelHud hud;  // the HUD
        public bool testInput;  // true when the tests drive the player
        public float inputX;  // test left/right input
        public bool inputJump;  // test jump input
        public bool inputAttack;  // test strike input
        public bool inputParry;  // test parry input
        public bool inputShot;  // test shot input
        public bool inputDash;  // test dodge input
        public bool inputInteract;  // test use input
        public int Stage { get; private set; }  // which stage is being played (1 to 6)
        public float Stamina { get; private set; } = 100;  // energy for strikes, parries, dodges and shots
        public int Health { get; private set; } = 150;  // health right now

        public int MaximumHealth  // the most health possible
        {
            get  // worked out every time it is read
            {
                if (Stage >= 4)  // from stage 4 the player is Mira
                {
                    return 400;  // Mira's maximum
                }
                else  // otherwise
                {
                    return 150; // Kael
                }
            }
        }

        public int BossHealth { get; private set; }  // the boss's health
        public int BossMaximum { get; private set; }  // the boss's maximum health
        public int Stability { get; private set; } = 100;  // Kael's stability in stage 4 and 6 (falls while Mira takes too long)
        public int BossPhase { get; private set; }  // the boss's attack step
        public int Pattern { get; private set; }  // which attack the boss is doing
        public float BossTimer { get; private set; }  // time left in the boss's step
        public float StageTime { get; private set; }  // time spent in the current stage
        public int Lives { get; private set; } = 3;  // lives left
        public int Score { get; private set; }  // memory score
        public int Facing { get; private set; } = 1;  // 1 = facing right, -1 = facing left
        public int MeleeHits { get; private set; }  // sword hits landed
        public int ParryCount { get; private set; }  // successful parries
        public int ShotsHit { get; private set; }  // shots that hit
        public int DamageEvents { get; private set; }  // times the player was hurt
        public bool Grounded { get; private set; }  // true while standing on the floor
        public bool Paused { get; private set; }  // true while the pause screen shows
        public bool InventoryOpen { get; private set; }  // true while the inventory is open
        // True while a full-screen video cutscene is playing; gameplay is frozen and input ignored.
        public bool CutscenePlaying { get; set; }  // set by the cutscene player
        private CutscenePlayer cutscenes;  // the cutscene player
        public CutscenePlayer Cutscenes { get { return cutscenes; } }  // lets other scripts reach the cutscene player
        public bool Dead { get; private set; }  // true when the player has no health
        public bool Won { get; private set; }  // true once the level is won

        public float EndingAge  // seconds since the ending started
        {
            get  // worked out every time it is read
            {
                if (Won)  // after winning
                {
                    return Mathf.Max(0, Time.time - endingAt + 12);  // time since the ending began
                }
                else  // otherwise
                {
                    return 0;  // zero
                }
            }
        }

        private Animator freedKael;  // plays freed Kael's animations
        private Vector3 captiveStart;  // where chained Kael starts
        private Color captiveColor;  // chained Kael's normal colour
        public bool SealOne { get; private set; }  // true once the blue seal is used
        public bool SealTwo { get; private set; }  // true once the gold seal is used
        public int WardHealth { get; private set; }  // hits left on the ward
        public string Objective { get; private set; }  // the objective text on the HUD
        public float ImmuneUntil { get; private set; }  // the player cannot be hurt until this time

        public float AttackAge  // how long ago the strike started
        {
            get  // worked out every time it is read
            {
                return attackAge;  // the stored value
            }
        }

        public bool Parrying  // true while the parry is up
        {
            get  // worked out every time it is read
            {
                return Time.time < parryUntil;  // until the parry ends
            }
        }

        public Rigidbody2D Player { get; private set; }  // the player's physics body
        public Collider2D PlayerCollider { get; private set; }  // the player's collider
        public Rigidbody2D BossBody { get; private set; }  // the boss's physics body
        public Collider2D BossCollider { get; private set; }  // the boss's collider

        public GameObject BossObject  // the boss object (read by the tests)
        {
            get  // worked out every time it is read
            {
                return boss;  // the stored boss
            }
        }

        public int EnginesRemaining  // engine nodes still standing
        {
            get  // worked out every time it is read
            {
                return CountAlive(engineNodes);  // count them
            }
        }

        public int ChainsRemaining  // chains still standing
        {
            get  // worked out every time it is read
            {
                return CountAlive(chains);  // count them
            }
        }

        public int AudioEvents { get; private set; }  // how many sounds were played (used by the tests)
        public float AudioPeak { get; private set; }  // loudest sample heard (used by the tests)
        public bool SuppressSceneChanges { get; set; }  // true in tests so the level does not load other scenes

        private GameObject boss;  // the boss being fought
        private Animator actorAnim;  // plays the player's animations
        private Animator bossAnim;  // plays the boss's animations
        private SpriteRenderer actorSprite;  // the player's picture
        private SpriteRenderer bossSprite;  // the boss's picture
        private AudioSource sfx;  // plays sound effects
        private AudioSource bed;  // plays the background loop
        private FinaleAudio clips;  // the sound clips (stored on FinaleAudio)
        private readonly Collider2D[] overlaps = new Collider2D[24];  // reusable list for sword hits
        private readonly RaycastHit2D[] groundHits = new RaycastHit2D[12];  // reusable list for ground checks
        private readonly HashSet<DamageTarget> swingVictims = new HashSet<DamageTarget>();  // targets the current strike already hit
        private readonly HashSet<string> collected = new HashSet<string>();  // pickups already collected
        private readonly float[] audioSamples = new float[128];  // reusable list of audio samples
        private float axis;  // left/right input this frame
        private float buffer;  // time left to use a jump press
        private float coyote;  // time left to jump after leaving a ledge
        private float attackAge = 9;  // time since the strike started
        private float attackCooldown;  // earliest time for the next strike
        private float parryUntil;  // when the parry ends
        private float parryCooldown;  // earliest time for the next parry
        private float dashUntil;  // when the dodge ends
        private float knockUntil;  // when the knockback ends
        private float freezeUntil;  // the game freezes for a moment until this time after a hit
        private float shakeUntil;  // the camera shakes until this time
        private float flashUntil;  // the player flashes red until this time
        private float bossFlashUntil;  // the boss flashes until this time
        private float shotReady;  // earliest time for the next shot
        private float stepAt;  // earliest time for the next footstep
        private float endingAt;  // when the ending began
        private float checkpointX = -4;  // checkpoint x
        private float checkpointY = .1f;  // checkpoint y
        private float bossAxis;  // the boss's walking direction
        private float stabilityTick;  // timer for the stability drain
        private float zoom = 5;  // camera zoom
        private int attackDirection;  // direction of the strike
        private int attackPattern;  // which strike animation
        private int bossFacing = 1;  // 1 = boss faces right, -1 = left
        private int patternCounter;  // counts boss attacks
        private string actorState;  // the player's animation playing now
        private string bossState;  // the boss's animation playing now
        private Vector2 knock;  // knockback speed
        int CountAlive(DamageTarget[] targets)  // counts the targets that still have health
        {
            int count = 0;  // start at zero
            foreach (var t in targets)  // every target
            {
                if (t.health > 0)  // still standing
                {
                    count++;  // count it
                }
            }

            return count;  // give the count back
        }

        public bool Interactive  // true while the player can act
        {
            get  // worked out every time it is read
            {
                return !Paused && !InventoryOpen && !Dead && !Won && !(Stage == 3 && StageTime < 5) && Time.time >= freezeUntil;  // not paused, inventory closed, alive, not won, not in the first 5 s of the collapse, not in a hit freeze
            }
        }

        void Awake()  // Awake runs before Start
        {
            art.enabled = false;  // switch off the old stage flow
            art.approach.enabled = false;  // switch off the old stage 1 movement
            clips = art.GetComponent<FinaleAudio>();  // find the sound clips
            if (clips)  // if they exist
            {
                clips.enabled = false;  // switch off the old audio watcher
            }

            Player = art.approach.GetComponent<Rigidbody2D>();  // the player's body
            PlayerCollider = art.approach.GetComponent<Collider2D>();  // the player's collider
            sfx = gameObject.AddComponent<AudioSource>();  // add a sound effect player
            sfx.playOnAwake = false;  // do not play at the start
            sfx.spatialBlend = 0;  // 2D sound
            sfx.volume = .65f;  // its volume
            bed = gameObject.AddComponent<AudioSource>();  // add a background player
            bed.playOnAwake = false;  // do not play at the start
            bed.loop = true;  // loop it
            bed.spatialBlend = 0;  // 2D sound
            bed.volume = .1f;  // quiet
            if (clips)  // if the clips exist
            {
                bed.clip = clips.ambience;  // use the background loop
            }

            art.approach.health.ResetHealth();  // full health
            if (!GetComponent<InventoryScreen>())  // if there is no inventory screen
            {
                gameObject.AddComponent<InventoryScreen>().level = this;  // add one and link it to this level
            }

            cutscenes = GetComponent<CutscenePlayer>();  // find the cutscene player
            if (!cutscenes)  // if there is no cutscene player
            {
                cutscenes = gameObject.AddComponent<CutscenePlayer>();  // add one
            }

            cutscenes.level = this;  // link it to this level

            captiveStart = art.captive.transform.position;  // remember where chained Kael starts
            captiveColor = art.captive.GetComponent<SpriteRenderer>().color;  // remember his colour
        }

        void Start()  // Start runs once when the scene begins
        {
            Lives = RunState.lives;  // lives from the session
            Score = RunState.score;  // score from the session
            BeginStage(Mathf.Clamp(RunState.checkpoint, 1, 6));  // start at the saved stage
            if (bed.clip)  // if there is a background loop
            {
                bed.Play();  // play it
            }
        }

        void OnDisable()  // runs when the level is closed
        {
            InventoryOpen = false;  // inventory closed
            Time.timeScale = 1;  // time runs normally
            AudioListener.pause = false;  // sound is not paused
        }

        public void Sound(AudioClip clip, float pitch = 1)  // plays a sound effect at a pitch
        {
            if (!clip)  // if no clip was given
            {
                return;  // stop here
            }

            sfx.pitch = pitch;  // set the pitch
            sfx.PlayOneShot(clip);  // play it once
            AudioEvents++;  // count it
        }

        void Sound(string name)  // plays a sound by its name
        {
            if (!clips)  // if the clips are missing
            {
                return;  // stop here
            }

            AudioClip clip = name == "strike" ? clips.strike : name == "parry" ? clips.parry : name == "impact" ? clips.impact : name == "wave" ? clips.wave : name == "warning" ? clips.warning : name == "collapse" ? clips.collapse : name == "seal" ? clips.seal : name == "jump" ? clips.jump : name == "land" ? clips.land : name == "complete" ? clips.complete : clips.step;  // pick the clip for the name (footstep if unknown)
            Sound(clip, name == "step" ? UnityEngine.Random.Range(.9f, 1.1f) : 1);  // play it; footsteps get a slightly random pitch
        }

        public void BeginStage(int stage)  // starts (or restarts) a stage
        {
            art.captive.transform.position = captiveStart;  // chained Kael back in place
            art.captive.GetComponent<SpriteRenderer>().color = captiveColor;  // his normal colour
            if (freedKael)  // if freed Kael was animating
            {
                freedKael.enabled = false;  // stop it
            }

            Stage = stage;  // remember the stage
            RunState.checkpoint = stage;  // save it for reloads
            Health = MaximumHealth;  // full health
            Stamina = 100;  // full energy
            Dead = Won = false;  // alive and not won
            StageTime = 0;  // stage timer at zero
            axis = buffer = coyote = 0;  // clear the input
            attackAge = 9;  // no strike in progress
            attackCooldown = parryUntil = parryCooldown = dashUntil = knockUntil = freezeUntil = 0;  // clear all the timers
            ImmuneUntil = Time.time + .7f;  // a short safe moment at the start
            actorState = bossState = null;  // replay the animations
            slash.enabled = false;  // hide the slash
            Facing = 1;  // face right
            art.approach.view.transform.position = new Vector3(stage == 1 ? 0 : stage == 2 ? 52 : stage == 3 ? 80 : 97, 2, -10);  // camera at the stage start
            art.approach.backdrop.gameObject.SetActive(stage == 1);  // stage 1 background only in stage 1
            stageOneHazards.SetActive(stage == 1);  // stage 1 hazards only in stage 1
            art.dreamArena.SetActive(stage == 2);  // dream arena only in stage 2
            collapseRoute.SetActive(stage == 3);  // collapse route only in stage 3
            art.throneRoom.SetActive(stage >= 4);  // throne room from stage 4
            art.kaelVisual.SetActive(stage < 4);  // Kael is played before stage 4
            art.miraVisual.SetActive(stage >= 4);  // Mira is played from stage 4
            if (stage < 4)  // before stage 4
            {
                actorAnim = art.approach.animator;  // Kael's animations
            }
            else  // from stage 4
            {
                actorAnim = art.miraAnimator;  // Mira's animations
            }

            if (stage < 4)  // before stage 4
            {
                actorSprite = art.approach.visual;  // Kael's picture
            }
            else  // from stage 4
            {
                actorSprite = art.miraVisual.GetComponent<SpriteRenderer>();  // Mira's picture
            }

            actorSprite.color = Color.white;  // normal colours
            art.captive.SetActive(stage >= 4);  // chained Kael shows from stage 4
            art.boss.SetActive(stage == 2);  // the Dream Sovereign only in stage 2
            realBoss.SetActive(stage == 5);  // the real Veyr only in stage 5
            if (stage == 5)  // in stage 5
            {
                boss = realBoss;  // fight the real Veyr
            }
            else  // otherwise
            {
                boss = art.boss;  // the Dream Sovereign
            }

            bossAnim = boss.GetComponent<Animator>();  // the boss's Animator
            bossSprite = boss.GetComponent<SpriteRenderer>();  // the boss's picture
            BossBody = boss.GetComponent<Rigidbody2D>();  // the boss's body
            BossCollider = boss.GetComponent<Collider2D>();  // the boss's collider
            BossCollider.enabled = true;  // switch it on
            bossSprite.color = Color.white;  // normal colours
            if (stage == 5)  // in stage 5
            {
                BossMaximum = 300;  // 300 health
            }
            else  // otherwise
            {
                BossMaximum = 300;  // 300 health
            }

            BossHealth = BossMaximum;  // full boss health
            BossPhase = 0;  // boss waiting
            BossTimer = 1.7f;  // 1.7 seconds before the first attack
            patternCounter = 0;  // attack count at zero
            Pattern = 0;  // first attack
            BossBody.position = new Vector2(stage == 5 ? 110 : 61, 0);  // boss at his start
            bossAxis = 0;  // boss standing still
            art.warning.enabled = false;  // no warning
            SealOne = SealTwo = false;  // seals not used
            WardHealth = 3;  // full ward
            art.ward.GetComponent<DamageTarget>().ResetTarget();  // ward back to full
            art.ward.enabled = stage == 4;  // ward only in stage 4
            art.ward.color = new Color(.8f, .4f, 1);  // violet
            art.anchorOne.color = Color.white;  // blue seal colour
            art.anchorTwo.color = new Color(1, .95f, .85f);  // gold seal colour
            art.anchorOne.gameObject.SetActive(stage == 4);  // blue seal only in stage 4
            art.anchorTwo.gameObject.SetActive(stage == 4);  // gold seal only in stage 4
            foreach (var node in engineNodes)  // every engine node
            {
                node.ResetTarget();  // back to full
                node.gameObject.SetActive(stage == 5);  // only in stage 5
            }

            foreach (var link in chains)  // every chain
            {
                link.ResetTarget();  // back to full
                link.gameObject.SetActive(stage == 6);  // only in stage 6
            }

            foreach (var hazard in hazards)  // every hazard
            {
                hazard.ResetHazard();  // put it back
            }

            foreach (var pickup in pickups)  // every pickup
            {
                pickup.gameObject.SetActive(pickup.stage == stage && !collected.Contains(pickup.id));  // show it if it belongs to this stage and was not collected
            }

            foreach (var shot in FindObjectsOfType<DreamProjectile>())  // every magic shot
            {
                if (shot.gameObject.scene == gameObject.scene)  // if it is in this scene
                {
                    Destroy(shot.gameObject);  // remove it
                }
            }

            Stability = 100;  // full stability
            stabilityTick = Time.time + 8;  // stability starts dropping after 8 seconds
            if (stage == 1)  // stage 1
            {
                checkpointX = -4;  // its start x
            }
            else  // otherwise
            {
                if (stage == 2)  // stage 2
                {
                    checkpointX = 48;  // its start x
                }
                else  // otherwise
                {
                    if (stage == 3)  // stage 3
                    {
                        checkpointX = 74;  // its start x
                    }
                    else  // stages 4 to 6
                    {
                        checkpointX = 92;  // their start x
                    }
                }
            }

            checkpointY = .12f;  // start y
            Player.simulated = true;  // physics on
            Player.position = new Vector2(checkpointX, checkpointY);  // player at the start
            Player.velocity = Vector2.zero;  // stand still
            art.approach.view.orthographicSize = 5;  // camera zoom
            zoom = 5;  // remember the zoom
            if (stage >= 3)  // from stage 3
            {
                Inventory.Add("crimson-thread");  // the thread has been found
            }

            if (stage >= 5)  // from stage 5
            {
                Inventory.Add("blue-seal");  // the blue seal is owned
                Inventory.Add("gold-seal");  // the gold seal is owned
            }

            if (stage >= 6)  // in stage 6
            {
                Inventory.Add("engine-shard");  // the engine shard is owned
            }

            Sound(stage == 3 ? "collapse" : "seal");  // collapse sound for stage 3, seal sound otherwise
            UpdateObjective();  // write the objective
        }

        public void TogglePause()  // pauses or resumes Level 6
        {
            if (Dead || Won || InventoryOpen)  // not while dead, won or in the inventory
            {
                return;  // stop here
            }

            Paused = !Paused;  // switch the pause on or off
            Time.timeScale = Paused ? 0 : 1;  // freeze or run the time
            AudioListener.pause = Paused;  // pause or run the sound
            inputJump = inputAttack = inputShot = inputParry = inputInteract = inputDash = false;  // clear the input
        }

        public void ToggleInventory()  // opens or closes the inventory
        {
            if (Dead || Won || Paused)  // not while dead, won or paused
            {
                return;  // stop here
            }

            InventoryOpen = !InventoryOpen;  // switch it
            Time.timeScale = InventoryOpen ? 0 : 1;  // freeze the game while it is open
            inputJump = inputAttack = inputShot = inputParry = inputInteract = inputDash = false;  // clear the input
        }

        // Read input and advance the current stage.
        void Update()  // Update runs once every frame
        {
            bed.GetOutputData(audioSamples, 0);  // read the background sound
            foreach (float sample in audioSamples)  // for every sample
            {
                AudioPeak = Mathf.Max(AudioPeak, Mathf.Abs(sample));  // keep the loudest
            }

            if (CutscenePlaying)  // while a cutscene plays
            {
                return;  // do nothing else
            }

            if (!testInput && Input.GetKeyDown(KeyCode.Escape))  // Escape pressed (not in tests)
            {
                if (InventoryOpen)  // inventory open
                {
                    ToggleInventory();  // close it
                }
                else  // otherwise
                {
                    TogglePause();  // pause or resume
                }
            }
            else if (!testInput && Input.GetKeyDown(KeyCode.I))  // I pressed (not in tests)
            {
                ToggleInventory();  // open or close the inventory
            }

            if (Paused || InventoryOpen)  // paused or in the inventory
            {
                return;  // do nothing else
            }

            if (!testInput && Input.GetKeyDown(KeyCode.R) && !Won)  // R pressed (not in tests) and not won
            {
                Retry();  // back to the checkpoint
                return;  // stop here
            }

            if (Dead)  // dead
            {
                return;  // wait for R or the pause screen
            }

            if (Won)  // after winning
            {
                UpdateEnding();  // run the ending
                if (Time.time > endingAt && !SuppressSceneChanges)  // the ending is over and scene changes are allowed
                {
                    RunState.score = Score;  // save the score
                    RunState.seconds += StageTime;  // add the stage time
                    SceneManager.LoadScene("FinaleVictory");  // load the victory screen
                }

                return;  // stop here
            }

            StageTime += Time.deltaTime;  // count the stage time
            if (Time.time < freezeUntil)  // during a hit freeze
            {
                return;  // stop here
            }

            Stamina = Mathf.Min(100, Stamina + 22 * Time.deltaTime);  // refill energy, up to 100
            if (testInput)  // in a test
            {
                axis = inputX;  // use the test input
            }
            else  // otherwise
            {
                axis = Input.GetAxisRaw("Horizontal");  // read the A/D or arrow keys
            }

            if (Stage == 3 && StageTime < 5)  // the first 5 seconds of the collapse
            {
                axis = 0;  // no movement
            }

            if (Interactive)  // if the player can act
            {
                if (Mathf.Abs(axis) > .05f && attackAge > .36f)  // moving and not in the middle of a strike
                {
                    if (axis > 0)  // right
                    {
                        Facing = 1;  // face right
                    }
                    else  // left
                    {
                        Facing = -1;  // face left
                    }

                    actorSprite.flipX = Facing < 0;  // flip the picture to match
                }

                if (testInput ? inputJump : Input.GetKeyDown(KeyCode.Space))  // jump pressed
                {
                    buffer = .13f;  // remember it for 0.13 seconds
                }

                if (testInput ? inputAttack : Input.GetKeyDown(KeyCode.J))  // strike pressed
                {
                    Attack();  // strike
                }

                if (testInput ? inputParry : Input.GetKeyDown(KeyCode.K))  // parry pressed
                {
                    Parry();  // parry
                }

                if (testInput ? inputDash : Input.GetKeyDown(KeyCode.LeftShift))  // dodge pressed
                {
                    Dash();  // dodge
                }

                if (testInput ? inputShot : Input.GetKeyDown(KeyCode.L))  // shot pressed
                {
                    Shoot();  // fire Mira's bolt
                }

                if (testInput ? inputInteract : Input.GetKeyDown(KeyCode.E))  // use pressed
                {
                    Interact();  // use what is nearby
                }
            }

            inputJump = inputAttack = inputParry = inputDash = inputShot = inputInteract = false;  // test buttons only count once
            attackAge += Time.deltaTime;  // time since the strike started
            slash.enabled = attackAge >= .13f && attackAge <= .27f;  // show the slash in the middle of a strike
            if (slash.enabled)  // if it shows
            {
                slash.transform.position = Player.position + new Vector2(attackDirection * 1.05f, 1);  // put it in front of the player
                slash.transform.localScale = new Vector3(1.7f, .15f, 1);  // long and thin
                slash.transform.rotation = Quaternion.Euler(0, 0, attackDirection * (45 - 180 * (attackAge - .13f)));  // swing it down through the strike
                ResolveSword();  // check what the sword hits
            }

            if (Stage == 2 || Stage == 5)  // in a boss stage
            {
                UpdateBoss();  // run the boss
            }

            if (Stage == 1)  // stage 1
            {
                if (Player.position.x >= 26)  // the player reached the end
                {
                    BeginStage(2);  // start stage 2
                }
            }

            if (Stage == 3)  // stage 3 (escape)
            {
                if (StageTime > 5 && Player.position.x > 85.5f)  // the player reached the end of the collapse
                {
                    BeginStage(4);  // start stage 4
                }
                else if (StageTime > 38)  // too slow
                {
                    Kill("The collapsing dream caught Kael.");  // the collapse catches Kael
                }
            }

            if (Stage == 5 && Time.time > stabilityTick)  // stage 5 and the stability timer is up
            {
                Stability -= 6;  // stability drops
                stabilityTick = Time.time + 8;  // next drop in 8 seconds
                if (Stability <= 0)  // no stability left
                {
                    Kill("The engine overwhelmed Kael. Destroy its three conduits.");  // the engine wins
                }
            }

            if (Stage == 6 && StageTime > 45)  // stage 6 taking longer than 45 seconds
            {
                Kill("The last chains sealed again. Break them before the collapse.");  // the chains seal again
            }

            if (Player.position.y < -5)  // fell below the level
            {
                Hurt(30, Vector2.zero);  // a fall costs 30 health (no knockback)
                if (!Dead)  // if still alive
                {
                    Player.position = new Vector2(checkpointX, checkpointY);  // back to the checkpoint
                    Player.velocity = Vector2.zero;  // stand still
                }
            }

            if (Grounded && Mathf.Abs(Player.velocity.x) > 1 && Time.time > stepAt)  // running on the floor and a step is due
            {
                Sound("step");  // footstep sound
                stepAt = Time.time + .3f;  // next step in 0.3 seconds
            }

            string anim = attackAge < .5f ? "attack" : !Grounded ? "airborne" : Mathf.Abs(Player.velocity.x) > .1f ? "run" : "idle";  // pick the animation: attack, airborne, run or idle
            if (anim != actorState)  // if it changed
            {
                actorAnim.Play(anim, 0, 0);  // play it from the start
                actorState = anim;  // remember it
            }

            actorAnim.SetFloat("Speed", Mathf.Abs(Player.velocity.x));  // running speed for the Animator
            actorAnim.SetFloat("Height", Player.velocity.y);  // vertical speed for the Animator
            actorAnim.SetBool("Grounded", Grounded);  // on the floor or not, for the Animator
            actorSprite.color = Time.time < flashUntil ? new Color(1, .3f, .3f) : Parrying ? Color.cyan : Time.time < ImmuneUntil ? new Color(1, 1, 1, .45f + .5f * Mathf.Abs(Mathf.Sin(Time.time * 30))) : Color.white;  // red when hurt, cyan when parrying, blinking while immune, normal otherwise
            bossSprite.color = Time.time < bossFlashUntil ? Color.white : Stage == 5 && EnginesRemaining > 0 ? new Color(.6f, .6f, 1) : new Color(.9f, .85f, .8f);  // boss: white when hit, blue while shielded by engines, normal otherwise
            UpdateObjective();  // write the objective
        }

        // Lab 2: apply movement and grounded checks at the physics timestep.
        void FixedUpdate()  // FixedUpdate runs at a steady rate with the physics
        {
            if (!Interactive)  // if the player cannot act
            {
                Player.velocity = Vector2.zero;  // stop the player
                if (BossBody)  // if there is a boss
                {
                    BossBody.velocity = Vector2.zero;  // stop the boss
                }

                return;  // stop here
            }

            var filter = new ContactFilter2D();  // settings for the ground check
            filter.SetLayerMask(1 << 30);  // only the Level 6 gameplay layer (30)
            filter.useTriggers = false;  // ignore triggers
            bool was = Grounded;  // on the floor last step?
            Grounded = false;  // not on the floor until proven
            int count = PlayerCollider.Cast(Vector2.down, filter, groundHits, .08f);  // test a little below the feet
            for (int i = 0; i < count; i++)  // for every thing found
            {
                if (groundHits[i].normal.y > .65f && Player.velocity.y < .2f && groundHits[i].collider != BossCollider)  // a floor facing up (not the boss) while not rising
                {
                    Grounded = true;  // on the floor
                }
            }

            if (Grounded && !was)  // just landed
            {
                Sound("land");  // landing sound
            }

            if (Grounded)  // on the floor
            {
                coyote = .09f;  // allow a jump for 0.09 seconds after leaving it
            }
            else  // in the air
            {
                coyote = coyote - Time.fixedDeltaTime;  // count that time down
            }

            buffer -= Time.fixedDeltaTime;  // count the jump buffer down
            float speed = Time.time < dashUntil ? Facing * 10 : axis * (attackAge < .35f ? 1.5f : 5.5f);  // dodge speed, slow while striking, or normal running speed
            if (Time.time < knockUntil)  // while being knocked back
            {
                Player.velocity = knock;  // use the knockback speed
            }
            else  // otherwise
            {
                Player.velocity = new Vector2(speed, Player.velocity.y);  // apply the running speed, keeping the vertical speed
            }

            if (buffer > 0 && coyote > 0)  // a jump was pressed recently and jumping is allowed
            {
                Player.velocity = new Vector2(Player.velocity.x, 11.5f);  // jump
                buffer = 0;  // buffer used
                coyote = 0;  // coyote time used
                Grounded = false;  // in the air
                Sound("jump");  // jump sound
            }

            float min = Stage == 1 ? -7 : Stage == 2 ? 43.6f : Stage == 3 ? 73 : 88.5f;  // left limit for this stage
            float max = Stage == 1 ? 33 : Stage == 2 ? 70.5f : Stage == 3 ? 87 : 118;  // right limit for this stage
            if (Player.position.x < min || Player.position.x > max)  // outside the limits
            {
                Player.position = new Vector2(Mathf.Clamp(Player.position.x, min, max), Player.position.y);  // put the player back inside
            }

            if ((Stage == 2 || Stage == 5) && boss.activeInHierarchy)  // in a boss stage with the boss showing
            {
                float desired = BossBody.position.x + bossAxis * Time.fixedDeltaTime;  // where the boss wants to step
                float dx = Player.position.x - BossBody.position.x;  // distance from the boss to the player
                float separation = BossCollider.bounds.extents.x + PlayerCollider.bounds.extents.x + .04f;  // closest the two can be while only touching
                if (Mathf.Abs(dx) < separation + .15f && Mathf.Sign(bossAxis) == Mathf.Sign(dx))  // touching and walking into the player
                {
                    desired = BossBody.position.x;  // stay put instead (the boss never pushes through the player)
                }

                BossBody.MovePosition(new Vector2(Mathf.Clamp(desired, Stage == 2 ? 45 : 90, Stage == 2 ? 69 : 116), 0));  // move the boss, inside the arena
            }
        }

        public void Attack()  // starts a sword strike
        {
            if (!Interactive || Time.time < attackCooldown || Stamina < 14)  // not allowed now, too soon, or too little energy
            {
                return;  // stop here
            }

            Stamina -= 14;  // costs 14 energy
            attackCooldown = Time.time + .58f;  // next strike in 0.58 seconds
            attackAge = 0;  // the strike starts now
            attackDirection = Facing;  // strike in the facing direction
            swingVictims.Clear();  // nothing hit yet
            Sound("strike");  // swing sound
            actorState = null;  // replay the animation
        }

        void ResolveSword()  // checks what the sword hits
        {
            int count = Physics2D.OverlapBoxNonAlloc(Player.position + new Vector2(attackDirection * 1.1f, 1), new Vector2(1.8f, 1.7f), 0, overlaps, 1 << 30);  // everything in the box in front of the player on the gameplay layer
            for (int i = 0; i < count; i++)  // for every thing found
            {
                var target = overlaps[i].GetComponentInParent<DamageTarget>();  // is it a damage target?
                if (target && swingVictims.Add(target))  // a target not hit by this strike yet
                {
                    target.Hit(28);  // damage it
                    MeleeHits++;  // one more hit
                    Impact(overlaps[i].bounds.center, Color.yellow);  // yellow sparks
                }
            }
        }

        public void Parry()  // raises the parry
        {
            if (!Interactive || Time.time < parryCooldown || Stamina < 18)  // not allowed now, too soon, or too little energy
            {
                return;  // stop here
            }

            Stamina -= 18;  // costs 18 energy
            parryUntil = Time.time + .22f;  // the parry lasts 0.22 seconds
            parryCooldown = Time.time + .65f;  // next parry in 0.65 seconds
        }

        public void Dash()  // dodges: a short dash with a moment of immunity
        {
            if (!Interactive || Stamina < 25 || Time.time < dashUntil + .5f)  // not allowed now, too little energy, or too soon
            {
                return;  // stop here
            }

            Stamina -= 25;  // costs 25 energy
            dashUntil = Time.time + .17f;  // the dash lasts 0.17 seconds
            ImmuneUntil = Mathf.Max(ImmuneUntil, dashUntil);  // immune until the dash ends
        }

        public void Shoot()  // fires Mira's bolt
        {
            if (!Interactive || Stage < 4 || Stamina < 25 || Time.time < shotReady)  // not allowed, before stage 4, too little energy, or too soon
            {
                return;  // stop here
            }

            Stamina -= 25;  // costs 25 energy
            shotReady = Time.time + .55f;  // next shot in 0.55 seconds
            SpawnShot(Player.position + new Vector2(Facing * .8f, 1), new Vector2(Facing * 11, 0), true, 0);  // fire a friendly shot forwards
            Sound("strike");  // shot sound
        }

        public void SpawnShot(Vector2 pos, Vector2 velocity, bool friendly, int type)  // creates a magic shot
        {
            var shot = Instantiate(projectilePrefab, pos, Quaternion.identity);  // copy the shot prefab
            shot.gameObject.SetActive(true);  // switch it on
            shot.Init(this, velocity, friendly, type);  // set it up
        }

        public bool TryParry(Vector2 source)  // true if the player parried an attack from "source"
        {
            if (!Parrying || Mathf.Sign(source.x - Player.position.x) != Facing)  // not parrying, or the attack comes from behind
            {
                return false;  // the parry fails
            }

            ParryCount++;  // count the parry
            Stamina = Mathf.Min(100, Stamina + 12);  // a parry gives back 12 energy
            Impact(Player.position + Vector2.up, Color.cyan);  // cyan sparks
            Sound("parry");  // parry sound
            return true;  // the parry worked
        }

        public void Hurt(int damage, Vector2 from)  // hurts the player; "from" is where the hit came from (for the knockback)
        {
            if (!Interactive || Time.time < ImmuneUntil)  // not allowed now, or still immune
            {
                return;  // stop here
            }

            Health = Mathf.Max(0, Health - damage);  // lose the health, never below 0
            DamageEvents++;  // count the hit
            ImmuneUntil = Time.time + .7f;  // immune for 0.7 seconds
            flashUntil = Time.time + .16f;  // flash red for 0.16 seconds
            knock = new Vector2(from.x == 0 ? 0 : Mathf.Sign(Player.position.x - from.x) * 4, 2);  // push the player away from the hit (no push when "from" is zero) and a little up
            knockUntil = Time.time + .16f;  // the push lasts 0.16 seconds
            Sound("impact");  // hit sound
            Impact(Player.position + Vector2.up, Color.red);  // red sparks
            if (Health == 0)  // no health left
            {
                Kill("The dream claims you. Retry from this stage's checkpoint.");  // the player dies
            }
        }

        public void Impact(Vector3 point, Color color)  // shows a hit: sparks, a tiny freeze and a shake
        {
            sparks.transform.position = point;  // move the sparks to the hit
            var main = sparks.main;  // the sparks' main settings
            main.startColor = color;  // set their colour
            sparks.Emit(12);  // emit 12 sparks
            freezeUntil = Time.time + .055f;  // freeze for 0.055 seconds
            shakeUntil = Time.time + .16f;  // shake for 0.16 seconds
        }

        public void BossHit(int amount)  // damages the boss
        {
            if (Stage != 2 && Stage != 5 || BossHealth <= 0)  // not in a boss stage, or the boss is already down
            {
                return;  // stop here
            }

            int damage = Stage == 5 && EnginesRemaining > 0 ? Mathf.Max(1, amount / 5) : BossPhase == 3 ? amount + 12 : amount;  // shielded by engines: a fifth of the damage; stunned after a parry: 12 extra; otherwise normal
            BossHealth = Mathf.Max(0, BossHealth - damage);  // lose the health, never below 0
            bossFlashUntil = Time.time + .12f;  // flash white for 0.12 seconds
            Sound("impact");  // hit sound
            if (BossHealth == 0)  // the boss is down
            {
                BossCollider.enabled = false;  // switch off its collider
                bossAnim.Play("death");  // play the death animation
                if (Stage == 2)  // the first boss fight
                {
                    BeginStage(3);  // start the collapse escape
                    // The dream breaks: play "The Awakening" before the collapse escape begins.
                    cutscenes.Play(CutscenePlayer.Awakening, null);  // play the cutscene
                }
                else  // the final boss fight
                {
                    BeginStage(6);  // start the last stage (break the chains)
                }
            }
        }

        void UpdateBoss()  // runs the boss every frame
        {
            BossTimer -= Time.deltaTime;  // count the boss timer down
            float dx = Player.position.x - BossBody.position.x;  // distance from the boss to the player
            if (BossPhase == 0)  // phase 0: walk
            {
                if (dx >= 0)  // the player is to the right
                {
                    bossFacing = 1;  // face right
                }
                else  // otherwise
                {
                    bossFacing = -1;  // face left
                }

                if (Mathf.Abs(dx) > 2)  // further than 2 units
                {
                    bossAxis = bossFacing * (Stage == 5 ? 2.7f : 2.2f);  // walk towards the player (faster in the final fight)
                }
                else  // otherwise
                {
                    bossAxis = 0;  // stand still
                }

                BossAnimation(bossAxis != 0 ? "walk" : "idle");  // walk or idle animation
                if (BossTimer <= 0)  // time for an attack
                {
                    Pattern = patternCounter++ % 3;  // pick the next of the three attacks in turn
                    BossPhase = 1;  // phase 1: warning
                    if (Pattern == 0)  // the slash
                    {
                        BossTimer = .8f;  // 0.8 seconds of warning
                    }
                    else  // the other attacks
                    {
                        BossTimer = 1.05f;  // 1.05 seconds of warning
                    }

                    bossAxis = 0;  // stand still
                    Sound("warning");  // warning sound
                    BossAnimation("attack", true);  // play the attack animation
                }
            }
            else if (BossPhase == 1)  // phase 1: the warning shows
            {
                bossAxis = 0;  // stand still
                art.warning.enabled = true;  // show the warning mark
                art.warning.color = Pattern == 0 ? new Color(1, .15f, .1f, .7f) : Pattern == 1 ? new Color(1, .7f, .1f, .7f) : new Color(.8f, .2f, 1, .7f);  // red for the slash, orange for the waves, purple for the aimed bolt
                art.warning.transform.position = new Vector3(Pattern == 0 ? BossBody.position.x + bossFacing * 1.1f : Player.position.x, .1f, 0);  // in front of the boss for the slash, under the player otherwise
                art.warning.transform.localScale = new Vector3(Pattern == 0 ? 3 : 2, .12f, 1);  // wide for the slash, narrower otherwise
                if (BossTimer <= 0)  // the warning is over
                {
                    art.warning.enabled = false;  // hide the warning mark
                    BossPhase = 2;  // phase 2: the attack lands
                    if (BossHealth < BossMaximum / 2)  // below half health
                    {
                        BossTimer = .7f;  // recover faster
                    }
                    else  // otherwise
                    {
                        BossTimer = 1.05f;  // normal recovery
                    }

                    if (Pattern == 0)  // the slash
                    {
                        bool hit = PlayerCollider.bounds.Intersects(new Bounds(BossBody.position + new Vector2(bossFacing * 1.2f, 1), new Vector3(3, 2, 1)));  // is the player inside the slash area?
                        if (hit)  // inside
                        {
                            if (TryParry(BossBody.position))  // the player parried it
                            {
                                BossPhase = 3;  // the boss is stunned
                                BossTimer = 1.6f;  // for 1.6 seconds
                            }
                            else  // not parried
                            {
                                Hurt(Stage == 5 ? 26 : 22, BossBody.position);  // hurt the player and knock them away from the boss
                            }
                        }
                    }
                    else if (Pattern == 1)  // the waves
                    {
                        SpawnShot(BossBody.position + new Vector2(-1, .25f), new Vector2(-6, 0), false, 1);  // a wave to the left
                        SpawnShot(BossBody.position + new Vector2(1, .25f), new Vector2(6, 0), false, 1);  // a wave to the right
                        Sound("wave");  // wave sound
                    }
                    else  // the aimed bolt
                    {
                        Vector2 start = BossBody.position + new Vector2(bossFacing, 1.5f);  // the bolt starts above the boss's hand
                        SpawnShot(start, ((Player.position + Vector2.up) - start).normalized * 5, false, 2);  // aim it at the player
                        if (Stage == 5)  // in the final fight
                        {
                            SpawnShot(start, (new Vector2(114, 1) - start).normalized * 4, false, 3);  // a second bolt aimed at Kael in the engine
                        }
                    }
                }
            }
            else  // phase 2 or 3: recovering
            {
                bossAxis = 0;  // stand still
                BossAnimation("idle");  // idle animation
                if (BossTimer <= 0)  // recovery over
                {
                    BossPhase = 0;  // back to walking
                    if (BossHealth < BossMaximum / 2)  // below half health
                    {
                        BossTimer = 1;  // attack again after 1 second
                    }
                    else  // otherwise
                    {
                        BossTimer = 1.5f;  // after 1.5 seconds
                    }
                }
            }

            bossSprite.flipX = bossFacing < 0;  // flip the boss picture to its facing
        }

        void BossAnimation(string next, bool restart = false)  // plays a boss animation if it is not already playing
        {
            if (bossState == next && !restart)  // the same one and no restart asked
            {
                return;  // stop here
            }

            bossState = next;  // remember it
            bossAnim.Play(next, 0, 0);  // play it from the start
        }

        public void Interact()  // uses what is near the player (E)
        {
            if (!Interactive)  // not allowed now
            {
                return;  // stop here
            }

            float x = Player.position.x;  // the player's x position
            if (Stage == 4)  // stage 4 (the two seals)
            {
                if (Mathf.Abs(x - 97) < 1.5f)  // at the first anchor
                {
                    if (!SealOne)  // not taken yet
                    {
                        Sound("seal");  // seal sound
                    }

                    SealOne = true;  // the first seal is taken
                    Inventory.Add("blue-seal");  // add it to the inventory
                    art.anchorOne.color = new Color(.85f, 1, .9f);  // light the anchor up
                }

                if (Mathf.Abs(x - 108) < 1.5f && SealOne && WardHealth == 0)  // at the second anchor, with the first seal and the ward broken
                {
                    if (!SealTwo)  // not taken yet
                    {
                        Sound("seal");  // seal sound
                    }

                    SealTwo = true;  // the second seal is taken
                    Inventory.Add("gold-seal");  // add it to the inventory
                    art.anchorTwo.color = new Color(.85f, 1, .9f);  // light the anchor up
                }

                if (Mathf.Abs(x - 114) < 1.8f && SealOne && SealTwo)  // at the engine with both seals
                {
                    BeginStage(5);  // start the final boss fight
                }
            }
            else if (Stage == 6 && ChainsRemaining == 0 && Mathf.Abs(x - 114) < 1.8f)  // stage 6 with all chains broken, at Kael
            {
                Won = true;  // the level is won
                Player.velocity = Vector2.zero;  // stop the player
                Player.position = new Vector2(112.8f, 0);  // put Mira next to Kael
                slash.enabled = false;  // hide the slash
                Score += 500 + Lives * 100;  // 500 points plus 100 for every life left
                RunState.score = Score;  // save the score
                endingAt = Time.time + 12;  // the ending lasts 12 seconds
                Sound("complete");  // victory sound
                actorAnim.Play("idle", 0, 0);  // idle animation
                actorSprite.color = Color.white;  // normal colour
                art.captive.GetComponent<SpriteRenderer>().color = Color.white;  // Kael in normal colour
                freedKael = art.captive.GetComponent<Animator>();  // Kael's Animator
                if (!freedKael)  // he has none
                {
                    freedKael = art.captive.AddComponent<Animator>();  // add one
                }

                freedKael.runtimeAnimatorController = art.approach.animator.runtimeAnimatorController;  // use Mira's animations for him too
                freedKael.enabled = true;  // switch it on
                freedKael.Play("idle", 0, 0);  // idle animation
                Objective = "MIRA: It is over. Come back with me.";  // Mira's line
                // "The Last Chain" replaces the in-engine walk-out; when it ends, go straight to victory.
                // If the video is missing or cannot play, the 12-second in-engine ending runs as before.
                cutscenes.Play(CutscenePlayer.LastChain, FinishEnding);  // play the cutscene, then finish the ending
            }
        }

        // Ends the rescue sequence now so the next frame loads the victory scene.
        public void FinishEnding()  // ends the rescue now
        {
            if (Won)  // only after winning
            {
                endingAt = Time.time;  // the ending time is now
            }
        }

        void UpdateEnding()  // runs the ending lines and walk-out
        {
            float t = EndingAge;  // time since the ending started
            if (t < 3)  // first 3 seconds
            {
                Objective = "MIRA: It is over. Come back with me.";  // Mira's line
            }
            else  // otherwise
            {
                if (t < 6)  // until 6 seconds
                {
                    Objective = "KAEL: This time, I will remember.";  // Kael's line
                }
                else  // after that
                {
                    Objective = "The engine falls silent. Mira and Kael leave together.";  // the closing line
                }
            }

            if (t >= 6)  // after 6 seconds
            {
                actorSprite.flipX = false;  // Mira faces right
                art.captive.GetComponent<SpriteRenderer>().flipX = false;  // Kael faces right
                actorAnim.Play("run");  // Mira runs
                freedKael.Play("run");  // Kael runs
                Player.position = Vector2.MoveTowards(Player.position, new Vector2(118, 0), 1.2f * Time.deltaTime);  // Mira walks out to the right
                art.captive.transform.position = Vector3.MoveTowards(art.captive.transform.position, new Vector3(116.8f, 0, 0), 1.05f * Time.deltaTime);  // Kael follows
            }
        }

        public void DamageCaptive(int amount)  // damages Kael in the engine (the final fight)
        {
            if (Stage != 5)  // only in the final fight
            {
                return;  // stop here
            }

            Stability = Mathf.Max(0, Stability - amount);  // stability drops
            Sound("impact");  // hit sound
            if (Stability == 0)  // no stability left
            {
                Kill("Kael was lost to the engine. Intercept the violet bolts and destroy the conduits.");  // Kael is lost
            }
        }

        public void Collect(LevelPickup pickup)  // picks up an item
        {
            if (!collected.Add(pickup.id))  // already picked up (Add returns false)
            {
                return;  // stop here
            }

            Score += pickup.value;  // add its points
            Inventory.Add(pickup.id);  // add it to the inventory
            Health = Mathf.Min(MaximumHealth, Health + pickup.healing);  // heal, up to the maximum
            Stamina = Mathf.Min(100, Stamina + pickup.stamina);  // refill energy, up to 100
            Sound("seal");  // pickup sound
            pickup.gameObject.SetActive(false);  // hide the item
        }

        public void Kill(string why)  // the player dies; "why" is the message shown
        {
            if (Dead || Won)  // already dead or the level is won
            {
                return;  // stop here
            }

            Health = 0;  // no health
            Dead = true;  // dead
            Lives--;  // lose a life
            RunState.lives = Lives;  // save the lives
            RunState.score = Score;  // save the score
            Objective = why;  // show why
            Player.velocity = Vector2.zero;  // stop the player
            actorAnim.Play("death");  // death animation
            bossAxis = 0;  // the boss stops
            Sound("collapse");  // death sound
            if (Lives <= 0 && !SuppressSceneChanges)  // no lives left and scene changes are allowed
            {
                SceneManager.LoadScene("FinaleGameOver");  // load the game over screen
            }
        }

        // Restore the saved checkpoint and reset the encounter.
        public void Retry()  // tries again from the checkpoint
        {
            if (Won)  // not after winning
            {
                return;  // stop here
            }

            if (Paused)  // the game is paused
            {
                TogglePause();  // unpause it
            }

            if (!Dead)  // retrying while still alive
            {
                Lives--;  // also costs a life
                RunState.lives = Lives;  // save the lives
            }

            if (Lives <= 0)  // no lives left
            {
                if (!SuppressSceneChanges)  // scene changes are allowed
                {
                    SceneManager.LoadScene("FinaleGameOver");  // load the game over screen
                }

                return;  // stop here
            }

            int previous = Stage;  // the stage to retry
            Vector2 saved = new Vector2(checkpointX, checkpointY);  // the saved checkpoint
            BeginStage(previous);  // start the stage again
            if (previous == 1)  // in stage 1
            {
                checkpointX = saved.x;  // keep the checkpoint x
                checkpointY = saved.y;  // keep the checkpoint y
                Player.position = saved;  // put the player at the checkpoint
            }
        }

        void UpdateObjective()  // writes the objective for the current stage
        {
            if (Dead || Won)  // dead or won
            {
                return;  // stop here (the message stays)
            }

            if (Stage == 1)  // stage 1
            {
                Objective = "Time the traps. Cross the dream approach; awakening signs save your checkpoint.";  // the approach objective
            }
            else  // otherwise
            {
                if (Stage == 2)  // stage 2 (the first boss)
                {
                    if (BossPhase == 1)  // an attack is coming
                    {
                        if (Pattern == 0)  // the slash
                        {
                            Objective = "RED CLEAVE — face Veyr and parry K, or retreat";  // tell the player how to handle it
                        }
                        else  // otherwise
                        {
                            if (Pattern == 1)  // the waves
                            {
                                Objective = "GOLD WAVE — jump over it";  // tell the player how to handle it
                            }
                            else  // the aimed bolt
                            {
                                Objective = "VIOLET BOLT — dodge or parry it back";  // tell the player how to handle it
                            }
                        }
                    }
                    else  // otherwise
                    {
                        if (BossPhase == 3)  // the boss is stunned
                        {
                            Objective = "STAGGERED — strike now!";  // tell the player to strike
                        }
                        else  // otherwise
                        {
                            Objective = "Defeat the Dream Sovereign. Conserve stamina.";  // the normal boss objective
                        }
                    }
                }
                else  // otherwise
                {
                    if (Stage == 3)  // stage 3 (the escape)
                    {
                        if (StageTime < 5)  // first 5 seconds
                        {
                            Objective = "MIRA: Kael, listen. I am alive. The dream was a prison.";  // Mira's line
                        }
                        else  // after that
                        {
                            Objective = "ESCAPE THE COLLAPSE — " + Mathf.CeilToInt(38 - StageTime) + " seconds; reach the rift to the right.";  // the countdown
                        }
                    }
                    else  // otherwise
                    {
                        if (Stage == 4)  // stage 4 (the seals)
                        {
                            if (!SealOne)  // first seal not taken
                            {
                                Objective = "Mira: release the blue seal with E.";  // tell the player to take it
                            }
                            else  // otherwise
                            {
                                if (WardHealth > 0)  // the ward still stands
                                {
                                    Objective = "Break the dream residue with J or L, then reach the gold seal.";  // tell the player to break it
                                }
                                else  // otherwise
                                {
                                    if (!SealTwo)  // second seal not taken
                                    {
                                        Objective = "Release the gold seal with E.";  // tell the player to take it
                                    }
                                    else  // otherwise
                                    {
                                        Objective = "Reach Kael at the engine and press E.";  // go to Kael
                                    }
                                }
                            }
                        }
                        else  // otherwise
                        {
                            if (Stage == 5)  // stage 5 (the final boss)
                            {
                                Objective = "Destroy the " + EnginesRemaining + " engine conduits to remove Veyr's shield. Keep Kael alive (" + Stability + "%).";  // engines left and Kael's stability
                            }
                            else  // stage 6
                            {
                                Objective = "Break " + ChainsRemaining + " last chains, then press E at Kael. " + Mathf.CeilToInt(45 - StageTime) + " seconds.";  // chains left and the countdown
                            }
                        }
                    }
                }
            }
        }

        public void ProjectileHit()  // counts a friendly shot that hit
        {
            ShotsHit++;  // one more hit
        }

        public void SetCheckpoint(Vector2 point)  // saves a checkpoint
        {
            checkpointX = point.x;  // checkpoint x
            checkpointY = point.y;  // checkpoint y
            Health = MaximumHealth;  // a checkpoint restores full health
            Inventory.Add("awakening-mark");  // add the awakening mark to the inventory
            Sound("seal");  // checkpoint sound
        }

        public void DamageWard()  // damages the dream residue (the ward)
        {
            if (Stage != 4 || WardHealth <= 0)  // not in stage 4, or already broken
            {
                return;  // stop here
            }

            WardHealth--;  // one less
            art.ward.enabled = WardHealth > 0;  // hide it when it is broken
            Impact(art.ward.transform.position, Color.magenta);  // magenta sparks
        }

        // Lab 4: follow the player after movement has finished.
        void LateUpdate()  // LateUpdate runs after all Updates
        {
            float x = Stage == 1 ? Mathf.Clamp(Player.position.x, 0, 24) : Stage == 2 ? Mathf.Clamp(Player.position.x, 52, 62) : Stage == 3 ? 80 : Mathf.Clamp(Player.position.x, 97, 110);  // the camera's x: follows the player, inside each stage's limits
            if (!Paused && !testInput)  // not paused and not in a test
            {
                zoom = Mathf.Clamp(zoom - Input.GetAxis("Mouse ScrollWheel") * 2, 4.5f, 6);  // the mouse wheel zooms between 4.5 and 6
            }

            var camera = art.approach.view;  // the camera
            camera.orthographicSize = Mathf.Lerp(camera.orthographicSize, zoom, 8 * Time.unscaledDeltaTime);  // zoom smoothly
            var target = new Vector3(x, 2, -10);  // where the camera should be
            camera.transform.position = Vector3.Lerp(camera.transform.position, target, 1 - Mathf.Exp(-10 * Time.unscaledDeltaTime));  // move there smoothly
            if (!Paused && Time.time < shakeUntil)  // a shake is on
            {
                camera.transform.position += new Vector3(UnityEngine.Random.Range(-.07f, .07f), UnityEngine.Random.Range(-.07f, .07f), 0);  // shake the camera a little
            }

            if (Stage == 1)  // stage 1
            {
                art.approach.backdrop.position = new Vector3(camera.transform.position.x, 2, 5);  // the backdrop follows the camera
            }

            if (Stage >= 4)  // stage 4 and later
            {
                art.realBackground.transform.position = new Vector3(camera.transform.position.x, 2, 5);  // the real-world background follows the camera
            }
        }
    }
}
