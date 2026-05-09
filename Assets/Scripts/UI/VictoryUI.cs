using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Shown when the player completes all 4 levels.
/// </summary>
public class VictoryUI : MonoBehaviour
{
    [Header("Panel")]
    public GameObject panel;

    [Header("Texts")]
    public TextMeshProUGUI totalScoreText;
    public TextMeshProUGUI congratsText;

    [Header("Buttons")]
    public Button playAgainButton;

    // ─────────────────────────────────────────────────────────────────────────
    void Start()
    {
        panel.SetActive(false);
        congratsText.text = "Amazing! You completed all 4 worlds of EduQuest!\nYou are a true Knowledge Champion!";

        GameManager.Instance.OnVictory += Show;

        playAgainButton.onClick.AddListener(SceneLoader.Instance.LoadMainMenu);
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnVictory -= Show;
    }

    void Show()
    {
        panel.SetActive(true);
        totalScoreText.text = GameManager.Instance.TotalScore.ToString("N0");
    }
}
