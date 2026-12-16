using System;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(GameManager))]
[RequireComponent(typeof(ObjectiveModeController))]
[RequireComponent(typeof(EndlessModeController))]
public class GameEndScreen : MonoBehaviour
{
    private GameManager gameManager;
    private ObjectiveModeController objectiveModeController;
    private EndlessModeController endlessModeController;
    private ScoreManager scoreManager;
    private Canvas endScreenCanvas;
    private GameObject victoryPanel;
    private GameObject gameOverPanel;
    private Text victoryScoreText;
    private Text gameOverScoreText;
    private Sprite uiSprite;
    private GameMode currentMode = GameMode.Objective;

    private void Awake()
    {
        gameManager = GetComponent<GameManager>();
        objectiveModeController = GetComponent<ObjectiveModeController>();
        endlessModeController = GetComponent<EndlessModeController>();
        scoreManager = FindAnyObjectByType<ScoreManager>();

        if (scoreManager == null)
        {
            Debug.LogError("GameEndScreen requires a ScoreManager in the scene.", this);
            enabled = false;
            return;
        }

        CreateEndScreen();
    }

    private void OnEnable()
    {
        if (gameManager != null)
        {
            gameManager.GameStateChanged += HandleGameStateChanged;
        }
    }

    private void Start()
    {
        HandleGameStateChanged(gameManager.CurrentState);
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.GameStateChanged -= HandleGameStateChanged;
        }
    }

    private void OnDestroy()
    {
        if (uiSprite != null)
        {
            Destroy(uiSprite);
        }
    }

    private void CreateEndScreen()
    {
        GameObject canvasObject = new GameObject(
            "Game End Screen Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);

        endScreenCanvas = canvasObject.GetComponent<Canvas>();
        endScreenCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        endScreenCanvas.sortingOrder = 30;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        uiSprite = Sprite.Create(
            Texture2D.whiteTexture,
            new Rect(0f, 0f, 1f, 1f),
            new Vector2(0.5f, 0.5f));

        victoryPanel = CreatePanel(
            "Victory Panel",
            "VICTORY!",
            "ALL OBJECTIVES COMPLETE",
            new Color(0.26f, 0.78f, 0.59f),
            out victoryScoreText);
        gameOverPanel = CreatePanel(
            "Game Over Panel",
            "GAME OVER",
            "Your journey ends here",
            new Color(0.94f, 0.42f, 0.35f),
            out gameOverScoreText);

        victoryPanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    private GameObject CreatePanel(
        string objectName,
        string title,
        string message,
        Color accentColor,
        out Text scoreText)
    {
        RectTransform panel = CreateImage(
            objectName,
            endScreenCanvas.transform,
            new Color(0.02f, 0.09f, 0.14f, 0.96f),
            Vector2.zero,
            new Vector2(620f, 420f));

        CreateText(
            "Title",
            panel,
            title,
            48,
            FontStyle.Bold,
            accentColor,
            new Vector2(0f, 124f),
            new Vector2(560f, 72f));

        CreateText(
            "Message",
            panel,
            message,
            22,
            FontStyle.Normal,
            Color.white,
            new Vector2(0f, 56f),
            new Vector2(540f, 42f));

        scoreText = CreateText(
            "Final Score",
            panel,
            string.Empty,
            28,
            FontStyle.Bold,
            new Color(0.86f, 0.93f, 0.96f),
            new Vector2(0f, 4f),
            new Vector2(500f, 44f));

        CreateButton(
            "Restart Button",
            panel,
            "RESTART",
            new Color(0.08f, 0.42f, 0.5f, 1f),
            new Vector2(0f, -72f),
            () => gameManager.RestartSession(currentMode));
        CreateButton(
            "Main Menu Button",
            panel,
            "MAIN MENU",
            new Color(0.13f, 0.34f, 0.4f, 1f),
            new Vector2(0f, -154f),
            () => gameManager.ReturnToMainMenu());

        return panel.gameObject;
    }

    private void HandleGameStateChanged(GameState state)
    {
        if (state == GameState.Playing)
        {
            if (objectiveModeController.IsObjectiveSession)
            {
                currentMode = GameMode.Objective;
            }
            else if (endlessModeController.IsEndlessSession)
            {
                currentMode = GameMode.Endless;
            }
        }

        bool showVictory = state == GameState.Victory;
        bool showGameOver = state == GameState.GameOver;
        bool showEndScreen = showVictory || showGameOver;

        if (endScreenCanvas != null)
        {
            endScreenCanvas.gameObject.SetActive(showEndScreen);
            victoryPanel.SetActive(showVictory);
            gameOverPanel.SetActive(showGameOver);
        }

        if (showVictory)
        {
            victoryScoreText.text =
                $"FINAL SCORE  {scoreManager.CurrentScore} / {objectiveModeController.TotalScoreTarget}";
        }
        else if (showGameOver)
        {
            gameOverScoreText.text = $"FINAL SCORE  {scoreManager.CurrentScore}";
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
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = size;

        Image image = imageObject.GetComponent<Image>();
        image.sprite = uiSprite;
        image.color = color;
        return rectTransform;
    }

    private Button CreateButton(
        string objectName,
        Transform parent,
        string label,
        Color color,
        Vector2 position,
        Action onClick)
    {
        RectTransform buttonRect = CreateImage(
            objectName,
            parent,
            color,
            position,
            new Vector2(420f, 64f));
        Button button = buttonRect.gameObject.AddComponent<Button>();
        button.targetGraphic = buttonRect.GetComponent<Image>();
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(() => onClick());

        ColorBlock colors = button.colors;
        colors.normalColor = color;
        colors.highlightedColor = new Color(0.18f, 0.62f, 0.68f, 1f);
        colors.pressedColor = new Color(0.12f, 0.48f, 0.54f, 1f);
        button.colors = colors;

        Text buttonText = CreateText(
            "Label",
            buttonRect,
            label,
            24,
            FontStyle.Bold,
            Color.white,
            Vector2.zero,
            Vector2.zero);
        RectTransform textRect = buttonText.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        buttonText.alignment = TextAnchor.MiddleCenter;

        return button;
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
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = size;

        Text label = textObject.GetComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = fontSize;
        label.fontStyle = fontStyle;
        label.color = color;
        label.text = text;
        label.alignment = TextAnchor.MiddleCenter;
        label.horizontalOverflow = HorizontalWrapMode.Overflow;
        label.verticalOverflow = VerticalWrapMode.Truncate;
        label.raycastTarget = false;
        return label;
    }
}
