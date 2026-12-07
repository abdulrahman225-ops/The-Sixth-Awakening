using System.Collections;
using UnityEngine;

/// <summary>Opens a reusable portcullis prop after the winch or boss is activated.</summary>
public sealed class PrisonGateController : MonoBehaviour
{
    public SpriteRenderer gateRenderer;
    public Sprite[] openingFrames;
    public Collider2D blockingCollider;
    public Level1Audio levelAudio;
    public bool startsOpen;
    public float openingDelay = .35f;
    public float frameDelay = .32f;

    bool opened;

    void Awake()
    {
        if (gateRenderer == null) gateRenderer = GetComponent<SpriteRenderer>();
        if (blockingCollider == null) blockingCollider = GetComponent<Collider2D>();
        opened = startsOpen;
        if (gateRenderer != null && openingFrames != null && openingFrames.Length > 0)
            gateRenderer.sprite = openingFrames[opened ? openingFrames.Length - 1 : 0];
        if (blockingCollider != null) blockingCollider.enabled = !opened && blockingCollider.enabled;
    }

    public void OpenGate(float extraDelay = 0f)
    {
        if (opened) return;
        opened = true;
        StartCoroutine(OpeningSequence(extraDelay));
    }

    IEnumerator OpeningSequence(float extraDelay)
    {
        // Keep a short mechanical pause before the first frame so the gate feels heavy.
        yield return new WaitForSeconds(Mathf.Max(.35f, openingDelay) + Mathf.Max(0f, extraDelay));
        if (levelAudio != null) levelAudio.PlayGateOpen();
        if (openingFrames != null && gateRenderer != null)
        {
            for (int i = 1; i < openingFrames.Length; i++)
            {
                gateRenderer.sprite = openingFrames[i];
                yield return new WaitForSeconds(Mathf.Max(.28f, frameDelay));
            }
        }
        if (blockingCollider != null) blockingCollider.enabled = false;
    }

    public void SetOpenImmediately()
    {
        opened = true;
        if (gateRenderer != null && openingFrames != null && openingFrames.Length > 0)
            gateRenderer.sprite = openingFrames[openingFrames.Length - 1];
        if (blockingCollider != null) blockingCollider.enabled = false;
    }
}
