using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizUI : MonoBehaviour
{
    [Header("Quiz Panel")]
    public GameObject quizPanel;

    [Header("Question Area")]
    public TMP_Text subjectLabelText;
    public TMP_Text questionText;
    public TMP_Text pointsBadgeText;

    [Header("Answers")]
    public Button[] answerButtons;
    public TMP_Text[] answerLabels;
    public Image[] answerBackgrounds;

    [Header("Button Colors")]
    public Color defaultColor = Color.gray;
    public Color correctColor = new Color(0.2f, 0.8f, 0.4f);
    public Color wrongColor = new Color(0.9f, 0.2f, 0.2f);
    public Color revealColor = Color.cyan;

    [Header("Feedback Banner")]
    public GameObject feedbackPanel;
    public Image feedbackPanelImage;
    public Image feedbackIconImage;
    public TMP_Text feedbackTitleText;
    public TMP_Text feedbackSubText;
    public float feedbackDuration = 1.8f;

    [Header("Feedback Colors")]
    public Color feedbackCorrectColor = new Color(0.2f, 0.7f, 0.4f);
    public Color feedbackWrongColor = new Color(0.9f, 0.2f, 0.2f);

    [Header("Feedback Icons")]
    public Sprite correctFeedbackIcon;   // ⭐
    public Sprite wrongFeedbackIcon;     // 💔

    [Header("Player Control")]
    public PlayerController player;

    private int correctIndex = 0;
    private bool answered = false;

    void Start()
    {
        feedbackPanel.SetActive(false);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;
            answerButtons[i].onClick.AddListener(() => OnAnswerSelected(index));
        }
    }

    public void LoadQuestion(string question, string[] options, int correctAnswer, int points, string subject)
    {
        answered = false;
        correctIndex = correctAnswer;

        questionText.text = question;
        pointsBadgeText.text = "+" + points + " pts";
        subjectLabelText.text = subject;

        for (int i = 0; i < options.Length; i++)
        {
            answerLabels[i].text = options[i];
            answerBackgrounds[i].color = defaultColor;
            answerButtons[i].interactable = true;
        }

        
        if (player != null)
            player.SetCanMove(false);
    }

    void OnAnswerSelected(int index)
    {
        if (answered) return;
        answered = true;

        bool isCorrect = (index == correctIndex);

        // تلوين الأزرار
        if (isCorrect)
        {
            answerBackgrounds[index].color = correctColor;
        }
        else
        {
            answerBackgrounds[index].color = wrongColor;
            answerBackgrounds[correctIndex].color = revealColor;
        }

       
        foreach (var btn in answerButtons)
            btn.interactable = false;

       
        ShowFeedback(isCorrect);
    }

    void ShowFeedback(bool isCorrect)
    {
        feedbackPanel.SetActive(true);

       
        feedbackPanelImage.color = isCorrect ? feedbackCorrectColor : feedbackWrongColor;

      
        feedbackIconImage.sprite = isCorrect ? correctFeedbackIcon : wrongFeedbackIcon;
        feedbackIconImage.color = Color.white;

      
        if (isCorrect)
        {
            feedbackTitleText.text = "Correct!";
            feedbackSubText.text = "Keep it up!";
        }
        else
        {
            feedbackTitleText.text = "Wrong!";
            feedbackSubText.text = "Try again!";
        }

        CancelInvoke();
        Invoke(nameof(HideFeedback), feedbackDuration);
    }

    void HideFeedback()
    {
        feedbackPanel.SetActive(false);

       
        if (player != null)
            player.SetCanMove(true);
    }
}