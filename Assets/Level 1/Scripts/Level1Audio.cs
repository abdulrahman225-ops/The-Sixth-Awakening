using UnityEngine;

public sealed class Level1Audio : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioSource effectsSource;
    public AudioClip prisonAmbience;
    public AudioClip bossMusic;
    public AudioClip chainWarning;
    public AudioClip swordAttack;
    public AudioClip parryClang;
    public AudioClip hitImpact;
    public AudioClip blockedHitAndLanding;
    public AudioClip landing;
    public AudioClip jump;
    public AudioClip levelTransition;
    public AudioClip gateRumble;
    public AudioClip winchCreak;

    public static Level1Audio Instance { get; private set; }

    void Awake()
    {
        Instance = this;
        if (musicSource == null) musicSource = gameObject.AddComponent<AudioSource>();
        if (effectsSource == null) effectsSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        effectsSource.loop = false;
    }

    void Start() { PlayMusic(prisonAmbience); }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void PlayMusic(AudioClip clip)
    {
        if (clip == null || (musicSource.clip == clip && musicSource.isPlaying)) return;
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void BeginBossMusic() { PlayMusic(bossMusic); }
    public void EndBossMusic() { PlayMusic(prisonAmbience); }

    public void PlayChainWarning() { PlayEffect(chainWarning); }
    public void PlaySwordAttack() { PlayEffect(swordAttack); }
    public void PlayParry() { PlayEffect(parryClang); }
    public void PlayImpact() { PlayEffect(hitImpact); }
    public void PlayBlockedHit() { PlayEffect(blockedHitAndLanding); }
    public void PlayLanding() { PlayEffect(landing != null ? landing : blockedHitAndLanding); }
    public void PlayJump() { PlayEffect(jump); }
    public void PlayLevelTransition() { PlayEffect(levelTransition); }
    public void PlayGateOpen() { PlayEffect(gateRumble); }
    public void PlayWinch() { PlayEffect(winchCreak); }

    void PlayEffect(AudioClip clip)
    {
        if (clip != null) effectsSource.PlayOneShot(clip);
    }
}
