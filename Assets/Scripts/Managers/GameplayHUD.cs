using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class GameplayHUD : MonoBehaviour
{
    private ScoreManager scoreManager;
    private PlayerGrowth playerGrowth;
    private PlayerController playerController;
    private ObjectiveModeController objectiveModeController;
    private Text scoreText;
    private Text growthText;
    private Text stageText;
    private Text stageObjectiveText;
    private Image growthProgressFill;
    private RectTransform stageTransitionPanel;
    private Image stageTransitionPanelImage;
    private Text stageTransitionTitle;
    private Text stageTransitionName;
    private Text stageTransitionObjective;
    private GameManager gameManager;
    private Canvas hudCanvas;
    private Sprite progressFillSprite;

    private void Awake()
    {
        gameManager = GetComponent<GameManager>();
        objectiveModeController = GetComponent<ObjectiveModeController>();
        scoreManager = FindAnyObjectByType<ScoreManager>();
        playerGrowth = FindAnyObjectByType<PlayerGrowth>();

        if (scoreManager == null || playerGrowth == null)
        {
            Debug.LogError("GameplayHUD requires ScoreManager and PlayerGrowth in the scene.", this);
            enabled = false;
            return;
        }

        playerController = playerGrowth.GetComponent<PlayerController>();
        if (playerController == null)
        {
            Debug.LogError("GameplayHUD requires a PlayerController on the Player.", this);
            enabled = false;
            return;
        }

        CreateHud();
    }

    private void OnEnable()
    {
        if (gameManager != null)
        {
            gameManager.GameStateChanged += HandleGameStateChanged;
        }

        if (scoreManager != null)
        {
            scoreManager.ScoreChanged += HandleScoreChanged;
            HandleScoreChanged(scoreManager.CurrentScore);
        }

        if (objectiveModeController != null)
        {
            objectiveModeController.StageChanged += HandleStageChanged;
            objectiveModeController.StageProgressChanged += HandleStageProgressChanged;
            UpdateObjectiveDisplay();
        }

        if (playerGrowth != null)
        {
            playerGrowth.GrowthChanged += HandleGrowthChanged;
            HandleGrowthChanged();
        }
    }

    private void Start()
    {
        if (gameManager != null)
        {
            HandleGameStateChanged(gameManager.CurrentState);
        }
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.GameStateChanged -= HandleGameStateChanged;
        }

        if (scoreManager != null)
        {
            scoreManager.ScoreChanged -= HandleScoreChanged;
        }

        if (objectiveModeController != null)
        {
            objectiveModeController.StageChanged -= HandleStageChanged;
            objectiveModeController.StageProgressChanged -= HandleStageProgressChanged;
        }

        if (playerGrowth != null)
        {
            playerGrowth.GrowthChanged -= HandleGrowthChanged;
        }
    }

    private void OnDestroy()
    {
        if (progressFillSprite != null)
        {
            Destroy(progressFillSprite);
        }
    }

    private void CreateHud()
    {
        GameObject canvasObject = new GameObject(
            "Gameplay HUD Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);

        hudCanvas = canvasObject.GetComponent<Canvas>();
        hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        hudCanvas.sortingOrder = 10;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        RectTransform panel = CreateImage(
            "HUD Panel",
            canvasObject.transform,
            new Color(0.02f, 0.09f, 0.14f, 0.9f),
            new Vector2(32f, -32f),
            new Vector2(420f, 210f));

        CreateText(
            "Title",
            panel,
            "TINY PREDATORS",
            18,
            FontStyle.Bold,
            new Color(0.38f, 0.9f, 0.91f),
            new Vector2(24f, -16f),
            new Vector2(360f, 28f));

        scoreText = CreateText(
            "Score Text",
            panel,
            string.Empty,
            26,
            FontStyle.Bold,
            Color.white,
            new Vector2(24f, -50f),
            new Vector2(360f, 34f));

        growthText = CreateText(
            "Growth Text",
            panel,
            string.Empty,
            20,
            FontStyle.Normal,
            new Color(0.86f, 0.93f, 0.96f),
            new Vector2(24f, -82f),
            new Vector2(360f, 30f));

        RectTransform progressBar = CreateImage(
            "Growth Bar",
            panel,
            new Color(0.1f, 0.2f, 0.25f, 1f),
            new Vector2(24f, -116f),
            new Vector2(360f, 10f));

        growthProgressFill = CreateImage(
            "Fill",
            progressBar,
            new Color(0.23f, 0.83f, 0.84f, 1f),
            Vector2.zero,
            new Vector2(360f, 10f)).GetComponent<Image>();
        progressFillSprite = Sprite.Create(
            Texture2D.whiteTexture,
            new Rect(0f, 0f, 1f, 1f),
            new Vector2(0.5f, 0.5f));
        growthProgressFill.sprite = progressFillSprite;
        growthProgressFill.type = Image.Type.Filled;
        growthProgressFill.fillMethod = Image.FillMethod.Horizontal;
        growthProgressFill.fillOrigin = (int)Image.OriginHorizontal.Left;

        stageText = CreateText(
            "Stage Text",
            panel,
            string.Empty,
            18,
            FontStyle.Bold,
            new Color(0.38f, 0.9f, 0.91f),
            new Vector2(24f, -140f),
            new Vector2(360f, 24f));

        stageObjectiveText = CreateText(
            "Stage Objective Text",
            panel,
            string.Empty,
            16,
            FontStyle.Normal,
            new Color(0.86f, 0.93f, 0.96f),
            new Vector2(24f, -168f),
            new Vector2(360f, 24f));

        stageTransitionPanel = CreateImage(
            "Stage Transition Panel",
            canvasObject.transform,
            new Color(0.02f, 0.09f, 0.14f, 0.96f),
            Vector2.zero,
            new Vector2(620f, 230f));
        stageTransitionPanel.anchorMin = new Vector2(0.5f, 0.5f);
        stageTransitionPanel.anchorMax = new Vector2(0.5f, 0.5f);
        stageTransitionPanel.pivot = new Vector2(0.5f, 0.5f);
        stageTransitionPanelImage = stageTransitionPanel.GetComponent<Image>();

        stageTransitionTitle = CreateText(
            "Stage Transition Title",
            stageTransitionPanel,
            string.Empty,
            28,
            FontStyle.Bold,
            Color.white,
            new Vector2(30f, -38f),
            new Vector2(560f, 42f));
        stageTransitionTitle.alignment = TextAnchor.MiddleCenter;

        stageTransitionName = CreateText(
            "Stage Transition Name",
            stageTransitionPanel,
            string.Empty,
            34,
            FontStyle.Bold,
            new Color(0.38f, 0.9f, 0.91f),
            new Vector2(30f, -88f),
            new Vector2(560f, 48f));
        stageTransitionName.alignment = TextAnchor.MiddleCenter;

        stageTransitionObjective = CreateText(
            "Stage Transition Objective",
            stageTransitionPanel,
            string.Empty,
            20,
            FontStyle.Normal,
            Color.white,
            new Vector2(30f, -152f),
            new Vector2(560f, 34f));
        stageTransitionObjective.alignment = TextAnchor.MiddleCenter;

        stageText.gameObject.SetActive(false);
        stageObjectiveText.gameObject.SetActive(false);
        stageTransitionPanel.gameObject.SetActive(false);
    }

    private void HandleScoreChanged(int _)
    {
        UpdateObjectiveDisplay();
    }

    private void HandleStageChanged(int stageNumber, string stageName)
    {
        UpdateObjectiveDisplay();
        if (objectiveModeController == null || !objectiveModeController.IsTransitioning)
        {
            return;
        }

        stageTransitionTitle.text = $"LEVEL {stageNumber} UNLOCKED";
        stageTransitionName.text = stageName.ToUpperInvariant();
        stageTransitionObjective.text = objectiveModeController.GetCurrentStageObjective();
        stageTransitionTitle.color = objectiveModeController.CurrentStageAccentColor;
        stageTransitionPanelImage.color = new Color(0.02f, 0.09f, 0.14f, 0.96f);
        stageTransitionPanel.gameObject.SetActive(true);
    }

    private void HandleStageProgressChanged()
    {
        UpdateObjectiveDisplay();
    }

    private void UpdateObjectiveDisplay()
    {
        if (scoreText == null || scoreManager == null)
        {
            return;
        }

        bool showObjective = objectiveModeController != null
            && objectiveModeController.IsObjectiveSession;
        if (stageText != null)
        {
            stageText.gameObject.SetActive(showObjective);
            stageObjectiveText.gameObject.SetActive(showObjective);
        }

        if (!showObjective)
        {
            scoreText.text = $"SCORE  {scoreManager.CurrentScore}";
            return;
        }

        scoreText.text =
            $"SCORE  {scoreManager.CurrentScore} / {objectiveModeController.CurrentStageScoreTarget}";
        stageText.text =
            $"LEVEL {objectiveModeController.CurrentStageNumber}/{objectiveModeController.StageCount}  {objectiveModeController.CurrentStageName.ToUpperInvariant()}";
        stageObjectiveText.text = objectiveModeController.GetCurrentStageObjective();
    }

    private void HandleGrowthChanged()
    {
        int sizeLevel = playerController.SizeLevel;
        int maximumSizeLevel = playerGrowth.MaximumSizeLevel;
        int pointsPerLevel = playerGrowth.GrowthPointsPerLevel;
        bool reachedMaximum = sizeLevel >= maximumSizeLevel;

        growthText.text = reachedMaximum
            ? $"SIZE  {sizeLevel} / {maximumSizeLevel}  MAX"
            : $"SIZE  {sizeLevel} / {maximumSizeLevel}    {playerGrowth.GrowthPoints} / {pointsPerLevel}";

        growthProgressFill.fillAmount = reachedMaximum
            ? 1f
            : Mathf.Clamp01((float)playerGrowth.GrowthPoints / pointsPerLevel);
    }

    private void HandleGameStateChanged(GameState state)
    {
        if (hudCanvas != null)
        {
            hudCanvas.gameObject.SetActive(state == GameState.Playing || state == GameState.Paused);
        }

        if (state != GameState.Paused && stageTransitionPanel != null)
        {
            stageTransitionPanel.gameObject.SetActive(false);
        }

        UpdateObjectiveDisplay();
    }

    private RectTransform CreateImage(
        string objectName,
        Transform parent,
        Color color,
        Vector2 position,
        Vector2 size)
    {
        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(parent, false);

        RectTransform rectTransform = imageObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0f, 1f);
        rectTransform.anchorMax = new Vector2(0f, 1f);
        rectTransform.pivot = new Vector2(0f, 1f);
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = size;

        Image image = imageObject.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return rectTransform;
    }

    private Text CreateText(
        string objectName,
        Transform parent,
        string text,
        int fontSize,
        FontStyle fontStyle,
        Color color,
        Vector2 position,
        Vector2 size)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);

        RectTransform rectTransform = textObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0f, 1f);
        rectTransform.anchorMax = new Vector2(0f, 1f);
        rectTransform.pivot = new Vector2(0f, 1f);
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = size;

        Text label = textObject.GetComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = fontSize;
        label.fontStyle = fontStyle;
        label.color = color;
        label.text = text;
        label.alignment = TextAnchor.MiddleLeft;
        label.horizontalOverflow = HorizontalWrapMode.Overflow;
        label.verticalOverflow = VerticalWrapMode.Truncate;
        label.raycastTarget = false;
        return label;
    }
}
