using System;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(GameManager))]
public class EndlessModeController : MonoBehaviour
{
    private GameManager gameManager;
    private PlayerHealth playerHealth;
    private ScoreManager scoreManager;
    private bool isEndlessSession;

    public int FinalScore { get; private set; }
    public bool HasFinalScore { get; private set; }
    public bool IsEndlessSession => isEndlessSession;
    public event Action<int> FinalScoreRecorded;

    private void Awake()
    {
        gameManager = GetComponent<GameManager>();
    }

    public bool StartEndlessSession()
    {
        if (!ResolveDependencies()
            || gameManager.CurrentState != GameState.MainMenu
            || !playerHealth.IsAlive)
        {
            return false;
        }

        FinalScore = 0;
        HasFinalScore = false;
        isEndlessSession = true;
        gameManager.GameStateChanged += HandleGameStateChanged;
        playerHealth.PlayerDied += HandlePlayerDied;

        if (!gameManager.StartSession())
        {
            StopEndlessSession();
            return false;
        }

        scoreManager.ResetScore();
        return true;
    }

    private void OnDisable()
    {
        StopEndlessSession();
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
            Debug.LogError("EndlessModeController requires a PlayerHealth reference on GameManager.", this);
            return false;
        }

        if (scoreManager == null)
        {
            scoreManager = playerHealth.GetComponent<ScoreManager>();
        }

        if (scoreManager == null)
        {
            Debug.LogError("EndlessModeController requires a ScoreManager on the Player.", this);
            return false;
        }

        return true;
    }

    private void HandleGameStateChanged(GameState state)
    {
        if (state == GameState.GameOver)
        {
            RecordFinalScore();
        }
        else if (state == GameState.Victory || state == GameState.MainMenu)
        {
            StopEndlessSession();
        }
    }

    private void HandlePlayerDied(Fish predator)
    {
        RecordFinalScore();
    }

    private void RecordFinalScore()
    {
        if (!isEndlessSession || HasFinalScore)
        {
            return;
        }

        FinalScore = scoreManager.CurrentScore;
        HasFinalScore = true;
        StopEndlessSession();
        FinalScoreRecorded?.Invoke(FinalScore);
    }

    private void StopEndlessSession()
    {
        if (!isEndlessSession)
        {
            return;
        }

        gameManager.GameStateChanged -= HandleGameStateChanged;
        playerHealth.PlayerDied -= HandlePlayerDied;
        isEndlessSession = false;
    }
}
