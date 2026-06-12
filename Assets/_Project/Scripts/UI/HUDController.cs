using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("HUD Labels")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Text livesText;
    [SerializeField] private Text itemsText;
    [SerializeField] private Text levelText;
    [SerializeField] private Text statusText;

    [Header("Status Timing")]
    [SerializeField] private float levelChangedMessageTime = 1.2f;
    [SerializeField] private float runCompletedMessageTime = 2.2f;

    private float statusTimer;

    public void Configure(Text configuredScoreText, Text configuredLivesText, Text configuredItemsText, Text configuredLevelText, Text configuredStatusText)
    {
        scoreText = configuredScoreText;
        livesText = configuredLivesText;
        itemsText = configuredItemsText;
        levelText = configuredLevelText;
        statusText = configuredStatusText;
    }

    private void OnEnable()
    {
        GameManager.StatsChanged += UpdateHUD;
        GameManager.LevelChanged += UpdateLevelLabel;
        GameManager.RunCompleted += OnRunCompleted;

        if (GameManager.Instance != null)
        {
            UpdateHUD(GameManager.Instance.Score, GameManager.Instance.CurrentLives, GameManager.Instance.CollectedItems);
        }

        if (SceneController.Instance != null)
        {
            UpdateLevelLabel(SceneController.Instance.GetCurrentLevelIndex());
        }
    }

    private void OnDisable()
    {
        GameManager.StatsChanged -= UpdateHUD;
        GameManager.LevelChanged -= UpdateLevelLabel;
        GameManager.RunCompleted -= OnRunCompleted;
    }

    private void Update()
    {
        if (statusText == null || statusTimer <= 0f)
        {
            return;
        }

        statusTimer -= Time.deltaTime;
        if (statusTimer <= 0f)
        {
            statusText.text = string.Empty;
        }
    }

    public void UpdateHUD(int score, int lives, int items)
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }

        if (livesText != null)
        {
            livesText.text = "Lives: " + lives;
        }

        if (itemsText != null)
        {
            itemsText.text = "Items: " + items;
        }
    }

    private void UpdateLevelLabel(int levelIndex)
    {
        if (levelText != null)
        {
            levelText.text = "Level: " + (levelIndex + 1);
        }

        ShowStatus("Level " + (levelIndex + 1), levelChangedMessageTime);
    }

    private void OnRunCompleted(int finalScore)
    {
        ShowStatus("Run complete! Final score: " + finalScore, runCompletedMessageTime);
    }

    private void ShowStatus(string message, float duration)
    {
        if (statusText == null)
        {
            return;
        }

        statusText.text = message;
        statusTimer = Mathf.Max(0.01f, duration);
    }
}
