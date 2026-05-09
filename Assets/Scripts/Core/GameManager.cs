using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; }
    public int TotalScore { get; private set; }
    public int Lives { get; private set; }
    public int Health { get; private set; }
    public int Streak { get; private set; }
    public int GemsCollected { get; private set; }
    public int CurrentLevelId { get; private set; }

    private const int MAX_HEALTH = 100;
    private LevelData currentLevelData;

    public event System.Action OnStatsChanged;
    public event System.Action<Question, GemController> OnGemCollected;
    public event System.Action<bool, int> OnAnswered;
    public event System.Action OnLevelComplete;
    public event System.Action OnGameOver;
    public event System.Action OnVictory;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void InitLevel(int levelId)
    {
        CurrentLevelId = levelId;
        currentLevelData = AllLevels.Levels[levelId - 1];
        Score = 0;
        Health = MAX_HEALTH;
        GemsCollected = 0;
        Streak = 0;

        if (levelId == 1)
        {
            Lives = 3;
            TotalScore = 0;
        }

        OnStatsChanged?.Invoke();
    }

    public void CollectGem(Question question, GemController gem)
    {
        OnGemCollected?.Invoke(question, gem);
    }

    public void SubmitAnswer(int chosenIndex, Question question)
    {
        bool isCorrect = (chosenIndex == question.correctIndex);

        if (isCorrect)
        {
            int multiplier = Streak >= 2 ? 2 : 1;
            int pointsEarned = question.points * multiplier;

            Score += pointsEarned;
            TotalScore += pointsEarned;
            Streak++;
            Health = Mathf.Min(MAX_HEALTH, Health + 10);

            OnAnswered?.Invoke(true, pointsEarned);
        }
        else
        {
            Streak = 0;
            Health -= 20;

            OnAnswered?.Invoke(false, 0);

            if (Health <= 0)
            {
                Health = 0;
                Lives--;

                if (Lives <= 0)
                {
                    OnStatsChanged?.Invoke();
                    OnGameOver?.Invoke();
                    return;
                }

                Health = MAX_HEALTH / 2;
            }
        }

        GemsCollected++;
        OnStatsChanged?.Invoke();

        if (currentLevelData != null && GemsCollected >= currentLevelData.gemCount)
        {
            bool isLastLevel = CurrentLevelId >= AllLevels.Levels.Length;
            if (isLastLevel) OnVictory?.Invoke();
            else OnLevelComplete?.Invoke();
        }
    }
}