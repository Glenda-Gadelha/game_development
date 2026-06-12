using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static event Action<int, int, int> StatsChanged;
    public static event Action<int> LevelChanged;
    public static event Action<int> RunCompleted;

    [Header("Player State")]
    [SerializeField] private int startingLives = 3;

    [Header("Scoring")]
    [SerializeField] private int scorePerLevelComplete = 100;
    [SerializeField] private int scoreForCampaignComplete = 500;
    [SerializeField] private bool resetProgressOnGameOver = true;

    private int score;
    private int collectedItems;
    private int currentLives;

    public int Score => score;
    public int CollectedItems => collectedItems;
    public int CurrentLives => currentLives;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        StartNewRun();
    }

    private void Start()
    {
        RefreshHUD();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        int levelIndex = 0;
        if (SceneController.Instance != null)
        {
            levelIndex = Mathf.Max(0, SceneController.Instance.GetCurrentLevelIndex());
        }

        LevelChanged?.Invoke(levelIndex);
        RefreshHUD();
    }

    public void StartNewRun()
    {
        currentLives = startingLives;
        score = 0;
        collectedItems = 0;
        RefreshHUD();
    }

    public void AddScore(int amount)
    {
        score += Mathf.Max(0, amount);
        RefreshHUD();
    }

    public void AddCollectedItem(int amount = 1)
    {
        collectedItems += Mathf.Max(0, amount);
        RefreshHUD();
    }

    public void SetLives(int lives)
    {
        currentLives = Mathf.Max(0, lives);
        RefreshHUD();
    }

    public bool LoseLife()
    {
        currentLives = Mathf.Max(0, currentLives - 1);
        RefreshHUD();

        if (currentLives <= 0)
        {
            SceneController sceneController = FindObjectOfType<SceneController>();
            if (sceneController != null)
            {
                sceneController.RestartCurrentLevel();
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }

            if (resetProgressOnGameOver)
            {
                StartNewRun();
            }
            else
            {
                currentLives = startingLives;
                RefreshHUD();
            }

            return true;
        }

        return false;
    }

    public void RespawnPlayer(Transform playerTransform, Vector3 respawnPosition)
    {
        if (playerTransform == null)
        {
            return;
        }

        playerTransform.position = respawnPosition;

        Rigidbody2D rb = playerTransform.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }
    }

    public void CompleteLevel()
    {
        AddScore(scorePerLevelComplete);

        SceneController sceneController = FindObjectOfType<SceneController>();
        if (sceneController != null)
        {
            bool loadedNext = sceneController.TryLoadNextLevel();
            if (!loadedNext)
            {
                CompleteRun();
            }
            return;
        }

        CompleteRun();
    }

    private void CompleteRun()
    {
        AddScore(scoreForCampaignComplete);
        RunCompleted?.Invoke(score);

        SceneController sceneController = FindObjectOfType<SceneController>();
        if (sceneController != null)
        {
            sceneController.RestartFromFirstLevel();
        }
    }

    private void RefreshHUD()
    {
        StatsChanged?.Invoke(score, currentLives, collectedItems);

        HUDController hud = FindObjectOfType<HUDController>();
        if (hud != null)
        {
            hud.UpdateHUD(score, currentLives, collectedItems);
        }
    }
}
