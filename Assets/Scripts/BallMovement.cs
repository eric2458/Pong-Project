using UnityEngine;
using TMPro;

public class BallMovement : MonoBehaviour
{
    [Header("Speed Settings")]
    public float baseSpeed = 8f;
    public float speedIncrease = 0.5f;
    public float maxSpeed = 15f;
    public float curveFactor = 0.5f;

    [Header("UI")]
    public TMP_Text player1ScoreText;
    public TMP_Text player2ScoreText;

    private Rigidbody rb;
    private float currentSpeed;

    private int player1Score = 0;
    private int player2Score = 0;

    private const int WIN_SCORE = 3;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.linearDamping = 0f;
        rb.angularDamping = 0.05f;
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.freezeRotation = false;

        ResetScores();
        LaunchBall();
    }

    void LaunchBall()
    {
        float angle = Random.Range(-30f, 30f);
        Vector3 direction = new Vector3(Random.value < 0.5f ? -1 : 1, Mathf.Sin(angle * Mathf.Deg2Rad), 0);
        rb.linearVelocity = direction.normalized * currentSpeed;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            float directionX = collision.transform.position.x < 0 ? 1 : -1;

            float hitPoint = (transform.position.y - collision.transform.position.y)
                             / collision.collider.bounds.size.y;

            Vector3 newDir = new Vector3(directionX, hitPoint, 0).normalized;
            newDir.y += Random.Range(-curveFactor, curveFactor);

            currentSpeed = Mathf.Min(currentSpeed + speedIncrease, maxSpeed);
            rb.linearVelocity = newDir.normalized * currentSpeed;
        }

        if (collision.gameObject.CompareTag("Wall"))
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, -rb.linearVelocity.y, 0);
        }
    }

    void OnTriggerEnter(Collider other)
    {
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

        if (player1Score >= WIN_SCORE)
        {
            Debug.Log("Game Over, Left Paddle Wins");
            ResetGame();
        }
        else if (player2Score >= WIN_SCORE)
        {
            Debug.Log("Game Over, Right Paddle Wins");
            ResetGame();
        }
        else
        {
            ResetBall();
        }
    }

    void ResetBall()
    {
        rb.linearVelocity = Vector3.zero;
        transform.position = Vector3.zero;
        currentSpeed = baseSpeed;

        Invoke(nameof(LaunchBall), 0.5f);
    }

    void ResetGame()
    {
        ResetScores();
        ResetBall();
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
        if (player1ScoreText)
            player1ScoreText.text = player1Score.ToString();

        if (player2ScoreText)
            player2ScoreText.text = player2Score.ToString();
    }
}
