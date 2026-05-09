using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Drives the Main Menu scene.
/// Attach to a root Canvas GameObject in the MainMenu scene.
/// </summary>
public class MainMenuUI : MonoBehaviour
{
    [Header("Title")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI subtitleText;
    public TextMeshProUGUI descriptionText;

    [Header("Start Button")]
    public Button startButton;
    public TextMeshProUGUI startButtonText;

    [Header("Level Preview Cards (4 panels)")]
    public GameObject[] levelCards;
    public TextMeshProUGUI[] cardNameTexts;
    public TextMeshProUGUI[] cardSubjectTexts;
    public Image[] cardBackgrounds;

    [Header("How-to-Play")]
    public TextMeshProUGUI controlsHintText;

    // ─────────────────────────────────────────────────────────────────────────
    void Start()
    {
        // Title
        titleText.text = "EduQuest";
        subtitleText.text = "Learn. Explore. Conquer!";
        descriptionText.text = "Collect gems, answer questions, and level up\nyour knowledge across 4 exciting worlds!";
        startButtonText.text = "Start Adventure!";

        // Controls hint
        controlsHintText.text =
            "WASD / Arrow Keys to move     " +
            "Walk into gems to trigger questions     " +
            "Answer correctly to earn points";

        // Level cards
        string[] cardNames = { "Math Kingdom", "Science Caves", "Word Wonderland", "World Explorer" };
        string[] cardSubjects = { "Mathematics", "Science", "Language Arts", "Geography" };
        Color[] cardColors = {
            new Color(0.29f, 0.87f, 0.50f, 0.15f),
            new Color(0.38f, 0.65f, 0.98f, 0.15f),
            new Color(0.96f, 0.44f, 0.71f, 0.15f),
            new Color(0.98f, 0.57f, 0.19f, 0.15f)
        };

        for (int i = 0; i < levelCards.Length && i < 4; i++)
        {
            if (cardNameTexts.Length > i) cardNameTexts[i].text = cardNames[i];
            if (cardSubjectTexts.Length > i) cardSubjectTexts[i].text = cardSubjects[i];
            if (cardBackgrounds.Length > i) cardBackgrounds[i].color = cardColors[i];
        }

        startButton.onClick.AddListener(OnStartClicked);
    }

    void OnStartClicked()
    {
        SceneLoader.Instance.LoadLevel(1);
    }
}
