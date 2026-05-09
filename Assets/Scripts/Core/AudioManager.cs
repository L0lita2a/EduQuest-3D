using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("SFX Clips")]
    public AudioClip gemCollectClip;
    public AudioClip correctAnswerClip;
    public AudioClip wrongAnswerClip;
    public AudioClip levelCompleteClip;
    public AudioClip gameOverClip;
    public AudioClip victoryClip;

    [Header("Background Music")]
    public AudioClip bgMusicClip;
    [Range(0f, 1f)] public float musicVolume = 0.35f;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;

    private AudioSource sfxSource;
    private AudioSource musicSource;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.volume = sfxVolume;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.volume = musicVolume;
    }

    void Start()
    {
        if (bgMusicClip != null)
        {
            musicSource.clip = bgMusicClip;
            musicSource.Play();
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGemCollected += HandleGemCollected;
            GameManager.Instance.OnAnswered += HandleAnswered;
            GameManager.Instance.OnLevelComplete += HandleLevelComplete;
            GameManager.Instance.OnGameOver += HandleGameOver;
            GameManager.Instance.OnVictory += HandleVictory;
        }
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGemCollected -= HandleGemCollected;
            GameManager.Instance.OnAnswered -= HandleAnswered;
            GameManager.Instance.OnLevelComplete -= HandleLevelComplete;
            GameManager.Instance.OnGameOver -= HandleGameOver;
            GameManager.Instance.OnVictory -= HandleVictory;
        }
    }

    void HandleGemCollected(Question q, GemController gem)
    {
        PlaySFX(gemCollectClip);
    }

    void HandleAnswered(bool ok, int points)
    {
        PlaySFX(ok ? correctAnswerClip : wrongAnswerClip);
    }

    void HandleLevelComplete()
    {
        PlaySFX(levelCompleteClip);
    }

    void HandleGameOver()
    {
        PlaySFX(gameOverClip);
    }

    void HandleVictory()
    {
        PlaySFX(victoryClip);
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip, sfxVolume);
    }
}