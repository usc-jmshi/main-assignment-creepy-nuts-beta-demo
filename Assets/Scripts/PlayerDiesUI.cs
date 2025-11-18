using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerDiesUI : MonoBehaviour
{
    public static PlayerDiesUI Instance { get; private set; }

    // UI Toolkit elements
    private VisualElement container;
    private Label distanceLabel;
    private Label timeLabel;
    private Label scoreLabel;

    private Button mainMenuButton;
    private Button retryButton;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        // Access UIDocument + root
        var root = GetComponent<UIDocument>().rootVisualElement;

        // Query components by name (must match your UXML names)
        container = root.Q<VisualElement>("death-container");

        distanceLabel = root.Q<Label>("distance-value");
        timeLabel = root.Q<Label>("time-value");
        scoreLabel = root.Q<Label>("score-value");

        mainMenuButton = root.Q<Button>("main-menu-btn");
        retryButton = root.Q<Button>("retry-btn");

        // Ensure UI starts hidden
        container.style.display = DisplayStyle.None;

        // Button bindings
        mainMenuButton.clicked += ReturnToMainMenu;
        retryButton.clicked += RestartGame;
    }

    // Show the UI and set data
    public void GameOver(float distance, float time)
    {
        // Stop game
        Time.timeScale = 0f;
        UnityEngine.Cursor.visible = true;
        UnityEngine.Cursor.lockState = CursorLockMode.None;

        // Fill labels
        distanceLabel.text = distance.ToString("0");
        timeLabel.text = time.ToString("0.00");

        // OPTIONAL score calculation (customize or remove)
        float score = distance * 10f;
        if (scoreLabel != null)
            scoreLabel.text = score.ToString("0");

        // Show UI
        container.style.display = DisplayStyle.Flex;
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.Cursor.visible = true;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene("MainMenu");
    }

    public void RestartGame()
    {
        container.style.display = DisplayStyle.None;

        Time.timeScale = 1f;
        UnityEngine.Cursor.visible = false;
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;

        // You were using GameManager.Instance.Restart()
        GameManager.Instance.Restart();
    }
}