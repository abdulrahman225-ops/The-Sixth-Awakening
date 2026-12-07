using UnityEngine;  // gives access to Unity's classes
using UnityEngine.UI;  // gives access to UI classes (Image, Text, Button)

namespace SixthAwakening.Finale  // groups the Level 6 scripts
{
    public sealed class MiraMessagePanel : MonoBehaviour  // Mira's parchment message at the top of the screen in Level 6
    {
        public FinalLevel level;  // link to the Level 6 manager
        public GameObject panel;  // the parchment panel
        public Text speaker;  // the speaker line
        public Text message;  // the message line
        public Image parchment;  // the parchment picture
        private int lastStage = -1;  // the stage the message was last set for
        private float until;  // when the message hides
        private bool firstSeal;  // true once the first seal message was shown
        private CanvasGroup fade;  // fades the panel
        public void Layout()  // sets the panel's size and position
        {
            if (!panel)  // if there is no panel
            {
                return;  // stop here
            }

            var rt = panel.GetComponent<RectTransform>();  // the panel's rectangle
            rt.anchorMin = rt.anchorMax = new Vector2(.5f, 1);  // anchored to the top centre
            rt.pivot = new Vector2(.5f, 1);  // its pivot at the top centre
            rt.anchoredPosition = new Vector2(0, -12);  // 12 pixels below the top
            rt.sizeDelta = new Vector2(480, 112);  // 480 wide, 112 high
            speaker.rectTransform.sizeDelta = new Vector2(368, 22);  // speaker line size
            speaker.rectTransform.anchoredPosition = new Vector2(0, -27);  // speaker line position
            speaker.fontSize = 13;  // speaker text size
            message.rectTransform.sizeDelta = new Vector2(368, 42);  // message size
            message.rectTransform.anchoredPosition = new Vector2(0, -49);  // message position
            message.fontSize = 17;  // message text size
            message.horizontalOverflow = HorizontalWrapMode.Wrap;  // long messages wrap onto a new line
            parchment.preserveAspect = false;  // stretch the parchment to fit
            parchment.raycastTarget = false;  // clicks pass through it
            fade = panel.GetComponent<CanvasGroup>();  // find the fader
            if (!fade)  // if there is none
            {
                fade = panel.AddComponent<CanvasGroup>();  // add one
            }

            fade.blocksRaycasts = false;  // clicks pass through
            fade.interactable = false;  // not clickable
        }

        void Start()  // Start runs once when the scene begins
        {
            Layout();  // set up the panel
        }

        void Update()  // Update runs once every frame
        {
            if (!level || !panel)  // no level or no panel
            {
                return;  // stop here
            }

            if (level.Stage != lastStage)  // a new stage started
            {
                lastStage = level.Stage;  // remember it
                firstSeal = false;  // first seal not shown yet
                until = level.StageTime + 5;  // show the message for 5 seconds
            }

            if (level.Stage == 4 && level.SealOne && !firstSeal)  // stage 4, the first seal broke, and its message was not shown yet
            {
                firstSeal = true;  // shown now
                until = level.StageTime + 4;  // show it for 4 seconds
            }

            if (Input.GetKeyDown(KeyCode.Tab))  // Tab pressed
            {
                until = 0;  // hide the message
            }

            bool combatWarning = (level.Stage == 2 || level.Stage == 5) && level.BossPhase == 1;  // true while a boss is warning of an attack
            bool show = !level.Dead && !level.Paused && !level.InventoryOpen && !combatWarning && (level.StageTime < until || level.Won);  // show only when nothing else needs the screen, while its time lasts or after winning
            panel.SetActive(show);  // show or hide the panel
            if (!show)  // if hidden
            {
                return;  // stop here
            }

            if (fade)  // if there is a fader
            {
                fade.alpha = level.Won ? 1 : Mathf.Clamp01((until - level.StageTime) * 2);  // fade out in the last half second
            }

            speaker.text = "MIRA  ·  TAB TO DISMISS";  // speaker line
            message.text = level.Won ? "It is over. Come back with me." : level.Stage == 1 ? "Follow the awakening marks, Kael. I am still here." : level.Stage == 2 ? "Watch his hands. Let the strike pass, then move." : level.Stage == 3 ? "I am alive, Kael. The dream was a prison." : level.Stage == 4 ? (firstSeal ? "Break the residue, then reach the gold seal." : "Hold on. I will break the engine and bring you home.") : level.Stage == 5 ? "Break the conduits. Jump past him to reach them." : "Only the last chains remain. Stay with me.";  // Mira's line for this stage
        }
    }
}
