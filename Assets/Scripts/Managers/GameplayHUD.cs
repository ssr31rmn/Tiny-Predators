using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class GameplayHUD : MonoBehaviour
{
    private ScoreManager scoreManager;
    private PlayerGrowth playerGrowth;
    private PlayerController playerController;
    private Text scoreText;
    private Text growthText;
    private Image growthProgressFill;
    private GameManager gameManager;
    private Canvas hudCanvas;
    private Sprite progressFillSprite;

    private void Awake()
    {
        gameManager = GetComponent<GameManager>();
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
            new Vector2(420f, 164f));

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
            new Vector2(24f, -92f),
            new Vector2(360f, 30f));

        RectTransform progressBar = CreateImage(
            "Growth Bar",
            panel,
            new Color(0.1f, 0.2f, 0.25f, 1f),
            new Vector2(24f, -132f),
            new Vector2(360f, 12f));

        growthProgressFill = CreateImage(
            "Fill",
            progressBar,
            new Color(0.23f, 0.83f, 0.84f, 1f),
            Vector2.zero,
            new Vector2(360f, 12f)).GetComponent<Image>();
        progressFillSprite = Sprite.Create(
            Texture2D.whiteTexture,
            new Rect(0f, 0f, 1f, 1f),
            new Vector2(0.5f, 0.5f));
        growthProgressFill.sprite = progressFillSprite;
        growthProgressFill.type = Image.Type.Filled;
        growthProgressFill.fillMethod = Image.FillMethod.Horizontal;
        growthProgressFill.fillOrigin = (int)Image.OriginHorizontal.Left;
    }

    private void HandleScoreChanged(int score)
    {
        scoreText.text = $"SCORE  {score}";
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
