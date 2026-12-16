using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    MainMenu,
    Playing,
    Paused,
    Victory,
    GameOver
}

public enum GameMode
{
    Objective,
    Endless
}

[DisallowMultipleComponent]
public class GameManager : MonoBehaviour
{
    private static GameMode? pendingRestartMode;
    private static GameMode? pendingSessionMode;

    [SerializeField] private GameState initialState = GameState.Playing;
    [SerializeField] private PlayerHealth playerHealth;

    private GameState currentState;
    private float timeScaleBeforePause = 1f;

    public GameState CurrentState => currentState;
    public PlayerHealth PlayerHealth => playerHealth;
    public event Action<GameState> GameStateChanged;

    private void Awake()
    {
        currentState = initialState;

        if (playerHealth == null)
        {
            playerHealth = FindAnyObjectByType<PlayerHealth>();
        }

        if (currentState == GameState.MainMenu
            || IsTerminalState(currentState)
            || currentState == GameState.Paused)
        {
            timeScaleBeforePause = Time.timeScale > 0f ? Time.timeScale : 1f;
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.PlayerDied += HandlePlayerDied;
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.PlayerDied -= HandlePlayerDied;
        }
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
        {
            return;
        }

        if (currentState == GameState.Playing)
        {
            PauseGame();
        }
        else if (currentState == GameState.Paused)
        {
            ResumeGame();
        }
    }

    private void Start()
    {
        if (pendingSessionMode.HasValue)
        {
            GameMode sessionMode = pendingSessionMode.Value;
            pendingSessionMode = null;
            bool started = sessionMode == GameMode.Objective
                ? GetComponent<ObjectiveModeController>().StartObjectiveSession()
                : GetComponent<EndlessModeController>().StartEndlessSession();

            if (!started)
            {
                Debug.LogError($"Could not start the {sessionMode} session.", this);
            }

            return;
        }

        if (!pendingRestartMode.HasValue)
        {
            return;
        }

        GameMode restartMode = pendingRestartMode.Value;
        pendingRestartMode = null;
        bool restarted = restartMode == GameMode.Objective
            ? GetComponent<ObjectiveModeController>().StartObjectiveSession()
            : GetComponent<EndlessModeController>().StartEndlessSession();

        if (!restarted)
        {
            Debug.LogError($"Could not restart the {restartMode} session.", this);
        }
    }

    public static void QueueSessionStart(GameMode mode)
    {
        pendingRestartMode = null;
        pendingSessionMode = mode;
    }

    public bool StartSession()
    {
        if (currentState != GameState.MainMenu)
        {
            return false;
        }

        Time.timeScale = 1f;
        return ChangeState(GameState.Playing);
    }

    public bool PauseGame()
    {
        if (currentState != GameState.Playing)
        {
            return false;
        }

        timeScaleBeforePause = Time.timeScale > 0f ? Time.timeScale : 1f;
        Time.timeScale = 0f;
        return ChangeState(GameState.Paused);
    }

    public bool ResumeGame()
    {
        if (currentState != GameState.Paused)
        {
            return false;
        }

        Time.timeScale = timeScaleBeforePause > 0f ? timeScaleBeforePause : 1f;
        return ChangeState(GameState.Playing);
    }

    public bool ShowVictory()
    {
        if (currentState != GameState.Playing)
        {
            return false;
        }

        Time.timeScale = 0f;
        return ChangeState(GameState.Victory);
    }

    public bool ShowGameOver()
    {
        if (currentState != GameState.Playing && currentState != GameState.Paused)
        {
            return false;
        }

        Time.timeScale = 0f;
        return ChangeState(GameState.GameOver);
    }

    public bool ReturnToMainMenu()
    {
        if (currentState == GameState.MainMenu)
        {
            return false;
        }

        pendingRestartMode = null;
        pendingSessionMode = null;
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
        return true;
    }

    public bool RestartSession()
    {
        if (currentState == GameState.MainMenu)
        {
            return false;
        }

        ObjectiveModeController objectiveModeController = GetComponent<ObjectiveModeController>();
        if (objectiveModeController.IsObjectiveSession)
        {
            return RestartSession(GameMode.Objective);
        }

        EndlessModeController endlessModeController = GetComponent<EndlessModeController>();
        if (endlessModeController.IsEndlessSession)
        {
            return RestartSession(GameMode.Endless);
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        return true;
    }

    public bool RestartSession(GameMode mode)
    {
        if (currentState == GameState.MainMenu)
        {
            return false;
        }

        pendingRestartMode = mode;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        return true;
    }

    private bool ChangeState(GameState nextState)
    {
        if (currentState == nextState)
        {
            return false;
        }

        currentState = nextState;
        GameStateChanged?.Invoke(currentState);
        return true;
    }

    private void HandlePlayerDied(Fish predator)
    {
        ShowGameOver();
    }

    private static bool IsTerminalState(GameState state)
    {
        return state == GameState.Victory || state == GameState.GameOver;
    }
}
