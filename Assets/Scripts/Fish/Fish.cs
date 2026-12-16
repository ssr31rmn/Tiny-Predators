using UnityEngine;

public enum FishCategory
{
    SmallFish,
    MediumFish,
    Predator
}

public class Fish : MonoBehaviour
{
    public const int MaximumTier = 6;
    private const int MaximumEdibleSizeLevel = 4;

    [SerializeField] private FishCategory category;
    [SerializeField, Min(0)] private int sizeLevel;
    [SerializeField, Min(0)] private int scoreValue;
    [SerializeField, Min(0f)] private float moveSpeed;

    [SerializeField, Range(1, MaximumTier)] private int tier = 1;

    public event System.Action<Fish> Consumed;

    public bool IsConsumed { get; private set; }

    public FishCategory Category => category;
    public int Tier => tier;
    public int SizeLevel => sizeLevel;
    public int ScoreValue => scoreValue;
    public float MoveSpeed => moveSpeed;
    public bool IsPredator => category == FishCategory.Predator;

    public void ConfigureTier(int fishTier)
    {
        if (fishTier < 1 || fishTier > MaximumTier)
        {
            Debug.LogError($"Fish tier must be between 1 and {MaximumTier}.", this);
            return;
        }

        tier = fishTier;
        sizeLevel = Mathf.Min(tier - 1, MaximumEdibleSizeLevel);
        scoreValue = GetScoreForTier(tier);
    }

    public bool TryConsume()
    {
        if (!gameObject.activeInHierarchy || IsConsumed)
        {
            return false;
        }

        IsConsumed = true;
        Consumed?.Invoke(this);
        gameObject.SetActive(false);

        if (Application.isPlaying)
        {
            Destroy(gameObject);
        }
        else
        {
            DestroyImmediate(gameObject);
        }

        return true;
    }

    private static int GetScoreForTier(int fishTier)
    {
        switch (fishTier)
        {
            case 1:
                return 10;
            case 2:
                return 25;
            case 3:
                return 50;
            case 4:
                return 80;
            case 5:
                return 120;
            default:
                return 175;
        }
    }
}

public static class FishSizeRules
{
    public static bool CanEat(int predatorSizeLevel, int targetSizeLevel)
    {
        return predatorSizeLevel > targetSizeLevel;
    }
}
