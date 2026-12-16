using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(GameManager))]
public class ObjectiveModeController : MonoBehaviour
{
    [Serializable]
    private sealed class StageDefinition
    {
        public string displayName;
        [Min(1)] public int cumulativeScoreTarget;
        [Min(0)] public int requiredSizeLevel;
        [Min(0)] public int requiredMediumFish;
        [Min(0)] public int requiredPredatorFish;
        [Min(0)] public int smallFishWeight;
        [Min(0)] public int mediumFishWeight;
        [Min(0)] public int predatorWeight;
        public Color backgroundTint = Color.white;
        public Color accentColor = Color.white;
    }

    [SerializeField] private FishSpawner fishSpawner;
    [SerializeField] private SpriteRenderer stageBackground;
    [SerializeField, Min(0.1f)] private float stageTransitionSeconds = 2f;
    [SerializeField] private StageDefinition[] stages =
    {
        new StageDefinition
        {
            displayName = "Terumbu Dangkal",
            cumulativeScoreTarget = 100,
            requiredSizeLevel = 3,
            smallFishWeight = 75,
            mediumFishWeight = 20,
            predatorWeight = 5,
            backgroundTint = Color.white,
            accentColor = new Color(0.35f, 0.9f, 0.95f)
        },
        new StageDefinition
        {
            displayName = "Karang Terbuka",
            cumulativeScoreTarget = 300,
            requiredMediumFish = 4,
            smallFishWeight = 55,
            mediumFishWeight = 35,
            predatorWeight = 10,
            backgroundTint = new Color(0.9f, 1f, 0.9f),
            accentColor = new Color(0.55f, 0.95f, 0.58f)
        },
        new StageDefinition
        {
            displayName = "Laut Dalam",
            cumulativeScoreTarget = 500,
            requiredSizeLevel = 5,
            requiredPredatorFish = 1,
            smallFishWeight = 40,
            mediumFishWeight = 35,
            predatorWeight = 25,
            backgroundTint = new Color(0.82f, 0.88f, 1f),
            accentColor = new Color(0.7f, 0.68f, 1f)
        }
    };

    private GameManager gameManager;
    private PlayerGrowth playerGrowth;
    private PlayerController playerController;
    private PlayerHealth playerHealth;
    private ScoreManager scoreManager;
    private FishInteractionDetector interactionDetector;
    private int currentStageIndex;
    private int mediumFishConsumed;
    private int predatorFishConsumed;
    private bool stageCheckPending;
    private bool isObjectiveSession;
    private bool isTransitioning;
    private Coroutine stageTransitionRoutine;

    public bool IsObjectiveSession => isObjectiveSession;
    public bool IsTransitioning => isTransitioning;
    public int CurrentStageNumber => currentStageIndex + 1;
    public int StageCount => stages != null ? stages.Length : 0;
    public int CurrentStageScoreTarget => GetCurrentStage()?.cumulativeScoreTarget ?? 0;
    public int TotalScoreTarget => StageCount > 0 ? stages[StageCount - 1].cumulativeScoreTarget : 0;
    public string CurrentStageName => GetCurrentStage()?.displayName ?? string.Empty;
    public Color CurrentStageAccentColor => GetCurrentStage()?.accentColor ?? Color.white;
    public event Action<int, string> StageChanged;
    public event Action StageProgressChanged;

    private void Awake()
    {
        gameManager = GetComponent<GameManager>();
    }

    public bool StartObjectiveSession()
    {
        if (!ResolveDependencies()
            || !ValidateStages()
            || gameManager.CurrentState != GameState.MainMenu
            || !playerHealth.IsAlive)
        {
            return false;
        }

        currentStageIndex = 0;
        mediumFishConsumed = 0;
        predatorFishConsumed = 0;
        isTransitioning = false;
        isObjectiveSession = true;

        scoreManager.ScoreChanged += HandleScoreChanged;
        playerGrowth.SizeLevelChanged += HandleSizeLevelChanged;
        playerGrowth.GrowthChanged += HandleGrowthChanged;
        interactionDetector.FishConsumed += HandleFishConsumed;
        gameManager.GameStateChanged += HandleGameStateChanged;

        if (!ApplyStage(stages[currentStageIndex]))
        {
            StopObjectiveSession();
            return false;
        }

        scoreManager.ResetScore();

        if (!gameManager.StartSession())
        {
            StopObjectiveSession();
            return false;
        }

        StageChanged?.Invoke(CurrentStageNumber, CurrentStageName);
        StageProgressChanged?.Invoke();
        CheckStageCompletion();
        return true;
    }

    private void OnDisable()
    {
        StopObjectiveSession();
    }

    private void LateUpdate()
    {
        if (!stageCheckPending)
        {
            return;
        }

        stageCheckPending = false;
        CheckStageCompletion();
    }

    private bool ResolveDependencies()
    {
        if (gameManager == null)
        {
            gameManager = GetComponent<GameManager>();
        }

        if (playerHealth == null && gameManager != null)
        {
            playerHealth = gameManager.PlayerHealth;
        }

        if (playerHealth == null)
        {
            Debug.LogError("ObjectiveModeController requires a PlayerHealth reference on GameManager.", this);
            return false;
        }

        if (playerGrowth == null)
        {
            playerGrowth = playerHealth.GetComponent<PlayerGrowth>();
            playerController = playerHealth.GetComponent<PlayerController>();
            scoreManager = playerHealth.GetComponent<ScoreManager>();
            interactionDetector = playerHealth.GetComponent<FishInteractionDetector>();
        }

        if (playerGrowth == null || playerController == null || scoreManager == null || interactionDetector == null)
        {
            Debug.LogError(
                "ObjectiveModeController requires PlayerGrowth, PlayerController, ScoreManager, and FishInteractionDetector on the Player.",
                this);
            return false;
        }

        if (fishSpawner == null || stageBackground == null)
        {
            Debug.LogError("ObjectiveModeController requires a FishSpawner and stage background reference.", this);
            return false;
        }

        return true;
    }

    private bool ValidateStages()
    {
        if (stages == null || stages.Length == 0)
        {
            Debug.LogError("ObjectiveModeController requires at least one stage.", this);
            return false;
        }

        int previousScoreTarget = 0;
        for (int i = 0; i < stages.Length; i++)
        {
            StageDefinition stage = stages[i];
            if (stage == null
                || string.IsNullOrWhiteSpace(stage.displayName)
                || stage.cumulativeScoreTarget <= previousScoreTarget
                || stage.requiredSizeLevel < 0
                || stage.requiredMediumFish < 0
                || stage.requiredPredatorFish < 0
                || stage.smallFishWeight < 0
                || stage.mediumFishWeight < 0
                || stage.predatorWeight < 0
                || stage.smallFishWeight + stage.mediumFishWeight + stage.predatorWeight <= 0)
            {
                Debug.LogError($"Objective stage {i + 1} has invalid configuration.", this);
                return false;
            }

            if (stage.requiredSizeLevel > playerGrowth.MaximumSizeLevel)
            {
                Debug.LogError(
                    $"Objective stage '{stage.displayName}' requires a size above the Player's maximum.",
                    this);
                return false;
            }

            previousScoreTarget = stage.cumulativeScoreTarget;
        }

        return true;
    }

    private bool ApplyStage(StageDefinition stage)
    {
        if (!fishSpawner.SetSpawnWeights(
                stage.smallFishWeight,
                stage.mediumFishWeight,
                stage.predatorWeight))
        {
            return false;
        }

        if (!fishSpawner.ResetFishPopulation())
        {
            return false;
        }

        stageBackground.color = stage.backgroundTint;
        return true;
    }

    private void HandleScoreChanged(int _)
    {
        StageProgressChanged?.Invoke();
        stageCheckPending = true;
    }

    private void HandleSizeLevelChanged(int _)
    {
        StageProgressChanged?.Invoke();
        stageCheckPending = true;
    }

    private void HandleGrowthChanged()
    {
        StageProgressChanged?.Invoke();
    }

    private void HandleFishConsumed(Fish fish)
    {
        if (!isObjectiveSession || fish == null || !fish.IsConsumed)
        {
            return;
        }

        if (fish.Category == FishCategory.MediumFish)
        {
            mediumFishConsumed++;
        }
        else if (fish.Category == FishCategory.Predator)
        {
            predatorFishConsumed++;
        }

        StageProgressChanged?.Invoke();
        stageCheckPending = true;
    }

    private void CheckStageCompletion()
    {
        if (!isObjectiveSession
            || isTransitioning
            || !playerHealth.IsAlive
            || gameManager.CurrentState != GameState.Playing
            || scoreManager.CurrentScore < CurrentStageScoreTarget)
        {
            return;
        }

        StageDefinition stage = stages[currentStageIndex];
        if (playerController.SizeLevel < stage.requiredSizeLevel
            || mediumFishConsumed < stage.requiredMediumFish
            || predatorFishConsumed < stage.requiredPredatorFish)
        {
            return;
        }

        if (currentStageIndex == stages.Length - 1)
        {
            gameManager.ShowVictory();
            return;
        }

        AdvanceToNextStage();
    }

    private void AdvanceToNextStage()
    {
        int nextStageIndex = currentStageIndex + 1;
        currentStageIndex = nextStageIndex;
        mediumFishConsumed = 0;
        predatorFishConsumed = 0;
        isTransitioning = gameManager.PauseGame();

        if (!isTransitioning)
        {
            Debug.LogWarning("Objective stage advanced without pausing for its transition.", this);
        }

        StageChanged?.Invoke(CurrentStageNumber, CurrentStageName);
        StageProgressChanged?.Invoke();

        if (isTransitioning)
        {
            stageTransitionRoutine = StartCoroutine(ResumeAfterStageTransition());
        }
        else if (!ApplyStage(stages[currentStageIndex]))
        {
            Debug.LogError($"Could not apply objective stage '{CurrentStageName}'.", this);
        }
    }

    private IEnumerator ResumeAfterStageTransition()
    {
        yield return null;

        if (!ApplyStage(stages[currentStageIndex]))
        {
            Debug.LogError($"Could not apply objective stage '{CurrentStageName}'.", this);
        }

        yield return new WaitForSecondsRealtime(stageTransitionSeconds);

        isTransitioning = false;
        stageTransitionRoutine = null;
        if (gameManager.CurrentState == GameState.Paused)
        {
            gameManager.ResumeGame();
        }
    }

    private void HandleGameStateChanged(GameState state)
    {
        if (state == GameState.GameOver || state == GameState.Victory || state == GameState.MainMenu)
        {
            StopObjectiveSession();
        }
    }

    private void StopObjectiveSession()
    {
        if (!isObjectiveSession)
        {
            return;
        }

        scoreManager.ScoreChanged -= HandleScoreChanged;
        playerGrowth.SizeLevelChanged -= HandleSizeLevelChanged;
        playerGrowth.GrowthChanged -= HandleGrowthChanged;
        interactionDetector.FishConsumed -= HandleFishConsumed;
        gameManager.GameStateChanged -= HandleGameStateChanged;

        if (stageTransitionRoutine != null)
        {
            StopCoroutine(stageTransitionRoutine);
            stageTransitionRoutine = null;
        }

        isTransitioning = false;
        stageCheckPending = false;
        isObjectiveSession = false;
    }

    private StageDefinition GetCurrentStage()
    {
        return stages != null && currentStageIndex >= 0 && currentStageIndex < stages.Length
            ? stages[currentStageIndex]
            : null;
    }

    public string GetCurrentStageObjective()
    {
        StageDefinition stage = GetCurrentStage();
        if (stage == null)
        {
            return string.Empty;
        }

        string objective = string.Empty;
        if (stage.requiredSizeLevel > 0)
        {
            objective = $"SIZE {playerController.SizeLevel}/{stage.requiredSizeLevel}";
        }

        if (stage.requiredMediumFish > 0)
        {
            objective = $"MEDIUM {mediumFishConsumed}/{stage.requiredMediumFish}";
        }

        if (stage.requiredPredatorFish > 0)
        {
            objective += $"  LARGE {predatorFishConsumed}/{stage.requiredPredatorFish}";
        }

        return string.IsNullOrEmpty(objective) ? "REACH THE SCORE TARGET" : objective;
    }
}
