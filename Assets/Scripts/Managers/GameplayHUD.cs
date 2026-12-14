using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class GameplayHUD : MonoBehaviour
{
    private ScoreManager scoreManager;
    private PlayerGrowth playerGrowth;
    private PlayerController playerController;
    private Text scoreText;
    private Text bestScoreText;
    private Text multiplierText;
    private Image frenzyTimerFill;
    private RectTransform frenzyBarRoot;
    private Text growthText;
    private Image growthProgressFill;
    private GameManager gameManager;
    private Canvas hudCanvas;
    private Sprite progressFillSprite;
    private Font defaultFont;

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
            scoreManager.MultiplierChanged += HandleMultiplierChanged;
            scoreManager.ScoreAwarded += HandleScoreAwarded;
            HandleScoreChanged(scoreManager.CurrentScore);
            HandleMultiplierChanged(scoreManager.CurrentMultiplier, scoreManager.FrenzyStreak);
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
            scoreManager.MultiplierChanged -= HandleMultiplierChanged;
            scoreManager.ScoreAwarded -= HandleScoreAwarded;
        }

        if (playerGrowth != null)
        {
            playerGrowth.GrowthChanged -= HandleGrowthChanged;
        }
    }

    private void Update()
    {
        if (scoreManager == null || frenzyBarRoot == null || frenzyTimerFill == null)
        {
            return;
        }

        bool showFrenzy = scoreManager.CurrentMultiplier > 1;
        if (frenzyBarRoot.gameObject.activeSelf != showFrenzy)
        {
            frenzyBarRoot.gameObject.SetActive(showFrenzy);
        }

        if (showFrenzy)
        {
            frenzyTimerFill.fillAmount = scoreManager.FrenzyTimeRemainingNormalized;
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
            new Vector2(440f, 196f));

        CreateText(
            "Title",
            panel,
            "TINY PREDATORS",
            18,
            FontStyle.Bold,
            new Color(0.38f, 0.9f, 0.91f),
            new Vector2(24f, -14f),
            new Vector2(220f, 28f));

        bestScoreText = CreateText(
            "Best Score Text",
            panel,
            string.Empty,
            16,
            FontStyle.Bold,
            new Color(0.75f, 0.85f, 0.9f, 0.85f),
            new Vector2(240f, -16f),
            new Vector2(180f, 26f));
        bestScoreText.alignment = TextAnchor.UpperRight;

        scoreText = CreateText(
            "Score Text",
            panel,
            string.Empty,
            28,
            FontStyle.Bold,
            Color.white,
            new Vector2(24f, -46f),
            new Vector2(260f, 36f));

        multiplierText = CreateText(
            "Multiplier Text",
            panel,
            string.Empty,
            26,
            FontStyle.Bold,
            new Color(1f, 0.82f, 0.25f),
            new Vector2(280f, -46f),
            new Vector2(140f, 36f));
        multiplierText.alignment = TextAnchor.UpperRight;

        frenzyBarRoot = CreateImage(
            "Frenzy Bar",
            panel,
            new Color(0.15f, 0.12f, 0.08f, 0.95f),
            new Vector2(24f, -86f),
            new Vector2(392f, 8f));

        frenzyTimerFill = CreateImage(
            "Frenzy Fill",
            frenzyBarRoot,
            new Color(1f, 0.72f, 0.18f, 1f),
            Vector2.zero,
            new Vector2(392f, 8f)).GetComponent<Image>();

        growthText = CreateText(
            "Growth Text",
            panel,
            string.Empty,
            20,
            FontStyle.Normal,
            new Color(0.86f, 0.93f, 0.96f),
            new Vector2(24f, -108f),
            new Vector2(392f, 30f));

        RectTransform progressBar = CreateImage(
            "Growth Bar",
            panel,
            new Color(0.1f, 0.2f, 0.25f, 1f),
            new Vector2(24f, -148f),
            new Vector2(392f, 12f));

        growthProgressFill = CreateImage(
            "Fill",
            progressBar,
            new Color(0.23f, 0.83f, 0.84f, 1f),
            Vector2.zero,
            new Vector2(392f, 12f)).GetComponent<Image>();
        progressFillSprite = Sprite.Create(
            Texture2D.whiteTexture,
            new Rect(0f, 0f, 1f, 1f),
            new Vector2(0.5f, 0.5f));
        growthProgressFill.sprite = progressFillSprite;
        growthProgressFill.type = Image.Type.Filled;
        growthProgressFill.fillMethod = Image.FillMethod.Horizontal;
        growthProgressFill.fillOrigin = (int)Image.OriginHorizontal.Left;

        frenzyTimerFill.sprite = progressFillSprite;
        frenzyTimerFill.type = Image.Type.Filled;
        frenzyTimerFill.fillMethod = Image.FillMethod.Horizontal;
        frenzyTimerFill.fillOrigin = (int)Image.OriginHorizontal.Left;
        frenzyBarRoot.gameObject.SetActive(false);
    }

    private void HandleScoreChanged(int score)
    {
        scoreText.text = $"SCORE  {score}";
        if (bestScoreText != null && scoreManager != null)
        {
            bestScoreText.text = $"BEST  {scoreManager.HighScore}";
        }
    }

    private void HandleMultiplierChanged(int multiplier, int streak)
    {
        if (multiplierText == null)
        {
            return;
        }

        if (multiplier <= 1)
        {
            multiplierText.text = string.Empty;
            return;
        }

        multiplierText.text = multiplier >= 5 ? $"{multiplier}X FRENZY!" : $"{multiplier}X";
        multiplierText.color = GetMultiplierColor(multiplier);
        if (frenzyTimerFill != null)
        {
            frenzyTimerFill.color = GetMultiplierColor(multiplier);
        }
    }

    private void HandleScoreAwarded(int awardedScore, int multiplier, Vector3 worldPosition)
    {
        if (hudCanvas == null || Camera.main == null)
        {
            return;
        }

        Vector3 screenPoint = Camera.main.WorldToScreenPoint(worldPosition);
        if (screenPoint.z < 0f)
        {
            return;
        }

        GameObject popupObject = new GameObject("Score Popup", typeof(RectTransform), typeof(Text));
        popupObject.transform.SetParent(hudCanvas.transform, false);

        RectTransform rect = popupObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(220f, 50f);

        RectTransform canvasRect = hudCanvas.GetComponent<RectTransform>();
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPoint,
            null,
            out Vector2 localPoint))
        {
            rect.anchoredPosition = localPoint + canvasRect.sizeDelta * 0.5f;
        }

        Text popupText = popupObject.GetComponent<Text>();
        if (defaultFont == null)
        {
            defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        popupText.font = defaultFont;
        popupText.fontSize = multiplier > 1 ? 30 : 24;
        popupText.fontStyle = FontStyle.Bold;
        popupText.alignment = TextAnchor.MiddleCenter;
        popupText.color = GetMultiplierColor(multiplier);
        popupText.raycastTarget = false;
        popupText.text = multiplier > 1 ? $"+{awardedScore} ({multiplier}X)" : $"+{awardedScore}";

        StartCoroutine(AnimateScorePopup(rect, popupText));
    }

    private System.Collections.IEnumerator AnimateScorePopup(RectTransform rect, Text text)
    {
        const float duration = 0.8f;
        float elapsed = 0f;
        Vector2 startPos = rect.anchoredPosition;
        Color startColor = text.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            rect.anchoredPosition = startPos + new Vector2(0f, 60f * t);
            text.color = new Color(startColor.r, startColor.g, startColor.b, 1f - t);
            yield return null;
        }

        Destroy(rect.gameObject);
    }

    private static Color GetMultiplierColor(int multiplier)
    {
        return multiplier switch
        {
            2 => new Color(1f, 0.9f, 0.35f),
            3 => new Color(1f, 0.62f, 0.18f),
            4 => new Color(1f, 0.35f, 0.25f),
            >= 5 => new Color(1f, 0.25f, 0.75f),
            _ => Color.white
        };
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
