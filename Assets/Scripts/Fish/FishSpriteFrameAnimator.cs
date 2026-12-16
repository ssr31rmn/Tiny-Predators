using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FishSpriteFrameAnimator : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] frames;
    [SerializeField, Min(0.1f)] private float framesPerSecond = 8f;

    private int currentFrame;
    private float elapsed;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (frames == null || frames.Length == 0)
        {
            Debug.LogError("FishSpriteFrameAnimator requires at least one sprite frame.", this);
            enabled = false;
            return;
        }

        currentFrame = Random.Range(0, frames.Length);
        spriteRenderer.sprite = frames[currentFrame];
    }

    private void Update()
    {
        if (frames.Length < 2)
        {
            return;
        }

        float frameDuration = 1f / framesPerSecond;
        elapsed += Time.deltaTime;
        if (elapsed < frameDuration)
        {
            return;
        }

        int framesToAdvance = Mathf.FloorToInt(elapsed / frameDuration);
        elapsed %= frameDuration;
        currentFrame = (currentFrame + framesToAdvance) % frames.Length;
        spriteRenderer.sprite = frames[currentFrame];
    }
}
