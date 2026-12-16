using UnityEngine;

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(FishInteractionDetector))]
public class PlayerGrowth : MonoBehaviour
{
    [SerializeField, Min(1)] private int growthPointsPerLevel = 3;
    [SerializeField, Min(1)] private int maximumSizeLevel = 5;
    [SerializeField, Min(0f)] private float scalePerSizeLevel = 0.18f;

    private PlayerController player;
    private FishInteractionDetector interactionDetector;
    private int growthPoints;
    private int initialSizeLevel;
    private Vector3 initialScale = Vector3.one;

    public int GrowthPoints => growthPoints;
    public int GrowthPointsPerLevel => growthPointsPerLevel;
    public int MaximumSizeLevel => maximumSizeLevel;
    public event System.Action<int> SizeLevelChanged;
    public event System.Action GrowthChanged;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
        interactionDetector = GetComponent<FishInteractionDetector>();
        initialScale = transform.localScale;
        initialSizeLevel = player != null ? player.SizeLevel : 1;
        ApplyVisualScale();
    }

    private void OnEnable()
    {
        if (interactionDetector != null)
        {
            interactionDetector.FishConsumed += HandleFishConsumed;
        }
    }

    private void OnDisable()
    {
        if (interactionDetector != null)
        {
            interactionDetector.FishConsumed -= HandleFishConsumed;
        }
    }

    public bool AddGrowth(int contribution)
    {
        if (player == null)
        {
            player = GetComponent<PlayerController>();
        }

        if (player == null)
        {
            return false;
        }

        if (contribution < 1 || player.SizeLevel >= maximumSizeLevel)
        {
            return false;
        }

        growthPoints += contribution;
        bool leveledUp = false;

        while (growthPoints >= growthPointsPerLevel && player.SizeLevel < maximumSizeLevel)
        {
            growthPoints -= growthPointsPerLevel;
            player.IncreaseSizeLevel();
            leveledUp = true;
        }

        if (player.SizeLevel >= maximumSizeLevel)
        {
            growthPoints = 0;
        }

        if (leveledUp)
        {
            ApplyVisualScale();
            SizeLevelChanged?.Invoke(player.SizeLevel);
        }

        GrowthChanged?.Invoke();
        return leveledUp;
    }

    private void HandleFishConsumed(Fish fish)
    {
        AddGrowth(Mathf.Max(1, fish.SizeLevel));
    }

    private void ApplyVisualScale()
    {
        if (player == null)
        {
            return;
        }

        int levelsGained = Mathf.Max(0, player.SizeLevel - initialSizeLevel);
        float scaleMultiplier = 1f + levelsGained * scalePerSizeLevel;
        transform.localScale = initialScale * scaleMultiplier;
    }
}
