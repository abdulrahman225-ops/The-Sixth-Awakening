using UnityEngine;

/// <summary>Plays the small frame sequences used by Level 1 environment props.</summary>
public sealed class Level1AnimatedSprite : MonoBehaviour
{
    public Sprite[] frames;
    public float framesPerSecond = 6f;
    public bool loop = true;

    SpriteRenderer spriteRenderer;
    int lastFrame = -1;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        ApplyFrame(0);
    }

    void Update()
    {
        if (frames == null || frames.Length == 0) return;
        int frame = Mathf.FloorToInt(Time.time * Mathf.Max(.01f, framesPerSecond));
        if (loop) frame %= frames.Length;
        else frame = Mathf.Min(frame, frames.Length - 1);
        ApplyFrame(frame);
    }

    void ApplyFrame(int index)
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null || frames == null || frames.Length == 0) return;
        index = Mathf.Clamp(index, 0, frames.Length - 1);
        if (lastFrame == index) return;
        lastFrame = index;
        spriteRenderer.sprite = frames[index];
    }
}
