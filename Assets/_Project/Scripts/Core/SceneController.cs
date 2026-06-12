using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController Instance { get; private set; }

    [Tooltip("Set 3 to 5 level scene names in order: Level_01, Level_02, Level_03...")]
    [SerializeField] private List<string> orderedLevels = new List<string> { "Level_01", "Level_02", "Level_03" };
    [SerializeField] private float difficultyStepPerLevel = 0.2f;

    private const string VirtualLevelIndexKey = "_Project.VirtualLevelIndex";

    public float CurrentDifficultyMultiplier => 1f + (Mathf.Max(0, GetCurrentLevelIndex()) * difficultyStepPerLevel);
    public int LevelCount => orderedLevels.Count;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (orderedLevels.Count == 0)
        {
            orderedLevels = new List<string> { "Level_01", "Level_02", "Level_03" };
        }

        if (orderedLevels.Count < 3 || orderedLevels.Count > 5)
        {
            Debug.LogWarning("SceneController expects 3 to 5 levels for this project.");
        }

        ClampVirtualIndex();
    }

    public int GetCurrentLevelIndex()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        int realIndex = orderedLevels.IndexOf(currentScene);
        if (realIndex >= 0)
        {
            return realIndex;
        }

        return Mathf.Clamp(PlayerPrefs.GetInt(VirtualLevelIndexKey, 0), 0, Mathf.Max(0, orderedLevels.Count - 1));
    }

    public string GetCurrentLevelName()
    {
        int index = GetCurrentLevelIndex();
        if (index < 0 || index >= orderedLevels.Count)
        {
            return "Level";
        }

        return orderedLevels[index];
    }

    public void LoadLevelByIndex(int index)
    {
        if (index < 0 || index >= orderedLevels.Count)
        {
            Debug.LogWarning("Invalid level index.");
            return;
        }

        string sceneName = orderedLevels[index];
        if (CanLoadScene(sceneName))
        {
            PlayerPrefs.SetInt(VirtualLevelIndexKey, index);
            PlayerPrefs.Save();
            SceneManager.LoadScene(sceneName);
            return;
        }

        PlayerPrefs.SetInt(VirtualLevelIndexKey, index);
        PlayerPrefs.Save();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public bool TryLoadNextLevel()
    {
        if (orderedLevels.Count == 0)
        {
            Debug.LogWarning("No levels configured in SceneController.");
            return false;
        }

        int currentIndex = GetCurrentLevelIndex();
        int nextIndex = currentIndex + 1;
        if (nextIndex >= orderedLevels.Count)
        {
            return false;
        }

        LoadLevelByIndex(nextIndex);
        return true;
    }

    public void LoadNextLevel()
    {
        if (!TryLoadNextLevel())
        {
            RestartFromFirstLevel();
        }
    }

    public void RestartCurrentLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RestartFromFirstLevel()
    {
        LoadLevelByIndex(0);
    }

    private bool CanLoadScene(string sceneName)
    {
        return !string.IsNullOrEmpty(sceneName) && Application.CanStreamedLevelBeLoaded(sceneName);
    }

    private void ClampVirtualIndex()
    {
        int clamped = Mathf.Clamp(PlayerPrefs.GetInt(VirtualLevelIndexKey, 0), 0, Mathf.Max(0, orderedLevels.Count - 1));
        PlayerPrefs.SetInt(VirtualLevelIndexKey, clamped);
        PlayerPrefs.Save();
    }
}
