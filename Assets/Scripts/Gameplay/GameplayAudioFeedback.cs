using System.Collections;
using UnityEngine;

/// <summary>
/// Provides lightweight procedural SFX and eat burst visual feedback
/// without requiring external audio or particle assets.
/// </summary>
[DisallowMultipleComponent]
public class GameplayAudioFeedback : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private FishInteractionDetector interactionDetector;
    [SerializeField] private PlayerGrowth playerGrowth;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.4f;
    [SerializeField] private bool enableEatBurstVisual = true;

    private AudioSource audioSource;
    private AudioClip eatClip;
    private AudioClip levelUpClip;
    private AudioClip victoryClip;
    private AudioClip gameOverClip;
    private Texture2D burstTexture;
    private Sprite burstSprite;

    private void Awake()
    {
        if (gameManager == null)
        {
            gameManager = GetComponent<GameManager>();
        }

        if (interactionDetector == null)
        {
            interactionDetector = FindAnyObjectByType<FishInteractionDetector>();
        }

        if (playerGrowth == null && interactionDetector != null)
        {
            playerGrowth = interactionDetector.GetComponent<PlayerGrowth>();
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;

        CreateProceduralClips();
        if (enableEatBurstVisual)
        {
            CreateBurstSprite();
        }
    }

    private void OnEnable()
    {
        if (interactionDetector != null)
        {
            interactionDetector.FishConsumed += HandleFishConsumed;
        }

        if (playerGrowth != null)
        {
            playerGrowth.SizeLevelChanged += HandleSizeLevelChanged;
        }

        if (gameManager != null)
        {
            gameManager.GameStateChanged += HandleGameStateChanged;
        }
    }

    private void OnDisable()
    {
        if (interactionDetector != null)
        {
            interactionDetector.FishConsumed -= HandleFishConsumed;
        }

        if (playerGrowth != null)
        {
            playerGrowth.SizeLevelChanged -= HandleSizeLevelChanged;
        }

        if (gameManager != null)
        {
            gameManager.GameStateChanged -= HandleGameStateChanged;
        }
    }

    private void OnDestroy()
    {
        if (eatClip != null) Destroy(eatClip);
        if (levelUpClip != null) Destroy(levelUpClip);
        if (victoryClip != null) Destroy(victoryClip);
        if (gameOverClip != null) Destroy(gameOverClip);
        if (burstSprite != null) Destroy(burstSprite);
        if (burstTexture != null) Destroy(burstTexture);
    }

    private void HandleFishConsumed(Fish fish)
    {
        if (eatClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(eatClip, sfxVolume);
        }

        if (enableEatBurstVisual && fish != null && burstSprite != null)
        {
            StartCoroutine(PlayEatBurstRoutine(fish.transform.position));
        }
    }

    private void HandleSizeLevelChanged(int newSizeLevel)
    {
        if (levelUpClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(levelUpClip, sfxVolume);
        }
    }

    private void HandleGameStateChanged(GameState state)
    {
        if (audioSource == null)
        {
            return;
        }

        if (state == GameState.Victory && victoryClip != null)
        {
            audioSource.PlayOneShot(victoryClip, sfxVolume);
        }
        else if (state == GameState.GameOver && gameOverClip != null)
        {
            audioSource.PlayOneShot(gameOverClip, sfxVolume);
        }
    }

    private IEnumerator PlayEatBurstRoutine(Vector3 position)
    {
        GameObject burstObj = new GameObject("EatBurstFX");
        burstObj.transform.position = position;

        SpriteRenderer renderer = burstObj.AddComponent<SpriteRenderer>();
        renderer.sprite = burstSprite;
        renderer.sortingOrder = 5;

        Color startColor = new Color(0.65f, 0.95f, 1f, 0.85f);
        const float duration = 0.28f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float scale = Mathf.Lerp(0.25f, 0.95f, t);
            burstObj.transform.localScale = new Vector3(scale, scale, 1f);
            renderer.color = new Color(startColor.r, startColor.g, startColor.b, startColor.a * (1f - t));
            yield return null;
        }

        Destroy(burstObj);
    }

    private void CreateProceduralClips()
    {
        eatClip = CreateSweepClip("SFX_Eat", 0.11f, 380f, 680f);
        levelUpClip = CreateTwoToneClip("SFX_LevelUp", 0.22f, 523.25f, 659.25f);
        victoryClip = CreateArpeggioClip("SFX_Victory", 0.42f, 523.25f, 659.25f, 783.99f);
        gameOverClip = CreateSweepClip("SFX_GameOver", 0.34f, 340f, 160f);
    }

    private static AudioClip CreateSweepClip(string clipName, float duration, float startFreq, float endFreq)
    {
        const int sampleRate = 44100;
        int sampleCount = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
        float[] samples = new float[sampleCount];
        float phase = 0f;

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleCount;
            float freq = Mathf.Lerp(startFreq, endFreq, t);
            phase += 2f * Mathf.PI * freq / sampleRate;
            float envelope = Mathf.Sin(t * Mathf.PI);
            samples[i] = Mathf.Sin(phase) * envelope * 0.5f;
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static AudioClip CreateTwoToneClip(string clipName, float duration, float freqA, float freqB)
    {
        const int sampleRate = 44100;
        int sampleCount = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
        float[] samples = new float[sampleCount];
        float phase = 0f;

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleCount;
            float freq = t < 0.45f ? freqA : freqB;
            phase += 2f * Mathf.PI * freq / sampleRate;
            float envelope = 1f - t;
            samples[i] = Mathf.Sin(phase) * envelope * 0.5f;
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static AudioClip CreateArpeggioClip(string clipName, float duration, float f1, float f2, float f3)
    {
        const int sampleRate = 44100;
        int sampleCount = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
        float[] samples = new float[sampleCount];
        float phase = 0f;

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleCount;
            float freq = t < 0.33f ? f1 : (t < 0.66f ? f2 : f3);
            phase += 2f * Mathf.PI * freq / sampleRate;
            float envelope = 1f - (t * 0.8f);
            samples[i] = Mathf.Sin(phase) * envelope * 0.5f;
        }

        AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private void CreateBurstSprite()
    {
        const int size = 32;
        burstTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        burstTexture.wrapMode = TextureWrapMode.Clamp;

        float center = (size - 1) * 0.5f;
        float radius = size * 0.46f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float norm = Mathf.Sqrt(dx * dx + dy * dy) / radius;
                float alpha = 0f;

                if (norm >= 0.45f && norm <= 1f)
                {
                    alpha = Mathf.Sin(((norm - 0.45f) / 0.55f) * Mathf.PI);
                }

                burstTexture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        burstTexture.Apply();
        burstSprite = Sprite.Create(
            burstTexture,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f),
            size);
    }
}
