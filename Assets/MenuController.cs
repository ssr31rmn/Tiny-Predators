using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [SerializeField] private string arcadeSceneName = "Level-1";
    [SerializeField] private string endlessSceneName = "Level-2";

    private bool isLoadingScene;

    private void Awake()
    {
        isLoadingScene = false;
    }

    public void PlayArcadeMode()
    {
        LoadGame(GameMode.Objective, arcadeSceneName);
    }

    public void PlayEndlessMode()
    {
        LoadGame(GameMode.Endless, endlessSceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void LoadGame(GameMode mode, string sceneName)
    {
        if (isLoadingScene)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(sceneName)
            || !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                $"Cannot load scene '{sceneName}'. Add it to Build Settings and check its name.",
                this);
            return;
        }

        GameManager.QueueSessionStart(mode);
        Time.timeScale = 1f;
        isLoadingScene = true;
        SceneManager.LoadSceneAsync(sceneName);
    }
}