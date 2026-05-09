using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Shown when the player collects all gems in a level.
/// Displays score, gems, and navigation buttons.
/// </summary>
public class LevelCompleteUI : MonoBehaviour
{
    [Header("Panel")]
    public GameObject panel;

    [Header("Info Texts")]
    public TextMeshProUGUI levelNameText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gemsText;

    [Header("Buttons")]
    public Button nextLevelButton;      // Hidden on the last level
    public Button mainMenuButton;

    // ─────────────────────────────────────────────────────────────────────────
    void Start()
    {
        panel.SetActive(false);
        GameManager.Instance.OnLevelComplete += Show;

        nextLevelButton.onClick.AddListener(SceneLoader.Instance.LoadNextLevel);
        mainMenuButton.onClick.AddListener(SceneLoader.Instance.LoadMainMenu);
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnLevelComplete -= Show;
    }

    void Show()
    {
        panel.SetActive(true);

        LevelData level = AllLevels.Levels[GameManager.Instance.CurrentLevelId - 1];
        levelNameText.text = level.name;
        scoreText.text = GameManager.Instance.Score.ToString("N0");
        gemsText.text = GameManager.Instance.GemsCollected + " / " + level.gemCount;

        bool isLastLevel = GameManager.Instance.CurrentLevelId >= AllLevels.Levels.Length;
        nextLevelButton.gameObject.SetActive(!isLastLevel);
    }
}
