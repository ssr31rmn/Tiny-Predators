using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerGrowthSpriteAnimator : MonoBehaviour
{
    [SerializeField] private PlayerGrowth playerGrowth;
    [SerializeField] private FishInteractionDetector interactionDetector;
    [SerializeField] private PlayerController player;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;
    [SerializeField, Min(0.1f)] private float framesPerSecond = 8f;
    [SerializeField, Min(0.01f)] private float eatFrameDuration = 0.25f;
    [SerializeField] private Sprite[] level2Frames;
    [SerializeField] private Sprite[] level3Frames;
    [SerializeField] private Sprite[] level4Frames;
    [SerializeField] private Sprite[] level5Frames;

    private Sprite[] activeFrames;
    private int activeLevel = 1;
    private int currentSwimFrame;
    private float elapsed;
    private float eatFrameEndTime;
    private bool isEating;

    private void Awake()
    {
        playerGrowth = playerGrowth != null
            ? playerGrowth
            : GetComponentInParent<PlayerGrowth>();
        interactionDetector = interactionDetector != null
            ? interactionDetector
            : GetComponentInParent<FishInteractionDetector>();
        player = player != null
            ? player
            : GetComponentInParent<PlayerController>();
        spriteRenderer = spriteRenderer != null
            ? spriteRenderer
            : GetComponent<SpriteRenderer>();
        animator = animator != null
            ? animator
            : GetComponent<Animator>();

        if (playerGrowth == null || interactionDetector == null || player == null)
        {
            Debug.LogError("PlayerGrowthSpriteAnimator requires PlayerGrowth, FishInteractionDetector, and PlayerController on its parent.", this);
            enabled = false;
            return;
        }

        if (!AreFramesValid(level2Frames, 2)
            || !AreFramesValid(level3Frames, 3)
            || !AreFramesValid(level4Frames, 4)
            || !AreFramesValid(level5Frames, 5))
        {
            enabled = false;
            return;
        }

        SetGrowthLevel(player.SizeLevel);
    }

    private void OnEnable()
    {
        if (playerGrowth != null)
        {
            playerGrowth.SizeLevelChanged += SetGrowthLevel;
        }

        if (interactionDetector != null)
        {
            interactionDetector.FishConsumed += HandleFishConsumed;
        }
    }

    private void OnDisable()
    {
        if (playerGrowth != null)
        {
            playerGrowth.SizeLevelChanged -= SetGrowthLevel;
        }

        if (interactionDetector != null)
        {
            interactionDetector.FishConsumed -= HandleFishConsumed;
        }
    }

    private void Update()
    {
        if (activeFrames == null || Time.timeScale <= 0f)
        {
            return;
        }

        if (isEating)
        {
            if (Time.time < eatFrameEndTime)
            {
                return;
            }

            isEating = false;
            currentSwimFrame = 0;
            elapsed = 0f;
            spriteRenderer.sprite = activeFrames[currentSwimFrame];
            return;
        }

        float frameDuration = 1f / framesPerSecond;
        elapsed += Time.deltaTime;
        if (elapsed < frameDuration)
        {
            return;
        }

        int swimFrameCount = activeFrames.Length - 1;
        int framesToAdvance = Mathf.FloorToInt(elapsed / frameDuration);
        elapsed %= frameDuration;
        currentSwimFrame = (currentSwimFrame + framesToAdvance) % swimFrameCount;
        spriteRenderer.sprite = activeFrames[currentSwimFrame];
    }

    private bool AreFramesValid(Sprite[] frames, int sizeLevel)
    {
        if (frames == null || frames.Length < 2)
        {
            Debug.LogError($"PlayerGrowthSpriteAnimator needs swim and eat frames for size level {sizeLevel}.", this);
            return false;
        }

        for (int i = 0; i < frames.Length; i++)
        {
            if (frames[i] == null)
            {
                Debug.LogError($"PlayerGrowthSpriteAnimator has a missing frame at index {i} for size level {sizeLevel}.", this);
                return false;
            }
        }

        return true;
    }

    private void SetGrowthLevel(int sizeLevel)
    {
        if (sizeLevel == 1)
        {
            activeLevel = 1;
            activeFrames = null;
            return;
        }

        Sprite[] frames = sizeLevel == 2 ? level2Frames
            : sizeLevel == 3 ? level3Frames
            : sizeLevel == 4 ? level4Frames
            : sizeLevel == 5 ? level5Frames
            : null;
        if (frames == null)
        {
            Debug.LogError($"PlayerGrowthSpriteAnimator does not support size level {sizeLevel}.", this);
            return;
        }

        activeLevel = sizeLevel;
        activeFrames = frames;
        currentSwimFrame = 0;
        elapsed = 0f;
        isEating = false;
        if (animator != null)
        {
            animator.enabled = false;
        }

        spriteRenderer.sprite = activeFrames[currentSwimFrame];
    }

    private void HandleFishConsumed(Fish fish)
    {
        if (activeLevel == 1 || activeFrames == null)
        {
            return;
        }

        isEating = true;
        eatFrameEndTime = Time.time + eatFrameDuration;
        spriteRenderer.sprite = activeFrames[activeFrames.Length - 1];
    }
}
