using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;

    [Header("World Bounds")]
    public Vector3 minBounds = new Vector3(-12f, 0.5f, -14f);
    public Vector3 maxBounds = new Vector3(12f, 0.5f, 6f);

    [Header("Bob")]
    public float bobAmplitude = 0.05f;
    public float bobFrequency = 3f;

    private Rigidbody rb;
    private bool canMove = true;
    private float baseY;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.useGravity = false;
        baseY = transform.position.y;
    }

    void Start()
    {
        gameObject.tag = "Player";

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

    void FixedUpdate()
    {
        if (!canMove) return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 dir = new Vector3(h, 0f, v).normalized;
        Vector3 newPos = rb.position + dir * moveSpeed * Time.fixedDeltaTime;

        newPos.x = Mathf.Clamp(newPos.x, minBounds.x, maxBounds.x);
        newPos.z = Mathf.Clamp(newPos.z, minBounds.z, maxBounds.z);
        newPos.y = baseY + Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;

        rb.MovePosition(newPos);

        if (dir != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(dir),
                15f * Time.fixedDeltaTime
            );
        }
    }

    void HandleGemCollected(Question q, GemController gem)
    {
        SetCanMove(false);
    }

    void HandleAnswered(bool ok, int points)
    {
        SetCanMove(true);
    }

    void HandleLevelComplete()
    {
        SetCanMove(false);
    }

    void HandleGameOver()
    {
        SetCanMove(false);
    }

    void HandleVictory()
    {
        SetCanMove(false);
    }

    public void SetCanMove(bool value)
    {
        canMove = value;
    }
}