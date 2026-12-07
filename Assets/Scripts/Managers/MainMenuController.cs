using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(GameManager))]
[RequireComponent(typeof(ObjectiveModeController))]
[RequireComponent(typeof(EndlessModeController))]
public class MainMenuController : MonoBehaviour
{
    private GameManager gameManager;
    private ObjectiveModeController objectiveModeController;
    private EndlessModeController endlessModeController;
    private Canvas menuCanvas;
    private Sprite uiSprite;

    private void Awake()
    {
        gameManager = GetComponent<GameManager>();
        objectiveModeController = GetComponent<ObjectiveModeController>();
        endlessModeController = GetComponent<EndlessModeController>();

        EnsureEventSystem();
        CreateMenu();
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

    public void StartObjectiveMode()
    {
        objectiveModeController.StartObjectiveSession();
    }

    public void StartEndlessMode()
    {
        endlessModeController.StartEndlessSession();
    }

    private void EnsureEventSystem()
    {
        EventSystem eventSystem = FindAnyObjectByType<EventSystem>();
        if (eventSystem == null)
        {
            GameObject eventSystemObject = new GameObject(
                "EventSystem",
                typeof(EventSystem));
            eventSystem = eventSystemObject.GetComponent<EventSystem>();
        }

        InputSystemUIInputModule inputModule =
            eventSystem.GetComponent<InputSystemUIInputModule>();
        if (inputModule == null)
        {
            inputModule = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
        }

        if (inputModule.actionsAsset == null)
        {
            inputModule.AssignDefaultActions();
        }

        foreach (BaseInputModule otherModule in eventSystem.GetComponents<BaseInputModule>())
        {
            if (otherModule != inputModule)
            {
                otherModule.enabled = false;
            }
        }
    }

    private void CreateMenu()
    {
        GameObject canvasObject = new GameObject(
            "Main Menu Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);

        menuCanvas = canvasObject.GetComponent<Canvas>();
        menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        menuCanvas.sortingOrder = 20;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        uiSprite = Sprite.Create(
            Texture2D.whiteTexture,
            new Rect(0f, 0f, 1f, 1f),
            new Vector2(0.5f, 0.5f));

        RectTransform panel = CreateImage(
            "Menu Panel",
            canvasObject.transform,
            new Color(0.02f, 0.09f, 0.14f, 0.94f),
            Vector2.zero,
            new Vector2(600f, 430f));

        CreateText(
            "Title",
            panel,
            "TINY PREDATORS",
            48,
            FontStyle.Bold,
            new Color(0.38f, 0.9f, 0.91f),
            new Vector2(0f, 130f),
            new Vector2(540f, 72f));

        CreateText(
            "Subtitle",
            panel,
            "Choose your game mode",
            24,
            FontStyle.Normal,
            Color.white,
            new Vector2(0f, 72f),
            new Vector2(500f, 40f));

        CreateButton(
            "Objective Mode Button",
            panel,
            "OBJECTIVE MODE",
            new Color(0.08f, 0.42f, 0.5f, 1f),
            new Vector2(0f, -8f),
            StartObjectiveMode);

        CreateButton(
            "Endless Mode Button",
            panel,
            "ENDLESS MODE",
            new Color(0.13f, 0.34f, 0.4f, 1f),
            new Vector2(0f, -96f),
            StartEndlessMode);

        CreateText(
            "Instructions",
            panel,
            "Choose a mode to begin",
            18,
            FontStyle.Normal,
            new Color(0.68f, 0.8f, 0.84f),
            new Vector2(0f, -174f),
            new Vector2(500f, 32f));
    }

    private void HandleGameStateChanged(GameState state)
    {
        if (menuCanvas != null)
        {
            menuCanvas.gameObject.SetActive(state == GameState.MainMenu);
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
