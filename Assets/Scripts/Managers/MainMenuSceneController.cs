using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(MenuController))]
public class MainMenuSceneController : MonoBehaviour
{
    [SerializeField] private Button arcadeButton;
    [SerializeField] private Button endlessButton;
    [SerializeField] private Button exitButton;

    private void Awake()
    {
        MenuController menuController = GetComponent<MenuController>();
        if (arcadeButton == null || endlessButton == null || exitButton == null)
        {
            Debug.LogError("MainMenuSceneController requires all three menu buttons.", this);
            enabled = false;
            return;
        }

        arcadeButton.onClick.AddListener(menuController.PlayArcadeMode);
        endlessButton.onClick.AddListener(menuController.PlayEndlessMode);
        exitButton.onClick.AddListener(menuController.QuitGame);
    }
}
