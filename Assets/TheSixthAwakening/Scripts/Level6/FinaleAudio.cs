using UnityEngine;  // gives access to Unity's classes

namespace SixthAwakening.LevelSix  // groups the Level 6 layout helpers
{
    [DefaultExecutionOrder(100)]  // runs after the other scripts each frame
    public sealed class FinaleAudio : MonoBehaviour  // plays Level 6 sounds by watching what changed in FinaleSequence
    {
        public FinaleSequence flow;  // link to the Level 6 sequence
        public AudioClip step;  // footstep sound
        public AudioClip jump;  // jump sound
        public AudioClip land;  // landing sound
        public AudioClip strike;  // sword swing sound
        public AudioClip parry;  // parry sound
        public AudioClip impact;  // hit sound
        public AudioClip warning;  // attack warning sound
        public AudioClip wave;  // shockwave sound
        public AudioClip collapse;  // collapse sound
        public AudioClip seal;  // seal sound
        public AudioClip complete;  // stage complete sound
        public AudioClip ambience;  // background loop
        [Range(0, 1)]  // slider from 0 to 1 in the Inspector
        public float effectsVolume = .65f;  // volume of sound effects
        [Range(0, 1)]  // slider from 0 to 1 in the Inspector
        public float ambienceVolume = .12f;  // volume of the background loop
        private AudioSource effects;  // plays sound effects
        private AudioSource bed;  // plays the background loop
        private int stage;  // stage heard last frame
        private int lastHP;  // health heard last frame
        private int lastHits;  // hits heard last frame
        private int lastParries;  // parries heard last frame
        private int lastPhase;  // boss phase heard last frame
        private int lastWard;  // ward health heard last frame
        private bool grounded;  // on the floor last frame?
        private bool one;  // first anchor heard as reached
        private bool two;  // second anchor heard as reached
        private bool finished;  // stage 4 heard as complete
        private float nextStep;  // earliest time for the next footstep
        private Rigidbody2D body;  // Kael's physics body
        public int Played { get; private set; }  // how many sounds were played (used by the tests)
        public float AudioPeak { get; private set; }  // loudest sample heard (used by the tests)

        private readonly float[] samples = new float[256];  // reusable list of audio samples
        void Start()  // Start runs once when the scene begins
        {
            effects = gameObject.AddComponent<AudioSource>();  // add a sound effect player
            effects.playOnAwake = false;  // do not play anything at the start
            effects.spatialBlend = 0;  // 2D sound
            effects.volume = 1;  // full volume (each clip sets its own)
            bed = gameObject.AddComponent<AudioSource>();  // add a background player
            bed.playOnAwake = false;  // do not play at the start
            bed.spatialBlend = 0;  // 2D sound
            bed.loop = true;  // loop it
            bed.volume = ambienceVolume;  // its volume
            bed.clip = ambience;  // the background loop
            bed.Play();  // start it
            body = flow.approach.GetComponent<Rigidbody2D>();  // find Kael's body
            stage = flow.Stage;  // starting stage
            lastHP = flow.approach.health.Current;  // starting health
            lastWard = flow.WardHealth;  // starting ward health
        }

        public void Play(AudioClip clip)  // plays a sound effect
        {
            if (!clip || !effects)  // no clip or no player
            {
                return;  // stop here
            }

            effects.PlayOneShot(clip, effectsVolume);  // play it at the effects volume
            Played++;  // count it
        }

        void Update()  // Update runs once every frame
        {
            bed.GetOutputData(samples, 0);  // read the background sound
            foreach (float sample in samples)  // for every sample
            {
                AudioPeak = Mathf.Max(AudioPeak, Mathf.Abs(sample));  // keep the loudest
            }

            bool onGround = flow.Stage == 1 ? flow.approach.Grounded : flow.Grounded;  // on the floor? (stage 1 uses DreamApproach's check)
            if (onGround && !grounded && body.velocity.y <= .1f)  // just landed
            {
                Play(land);  // landing sound
            }

            if (!onGround && grounded && body.velocity.y > 1)  // just left the floor going up
            {
                Play(jump);  // jump sound
            }

            if (onGround && Mathf.Abs(body.velocity.x) > 1 && Time.time > nextStep)  // running on the floor and a step is due
            {
                Play(step);  // footstep sound
                nextStep = Time.time + .29f;  // next step in 0.29 seconds
            }

            grounded = onGround;  // remember for next frame
            int hp = flow.approach.health.Current;  // health now
            if (hp < lastHP)  // health went down
            {
                Play(impact);  // hit sound
            }

            lastHP = hp;  // remember it
            if (flow.Hits > lastHits)  // a new sword hit
            {
                Play(impact);  // hit sound
            }

            lastHits = flow.Hits;  // remember it
            if (flow.Parries > lastParries)  // a new parry
            {
                Play(parry);  // parry sound
            }

            lastParries = flow.Parries;  // remember it
            if (flow.Stage == 2 && flow.BossPhase != lastPhase)  // the boss phase changed in stage 2
            {
                if (flow.BossPhase == 1)  // warning phase
                {
                    Play(warning);  // warning sound
                }

                if (flow.BossPhase == 2 && flow.Shockwave)  // shockwave attack
                {
                    Play(wave);  // shockwave sound
                }
            }

            lastPhase = flow.BossPhase;  // remember it
            if (flow.WardHealth < lastWard)  // the ward was damaged
            {
                Play(impact);  // hit sound
            }

            lastWard = flow.WardHealth;  // remember it
            if ((flow.AnchorOne && !one) || (flow.AnchorTwo && !two))  // an anchor was just reached
            {
                Play(seal);  // seal sound
            }

            one = flow.AnchorOne;  // remember the first anchor
            two = flow.AnchorTwo;  // remember the second anchor
            if (flow.StageFourComplete && !finished)  // stage 4 was just completed
            {
                Play(complete);  // complete sound
            }

            finished = flow.StageFourComplete;  // remember it
            if (flow.Stage != stage)  // the stage changed
            {
                Play(flow.Stage == 3 ? collapse : seal);  // collapse sound for stage 3, seal sound otherwise
                stage = flow.Stage;  // remember it
            }
        }
    }
}
