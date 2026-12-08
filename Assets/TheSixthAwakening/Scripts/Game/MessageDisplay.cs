using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes
using UnityEngine.UI;  // gives access to UI classes (Image, Text, Button)

// Shows a short line on the parchment scroll at the top of the screen, like Mira's messages in Level 6.
// Any script can call MessageDisplay.Show("MIRA", "text", seconds).
public class MessageDisplay : MonoBehaviour  // the message display script, on the HUD canvas
{
    public GameObject panel;      //the parchment scroll
    public Text speakerText;  // the speaker's name
    public Text messageText;  // the message itself

    public static MessageDisplay instance;  // a shared link so Show can be called from any script
    public static bool blockingInput = false;   //true while a story moment holds the player still

    private float hideTime;  // when the message should disappear

    void Awake()  // Awake runs before Start
    {
        instance = this;  // this is the shared message display
        blockingInput = false;  // nothing blocks the player at the start
        panel.SetActive(false);  // hide the scroll
    }

    public static void Show(string speaker, string message, float seconds)  // shows a message for some seconds (call it from any script)
    {
        if (instance == null) return;  // do nothing if there is no message display in the scene
        instance.panel.SetActive(true);  // show the scroll
        instance.speakerText.text = speaker;  // write the speaker's name
        instance.messageText.text = message;  // write the message
        instance.hideTime = Time.time + seconds;  // hide it after the given seconds
    }

    public static bool IsShowing()  // true while a message is on the scroll (bosses wait for the player to read it)
    {
        return instance != null && instance.panel.activeSelf;  // there is a scroll and it is showing
    }

    void Update()  // Update runs once every frame
    {
        if (panel.activeSelf && Time.time > hideTime)  // the scroll is showing and its time is up
        {
            panel.SetActive(false);  // hide it
        }
    }
}
