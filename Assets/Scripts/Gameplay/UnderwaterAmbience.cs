using UnityEngine;

/// <summary>
/// Spawns non-colliding ambient rising bubbles behind gameplay fish and player.
/// </summary>
public class UnderwaterAmbience : MonoBehaviour
{
    [SerializeField, Min(0)] private int bubbleCount = 18;
    [SerializeField] private Vector2 areaMinimum = new Vector2(-8.5f, -5.2f);
    [SerializeField] private Vector2 areaMaximum = new Vector2(8.5f, 5.2f);
    [SerializeField, Min(0.1f)] private float minRiseSpeed = 0.4f;
    [SerializeField, Min(0.1f)] private float maxRiseSpeed = 1.1f;
    [SerializeField, Min(0.05f)] private float minBubbleScale = 0.08f;
    [SerializeField, Min(0.05f)] private float maxBubbleScale = 0.22f;
    [SerializeField] private int sortingOrder = -50;
    [SerializeField] private Color bubbleColor = new Color(0.78f, 0.94f, 1f, 0.28f);

    private struct BubbleData
    {
        public Transform Transform;
        public float Speed;
        public float SwayAmplitude;
        public float SwayFrequency;
        public float Phase;
        public float BaseX;
    }

    private BubbleData[] bubbles;
    private Texture2D bubbleTexture;
    private Sprite bubbleSprite;

    private void Awake()
    {
        CreateBubbleSprite();
        CreateBubbles();
    }

    private void Update()
    {
        if (bubbles == null || Time.timeScale <= 0f)
        {
            return;
        }

        float deltaTime = Time.deltaTime;
        float time = Time.time;

        for (int i = 0; i < bubbles.Length; i++)
        {
            BubbleData bubble = bubbles[i];
            if (bubble.Transform == null)
            {
                continue;
            }

            Vector3 pos = bubble.Transform.position;
            pos.y += bubble.Speed * deltaTime;
            pos.x = bubble.BaseX + Mathf.Sin(time * bubble.SwayFrequency + bubble.Phase) * bubble.SwayAmplitude;

            if (pos.y > areaMaximum.y)
            {
                pos.y = areaMinimum.y;
                bubble.BaseX = Random.Range(areaMinimum.x, areaMaximum.x);
                pos.x = bubble.BaseX;
                bubbles[i] = bubble;
            }

            bubble.Transform.position = pos;
        }
    }

    private void OnDestroy()
    {
        if (bubbleSprite != null)
        {
            Destroy(bubbleSprite);
        }

        if (bubbleTexture != null)
        {
            Destroy(bubbleTexture);
        }
    }

    private void CreateBubbleSprite()
    {
        const int size = 32;
        bubbleTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        bubbleTexture.wrapMode = TextureWrapMode.Clamp;

        float center = (size - 1) * 0.5f;
        float radius = size * 0.45f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float normalized = dist / radius;

                float alpha = 0f;
                if (normalized <= 1f)
                {
                    float rim = Mathf.SmoothStep(0.35f, 0.95f, normalized);
                    float edgeFade = 1f - Mathf.SmoothStep(0.88f, 1f, normalized);
                    alpha = (0.25f + 0.75f * rim) * edgeFade;
                }

                bubbleTexture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        bubbleTexture.Apply();
        bubbleSprite = Sprite.Create(
            bubbleTexture,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f),
            size);
    }

    private void CreateBubbles()
    {
        bubbles = new BubbleData[bubbleCount];

        for (int i = 0; i < bubbleCount; i++)
        {
            GameObject bubbleObj = new GameObject($"AmbientBubble_{i}");
            bubbleObj.transform.SetParent(transform, false);

            float x = Random.Range(areaMinimum.x, areaMaximum.x);
            float y = Random.Range(areaMinimum.y, areaMaximum.y);
            bubbleObj.transform.position = new Vector3(x, y, 0f);

            float scale = Random.Range(minBubbleScale, maxBubbleScale);
            bubbleObj.transform.localScale = new Vector3(scale, scale, 1f);

            SpriteRenderer renderer = bubbleObj.AddComponent<SpriteRenderer>();
            renderer.sprite = bubbleSprite;
            renderer.color = bubbleColor;
            renderer.sortingOrder = sortingOrder;

            bubbles[i] = new BubbleData
            {
                Transform = bubbleObj.transform,
                Speed = Random.Range(minRiseSpeed, maxRiseSpeed),
                SwayAmplitude = Random.Range(0.08f, 0.25f),
                SwayFrequency = Random.Range(1f, 2.2f),
                Phase = Random.Range(0f, Mathf.PI * 2f),
                BaseX = x
            };
        }
    }
}
