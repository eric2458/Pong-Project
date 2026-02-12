using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;

public class BallMovement : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip paddleHitSound;

    [Header("Speed Settings")]
    public float baseSpeed = 8f;
    public float speedIncrease = 0.5f;
    public float maxSpeed = 15f;
    public float curveFactor = 0.5f;

    [Header("UI")]
    public TMP_Text player1ScoreText;
    public TMP_Text player2ScoreText;

    [Header("Game Over UI")]
    public TMP_Text gameOverText;

    private Rigidbody rb;
    private float currentSpeed;

    private int player1Score = 0;
    private int player2Score = 0;

    private const int WIN_SCORE = 5;
    private bool gameOver = false;

    private Coroutine gameOverCoroutine;

    // ✅ NEW: spawner reference
    private PowerUpSpawner powerUpSpawner;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();

        // ✅ NEW: find the spawner in the scene
        powerUpSpawner = FindObjectOfType<PowerUpSpawner>();

        rb.linearDamping = 0f;
        rb.angularDamping = 0.05f;
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        if (gameOverText) gameOverText.gameObject.SetActive(false);

        ResetScores();
        LaunchBall();
    }

    void Update()
    {
        if (gameOver && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            RestartGame();
        }
    }

    void LaunchBall()
    {
        float angle = Random.Range(-30f, 30f);
        Vector3 direction = new Vector3(Random.value < 0.5f ? -1 : 1, Mathf.Sin(angle * Mathf.Deg2Rad), 0);
        rb.linearVelocity = direction.normalized * currentSpeed;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (gameOver) return;

        if (collision.gameObject.CompareTag("Paddle"))
        {
            float directionX = collision.transform.position.x < 0 ? 1 : -1;

            float hitPoint = (transform.position.y - collision.transform.position.y)
                             / collision.collider.bounds.size.y;

            Vector3 newDir = new Vector3(directionX, hitPoint, 0).normalized;
            newDir.y += Random.Range(-curveFactor, curveFactor);

            currentSpeed = Mathf.Min(currentSpeed + speedIncrease, maxSpeed);
            rb.linearVelocity = newDir.normalized * currentSpeed;

            // Sound changes with speed
            if (audioSource && paddleHitSound)
            {
                float speed = rb.linearVelocity.magnitude;
                float t = Mathf.InverseLerp(baseSpeed, maxSpeed, speed);

                audioSource.pitch = Mathf.Lerp(0.9f, 1.3f, t);
                audioSource.volume = Mathf.Lerp(0.5f, 1f, t);

                audioSource.PlayOneShot(paddleHitSound);
            }
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, -rb.linearVelocity.y, 0);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (gameOver) return;

        if (other.CompareTag("LeftGoal"))
        {
            player2Score++;
            HandleScore();
        }
        else if (other.CompareTag("RightGoal"))
        {
            player1Score++;
            HandleScore();
        }
    }

    void HandleScore()
    {
        UpdateScoreUI();

        // if someone won, end game (no spawn)
        if (player1Score >= WIN_SCORE)
        {
            EndGame("Player 1 Wins!");
            return;
        }
        else if (player2Score >= WIN_SCORE)
        {
            EndGame("Player 2 Wins!");
            return;
        }

        // ✅ NEW: every time a round ends (goal), notify spawner
        if (powerUpSpawner != null)
            powerUpSpawner.NotifyRoundComplete();

        ResetBall();
    }

    void EndGame(string message)
    {
        gameOver = true;

        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;

        ShowGameOverUI(message);
    }

    void RestartGame()
    {
        gameOver = false;

        rb.isKinematic = false;

        HideGameOverUI();

        ResetScores();
        ResetBall();
    }

    void ResetBall()
    {
        rb.linearVelocity = Vector3.zero;
        transform.position = Vector3.zero;
        currentSpeed = baseSpeed;

        Invoke(nameof(LaunchBall), 0.5f);
    }

    void ResetScores()
    {
        player1Score = 0;
        player2Score = 0;
        currentSpeed = baseSpeed;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (player1ScoreText) player1ScoreText.text = player1Score.ToString();
        if (player2ScoreText) player2ScoreText.text = player2Score.ToString();
    }

    // =========================
    // POWERUP EFFECTS (called by PowerUp.cs)
    // =========================

    public void ApplyBallSpeedBoost(float multiplier, float duration)
    {
        StartCoroutine(BallSpeedBoostRoutine(multiplier, duration));
    }

    private IEnumerator BallSpeedBoostRoutine(float multiplier, float duration)
    {
        float oldBase = baseSpeed;
        float oldMax = maxSpeed;

        baseSpeed *= multiplier;
        maxSpeed *= multiplier;

        currentSpeed = Mathf.Min(currentSpeed * multiplier, maxSpeed);
        rb.linearVelocity = rb.linearVelocity.normalized * currentSpeed;

        yield return new WaitForSeconds(duration);

        baseSpeed = oldBase;
        maxSpeed = oldMax;
        currentSpeed = Mathf.Min(currentSpeed, maxSpeed);
    }

    public void ApplyPaddleGrow(GameObject paddle, float scaleMultiplier, float duration)
    {
        StartCoroutine(PaddleGrowRoutine(paddle.transform, scaleMultiplier, duration));
    }

    private IEnumerator PaddleGrowRoutine(Transform paddle, float scaleMultiplier, float duration)
    {
        Vector3 original = paddle.localScale;
        paddle.localScale = new Vector3(original.x, original.y * scaleMultiplier, original.z);

        yield return new WaitForSeconds(duration);

        if (paddle != null)
            paddle.localScale = original;
    }

    // =========================
    // GAME OVER UI
    // =========================

    void ShowGameOverUI(string message)
    {
        if (!gameOverText) return;

        gameOverText.gameObject.SetActive(true);
        gameOverText.text = message + "\n<size=60%>Press SPACE to Restart</size>";

        if (gameOverCoroutine != null) StopCoroutine(gameOverCoroutine);
        gameOverCoroutine = StartCoroutine(GameOverAnimation());
    }

    void HideGameOverUI()
    {
        if (!gameOverText) return;

        if (gameOverCoroutine != null) StopCoroutine(gameOverCoroutine);
        gameOverText.gameObject.SetActive(false);
    }

    IEnumerator GameOverAnimation()
    {
        float t = 0f;
        gameOverText.alpha = 0f;
        gameOverText.transform.localScale = Vector3.one * 0.65f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * 4f;
            float eased = Mathf.SmoothStep(0f, 1f, t);

            gameOverText.alpha = eased;
            gameOverText.transform.localScale = Vector3.Lerp(Vector3.one * 0.65f, Vector3.one, eased);

            yield return null;
        }

        while (gameOver)
        {
            float pulse = 1f + Mathf.Sin(Time.unscaledTime * 3f) * 0.03f;
            gameOverText.transform.localScale = Vector3.one * pulse;
            yield return null;
        }
    }
}
