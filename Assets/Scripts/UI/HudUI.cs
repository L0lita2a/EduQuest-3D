using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// In-game HUD — score, streak, health bar, lives, gems, level info, controls hint.
/// Attach to a persistent Canvas in the Level scenes.
/// </summary>
public class HudUI : MonoBehaviour
{
    [Header("Score")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI streakText;      // Hidden when streak < 2

    [Header("Health Bar")]
    public Slider healthBar;
    public Image healthBarFill;        // The fill rect Image

    [Header("Lives — 3 heart Images")]
    public Image[] heartImages;
    public Sprite fullHeartSprite;
    public Sprite emptyHeartSprite;

    [Header("Gems — one Image per gem slot")]
    public Image[] gemIcons;
    public Color gemCollectedColor = new Color(1.00f, 0.84f, 0.00f, 1f);
    public Color gemEmptyColor = new Color(1.00f, 1.00f, 1.00f, 0.25f);

    [Header("Level Info")]
    public TextMeshProUGUI levelNumberText;
    public TextMeshProUGUI levelNameText;
    public TextMeshProUGUI levelSubjectText;

    [Header("Controls Hint")]
    public TextMeshProUGUI controlsText;

    [Header("Level Progress Dots — 4 images")]
    public Image[] levelDots;
    public Color activeDotColor = Color.white;
    public Color inactiveDotColor = new Color(1, 1, 1, 0.2f);

    // ─────────────────────────────────────────────────────────────────────────
    void Start()
    {
        GameManager.Instance.OnStatsChanged += Refresh;

        controlsText.text = "WASD / Arrow Keys — Move\nWalk into gems to collect them!";

        LevelData level = AllLevels.Levels[GameManager.Instance.CurrentLevelId - 1];
        levelNumberText.text = "Level " + GameManager.Instance.CurrentLevelId;
        levelNameText.text = level.name;
        levelSubjectText.text = level.subject;

        // Level progress dots
        for (int i = 0; i < levelDots.Length; i++)
            levelDots[i].color = (i == GameManager.Instance.CurrentLevelId - 1)
                ? activeDotColor : inactiveDotColor;

        Refresh();
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStatsChanged -= Refresh;
    }

    void Refresh()
    {
        // Score
        scoreText.text = GameManager.Instance.Score.ToString("N0");

        // Streak
        int streak = GameManager.Instance.Streak;
        streakText.gameObject.SetActive(streak >= 2);
        if (streak >= 2) streakText.text = streak + "x Streak!";

        // Health bar
        float pct = GameManager.Instance.Health / 100f;
        healthBar.value = pct;
        healthBarFill.color = pct > 0.6f
            ? new Color(0.29f, 0.87f, 0.50f)   // green
            : pct > 0.3f
                ? new Color(0.98f, 0.80f, 0.20f)   // yellow
                : new Color(0.94f, 0.27f, 0.27f);  // red

        // Lives (hearts)
        int lives = GameManager.Instance.Lives;
        for (int i = 0; i < heartImages.Length; i++)
            heartImages[i].sprite = i < lives ? fullHeartSprite : emptyHeartSprite;

        // Gems
        int gems = GameManager.Instance.GemsCollected;
        for (int i = 0; i < gemIcons.Length; i++)
            gemIcons[i].color = i < gems ? gemCollectedColor : gemEmptyColor;
    }
}
