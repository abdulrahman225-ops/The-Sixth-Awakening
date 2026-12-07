using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes (MonoBehaviour, AudioSource, Random...)

// Lab 7: one Audio Manager for music and sound effects, kept between scenes.
public class AudioManager : MonoBehaviour  // the Audio Manager script, attached to the Audio Manager object
{
    public AudioSource efxSource;    //plays the sound effects
    public AudioSource musicSource;  //plays the looping background music
    public static AudioManager instance = null;  // a shared link to the one Audio Manager, so any script can reach it with AudioManager.instance
    public float lowPitchRange = .95f;  // lowest random pitch for sound effects
    public float highPitchRange = 1.05f;  // highest random pitch for sound effects

    void Awake()  // Awake runs before Start, as soon as the object is created
    {
        if (instance == null)  // if no Audio Manager exists yet
        {
            instance = this;  // this one becomes the shared Audio Manager
        }
        else if (instance != this)  // if another Audio Manager already exists
        {
            Destroy(gameObject); //only one Audio Manager may exist
            return;  // stop here, this copy is being removed
        }
        DontDestroyOnLoad(gameObject); //keep playing when a new scene loads
    }

    public void PlaySingle(AudioClip clip)  // plays one sound effect at normal pitch
    {
        if (clip == null) return;  // do nothing if no clip was given
        efxSource.pitch = 1f;  // reset the pitch to normal
        efxSource.PlayOneShot(clip);  // play the clip once without cutting off other sounds
    }

    public void RandomizeSfx(params AudioClip[] clips)  // plays one of the given clips at random, with a slightly random pitch
    {
        int randomIndex = Random.Range(0, clips.Length);  // pick a random clip from the list
        float randomPitch = Random.Range(lowPitchRange, highPitchRange);  // pick a random pitch between the low and high values
        if (clips[randomIndex] == null) return;  // do nothing if that clip is missing
        efxSource.pitch = randomPitch;  // apply the random pitch
        efxSource.PlayOneShot(clips[randomIndex]);  // play the chosen clip once
    }

    // Each level has its own music. Nothing changes if the same clip is already playing.
    public void PlayMusic(AudioClip clip)  // starts a music track
    {
        if (clip == null || musicSource.clip == clip && musicSource.isPlaying) return;  // skip if no clip was given or this clip is already playing
        musicSource.clip = clip;  // put the new track in the music source
        musicSource.Play();  // start playing the music
    }

    public void StopMusic()  // stops the background music
    {
        musicSource.Stop();  // stop the music source
    }
}
