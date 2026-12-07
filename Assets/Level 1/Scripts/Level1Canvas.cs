using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Level1Canvas : MonoBehaviour
{
    public Text objective;
    public Text message;
    public Text prompt;
    public Text playerHealth;
    public Text bossHealth;
    public Image bossBar;

    public void UpdateHealth(SixthAwakening.HealthComponent health, Image bar, Text label, string name)
    {
        if (health == null) return;
        bar.fillAmount = health.Ratio;
        label.text = name + "  " + health.Current + " / " + health.Maximum;
    }

    string displayedLine;
    Coroutine dialogue;

    public void ShowMessage(string line, bool typeLine)
    {
        if (displayedLine == line) return;

        if (dialogue != null)
        {
            StopCoroutine(dialogue);
            dialogue = null;
        }

        displayedLine = line;
        message.transform.parent.gameObject.SetActive(line.Length > 0);
        if (typeLine)
            dialogue = StartCoroutine(TypeDialogue(line));
        else
            message.text = line;
    }

    IEnumerator TypeDialogue(string line)
    {
        message.text = "";
        var delay = new WaitForSeconds(.025f);
        foreach (char letter in line)
        {
            message.text += letter;
            yield return delay;
        }
        dialogue = null;
    }
}
