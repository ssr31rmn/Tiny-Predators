using UnityEngine;

[RequireComponent(typeof(FishInteractionDetector))]
public class ScoreManager : MonoBehaviour
{
    private const string HighScorePrefKey = "TinyPredators_HighScore";

    [Header("Frenzy / Combo Settings")]
    [SerializeField, Min(0.5f)] private float comboWindowSeconds = 3.5f;
    [SerializeField, Min(1)] private int maxMultiplier = 5;
    [SerializeField, Min(1)] private int fallbackBaseScore = 10;

    private FishInteractionDetector interactionDetector;
    private int currentScore;
    private int highScore;
    private int frenzyStreak;
    private int currentMultiplier = 1;
    private float comboTimer;

    public int CurrentScore => currentScore;
    public int HighScore => highScore;
    public int FrenzyStreak => frenzyStreak;
    public int CurrentMultiplier => currentMultiplier;
    public float FrenzyTimeRemainingNormalized =>
        currentMultiplier > 1 && comboWindowSeconds > 0f
            ? Mathf.Clamp01(comboTimer / comboWindowSeconds)
            : 0f;

    public event System.Action<int> ScoreChanged;
    public event System.Action<int, int> MultiplierChanged;
    public event System.Action<int, int, Vector3> ScoreAwarded;

    private void Awake()
    {
        interactionDetector = GetComponent<FishInteractionDetector>();
        highScore = PlayerPrefs.GetInt(HighScorePrefKey, 0);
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

    private void Update()
    {
        if (comboTimer <= 0f)
        {
            return;
        }

        comboTimer -= Time.deltaTime;
        if (comboTimer <= 0f)
        {
            ResetFrenzy();
        }
    }

    public void AddScore(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        currentScore += amount;
        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt(HighScorePrefKey, highScore);
        }

        ScoreChanged?.Invoke(currentScore);
    }

    public void ResetScore()
    {
        bool hadScore = currentScore != 0;
        currentScore = 0;
        ResetFrenzy();

        if (hadScore)
        {
            ScoreChanged?.Invoke(currentScore);
        }
    }

    private void HandleFishConsumed(Fish fish)
    {
        if (fish == null || !fish.IsConsumed)
        {
            return;
        }

        frenzyStreak++;
        comboTimer = comboWindowSeconds;

        int newMultiplier = CalculateMultiplier(frenzyStreak);
        if (newMultiplier != currentMultiplier)
        {
            currentMultiplier = newMultiplier;
            MultiplierChanged?.Invoke(currentMultiplier, frenzyStreak);
        }

        int baseScore = GetBaseScore(fish);
        int awardedScore = baseScore * currentMultiplier;

        AddScore(awardedScore);
        ScoreAwarded?.Invoke(awardedScore, currentMultiplier, fish.transform.position);
    }

    private int GetBaseScore(Fish fish)
    {
        if (fish.ScoreValue > 0)
        {
            return fish.ScoreValue;
        }

        return fish.Category switch
        {
            FishCategory.SmallFish => fallbackBaseScore,
            FishCategory.MediumFish => fallbackBaseScore * 2 + 5,
            FishCategory.Predator => fallbackBaseScore * 5,
            _ => fallbackBaseScore
        };
    }

    private int CalculateMultiplier(int streak)
    {
        int multiplier = 1;
        if (streak >= 15) multiplier = 5;
        else if (streak >= 10) multiplier = 4;
        else if (streak >= 6) multiplier = 3;
        else if (streak >= 3) multiplier = 2;

        return Mathf.Min(multiplier, maxMultiplier);
    }

    private void ResetFrenzy()
    {
        bool hadFrenzy = frenzyStreak != 0 || currentMultiplier != 1;
        frenzyStreak = 0;
        currentMultiplier = 1;
        comboTimer = 0f;

        if (hadFrenzy)
        {
            MultiplierChanged?.Invoke(currentMultiplier, frenzyStreak);
        }
    }
}
