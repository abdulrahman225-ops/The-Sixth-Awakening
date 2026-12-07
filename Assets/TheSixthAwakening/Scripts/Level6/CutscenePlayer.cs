using System;  // gives access to basic C# types (Action, Math, Exception)
using UnityEngine;  // gives access to Unity's classes
using UnityEngine.UI;  // gives access to UI classes (Image, Text, Button)
using UnityEngine.Video;  // lets the script play videos (VideoPlayer)

namespace SixthAwakening.Finale  // groups the Level 6 scripts
{
    // Plays the Level 6 video cutscenes full screen over the game.
    // FinalLevel adds this component to itself at runtime, so the scene file is not changed.
    // Videos live in Resources/Cutscenes. While a video plays, gameplay is frozen
    // (Time.timeScale = 0, game audio paused) and Space, Enter or Escape skips it after one second.
    public sealed class CutscenePlayer : MonoBehaviour  // plays the Level 6 video cutscenes
    {
        public const string Awakening = "level6-awakening";  // file name of the awakening video
        public const string LastChain = "level6-last-chain";  // file name of the last chain video

        public FinalLevel level;  // link to the Level 6 manager
        public bool Playing { get; private set; }  // true while a video plays
        public string Current { get; private set; }  // name of the video playing
        public VideoPlayer Video { get { return player; } }  // the Video Player (read by the tests)
        public AudioSource Sound { get { return audioSource; } }  // the video's sound player (read by the tests)

        private VideoPlayer player;  // the Video Player
        private AudioSource audioSource;  // plays the video's sound
        private GameObject canvasObject;  // the full-screen canvas
        private RawImage image;  // the picture that shows the video
        private RenderTexture texture;  // the texture the video draws into
        private Action done;  // what to run when the video ends
        private float started;  // when the video started
        private float savedTimeScale;  // time speed before the video
        private bool savedListenerPause;  // sound pause state before the video

        // Returns false (and does nothing) when the clip is missing or automated tests are driving the level.
        public bool Play(string clipName, Action onDone)  // starts a video; true if it started
        {
            if (Playing || !level || level.testInput)  // already playing, no level, or a test is running
            {
                return false;  // not started
            }

            var clip = Resources.Load<VideoClip>("Cutscenes/" + clipName);  // load the video from Resources/Cutscenes
            if (!clip)  // if it is missing
            {
                Debug.LogWarning("Cutscene video not found: Resources/Cutscenes/" + clipName);  // warn in the Console
                return false;  // not started
            }

            Build();  // make the canvas and players if needed
            done = onDone;  // remember what to run at the end
            Current = clipName;  // remember the video's name
            Playing = true;  // playing now
            level.CutscenePlaying = true;  // tell the level a cutscene is on
            started = Time.unscaledTime;  // remember the start time
            savedTimeScale = Time.timeScale;  // remember the time speed
            Time.timeScale = 0;  // freeze the game
            savedListenerPause = AudioListener.pause;  // remember the sound pause state
            AudioListener.pause = true;  // pause the game's sounds

            texture = new RenderTexture((int)clip.width, (int)clip.height, 0);  // a texture the size of the video
            var active = RenderTexture.active;  // remember the active texture
            RenderTexture.active = texture;  // draw into the new texture
            GL.Clear(true, true, Color.black);  // clear it to black
            RenderTexture.active = active;  // put the active texture back
            player.targetTexture = texture;  // the video draws into the texture
            image.texture = texture;  // the picture shows the texture
            image.GetComponent<AspectRatioFitter>().aspectRatio = clip.width / (float)Mathf.Max(1, clip.height);  // keep the video's shape
            player.clip = clip;  // use the loaded video
            canvasObject.SetActive(true);  // show the canvas
            player.Play();  // start playing
            return true;  // started
        }

        public void Skip()  // skips the video
        {
            Finish();  // end it now
        }

        void Build()  // makes the canvas and players once
        {
            if (player)  // already made
            {
                return;  // stop here
            }

            canvasObject = new GameObject("Cutscene canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));  // a new canvas object
            canvasObject.transform.SetParent(transform, false);  // keep it under this object
            var canvas = canvasObject.GetComponent<Canvas>();  // its Canvas
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;  // drawn over the whole screen
            canvas.sortingOrder = 5000;  // drawn above everything else

            var black = new GameObject("Black", typeof(RectTransform), typeof(Image));  // a black background
            black.transform.SetParent(canvasObject.transform, false);  // put it on the canvas
            Stretch(black.GetComponent<RectTransform>());  // fill the screen
            black.GetComponent<Image>().color = Color.black;  // black

            var video = new GameObject("Video", typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter));  // the picture that shows the video
            video.transform.SetParent(canvasObject.transform, false);  // put it on the canvas
            Stretch(video.GetComponent<RectTransform>());  // fill the screen
            image = video.GetComponent<RawImage>();  // find its RawImage
            image.raycastTarget = false;  // clicks pass through
            var fit = video.GetComponent<AspectRatioFitter>();  // keeps the video's shape
            fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;  // fit inside the screen
            fit.aspectRatio = 16f / 9f;  // 16:9 until a video sets its own

            var hint = new GameObject("Skip hint", typeof(RectTransform), typeof(Text));  // the skip hint text
            hint.transform.SetParent(canvasObject.transform, false);  // put it on the canvas
            var rt = hint.GetComponent<RectTransform>();  // its rectangle
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1, 0);  // anchored to the bottom right
            rt.anchoredPosition = new Vector2(-24, 18);  // a little in from the corner
            rt.sizeDelta = new Vector2(320, 30);  // its size
            var text = hint.GetComponent<Text>();  // its Text
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");  // Arial font
            text.fontSize = 16;  // text size
            text.alignment = TextAnchor.LowerRight;  // aligned bottom right
            text.color = new Color(1, 1, 1, .55f);  // faint white
            text.text = "SPACE  ·  SKIP";  // the hint
            text.raycastTarget = false;  // clicks pass through
            canvasObject.SetActive(false);  // hidden until a video plays

            audioSource = gameObject.AddComponent<AudioSource>();  // add a sound player
            audioSource.playOnAwake = false;  // do not play at the start
            audioSource.spatialBlend = 0;  // 2D sound
            audioSource.ignoreListenerPause = true;  // keeps playing while game sounds are paused

            player = gameObject.AddComponent<VideoPlayer>();  // add a Video Player
            player.playOnAwake = false;  // do not play at the start
            player.isLooping = false;  // play once
            player.skipOnDrop = true;  // skip frames if the computer is slow
            player.renderMode = VideoRenderMode.RenderTexture;  // draw into a texture
            // Freerun plays at real-time speed, so the video keeps going while Time.timeScale is 0.
            player.timeReference = VideoTimeReference.Freerun;  // play at real time
            player.audioOutputMode = VideoAudioOutputMode.AudioSource;  // send the sound to an AudioSource
            player.controlledAudioTrackCount = 1;  // one sound track
            player.EnableAudioTrack(0, true);  // switch it on
            player.SetTargetAudioSource(0, audioSource);  // use our sound player
            player.loopPointReached += vp => Finish();  // when the video ends, finish
            player.errorReceived += (vp, message) => { Debug.LogWarning("Cutscene video error: " + message); Finish(); };  // if the video fails, warn and finish
        }

        static void Stretch(RectTransform rt)  // makes a rectangle fill its parent
        {
            rt.anchorMin = Vector2.zero;  // bottom-left corner
            rt.anchorMax = Vector2.one;  // top-right corner
            rt.offsetMin = rt.offsetMax = Vector2.zero;  // no gaps
        }

        void Update()  // Update runs once every frame
        {
            if (!Playing)  // if no video plays
            {
                return;  // stop here
            }

            float age = Time.unscaledTime - started;  // seconds since the video started
            if (age > 1f && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape)))  // after one second, Space, Enter or Escape skips it
            {
                Finish();  // end it
                return;  // stop here
            }

            // Safety net: never leave the game frozen if the video fails to start.
            if (age > 6f && !player.isPlaying && !player.isPaused)  // 6 seconds passed and the video is not playing
            {
                Finish();  // end it
            }
        }

        void Finish()  // ends the video and gives control back
        {
            if (!Playing)  // not playing
            {
                return;  // stop here
            }

            Playing = false;  // not playing now
            player.Stop();  // stop the video
            canvasObject.SetActive(false);  // hide the canvas
            if (texture)  // if there is a texture
            {
                player.targetTexture = null;  // stop drawing into it
                texture.Release();  // free its memory
                Destroy(texture);  // remove it
                texture = null;  // forget it
            }

            Time.timeScale = savedTimeScale;  // time speed as before
            AudioListener.pause = savedListenerPause;  // sound pause as before
            if (level)  // if there is a level
            {
                level.CutscenePlaying = false;  // the cutscene is over
            }

            var callback = done;  // what to run now
            done = null;  // forget it
            if (callback != null)  // if there is something to run
            {
                callback();  // run it
            }
        }

        void OnDisable()  // runs when the object is switched off
        {
            if (Playing)  // if a video is still playing
            {
                Finish();  // end it
            }
        }
    }
}
