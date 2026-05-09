using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadLevel(int levelId)
    {
        Time.timeScale = 1f;
        GameManager.Instance.InitLevel(levelId);
        SceneManager.LoadScene("Level" + levelId);
    }

    public void LoadNextLevel()
    {
        LoadLevel(GameManager.Instance.CurrentLevelId + 1);
    }

    public void RestartCurrentLevel()
    {
        LoadLevel(GameManager.Instance.CurrentLevelId);
    }
}