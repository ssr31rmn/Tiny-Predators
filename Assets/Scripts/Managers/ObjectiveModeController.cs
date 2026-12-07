using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(GameManager))]
public class ObjectiveModeController : MonoBehaviour
{
    private GameManager gameManager;
    private PlayerGrowth playerGrowth;
    private PlayerController playerController;
    private PlayerHealth playerHealth;
    private bool isObjectiveSession;

    public bool IsObjectiveSession => isObjectiveSession;

    private void Awake()
    {
        gameManager = GetComponent<GameManager>();
    }

    public bool StartObjectiveSession()
    {
        if (!ResolveDependencies() || gameManager.CurrentState != GameState.MainMenu)
        {
            return false;
        }

        isObjectiveSession = true;
        playerGrowth.SizeLevelChanged += HandleSizeLevelChanged;
        gameManager.GameStateChanged += HandleGameStateChanged;

        if (!gameManager.StartSession())
        {
            StopObjectiveSession();
            return false;
        }

        CheckForVictory(playerController.SizeLevel);
        return true;
    }

    private void OnDisable()
    {
        StopObjectiveSession();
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
        }

        if (playerGrowth == null || playerController == null)
        {
            Debug.LogError("ObjectiveModeController requires PlayerGrowth and PlayerController on the Player.", this);
            return false;
        }

        return true;
    }

    private void HandleSizeLevelChanged(int sizeLevel)
    {
        CheckForVictory(sizeLevel);
    }

    private void HandleGameStateChanged(GameState state)
    {
        if (state != GameState.Playing)
        {
            StopObjectiveSession();
        }
    }

    private void CheckForVictory(int sizeLevel)
    {
        if (isObjectiveSession
            && playerHealth.IsAlive
            && sizeLevel >= playerGrowth.MaximumSizeLevel
            && gameManager.CurrentState == GameState.Playing)
        {
            gameManager.ShowVictory();
        }
    }

    private void StopObjectiveSession()
    {
        if (!isObjectiveSession)
        {
            return;
        }

        playerGrowth.SizeLevelChanged -= HandleSizeLevelChanged;
        gameManager.GameStateChanged -= HandleGameStateChanged;
        isObjectiveSession = false;
    }
}
