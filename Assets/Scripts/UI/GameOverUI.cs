using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Shown when the player loses all lives.
/// </summary>
public class GameOverUI : MonoBehaviour
{
    [Header("Panel")]
    public GameObject panel;

    [Header("Texts")]
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI messageText;

    [Header("Buttons")]
    public Button tryAgainButton;
    public Button mainMenuButton;

    // ─────────────────────────────────────────────────────────────────────────
    void Start()
    {
        panel.SetActive(false);
        messageText.text = "Don't give up - every mistake is a learning opportunity!";

        GameManager.Instance.OnGameOver += Show;

        tryAgainButton.onClick.AddListener(SceneLoader.Instance.RestartCurrentLevel);
        mainMenuButton.onClick.AddListener(SceneLoader.Instance.LoadMainMenu);
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnGameOver -= Show;
    }

    void Show()
    {
        panel.SetActive(true);
        finalScoreText.text = GameManager.Instance.Score.ToString("N0");
    }
}
