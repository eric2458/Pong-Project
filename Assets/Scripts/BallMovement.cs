using UnityEngine;
using UnityEngine.UI;

public class BallMovement : MonoBehaviour
{
    [Header("Speed Settings")]
    public float baseSpeed = 8f;
    public float speedIncrease = 0.5f;
    public float maxSpeed = 15f;
    public float curveFactor = 0.5f;

    [Header("Field Bounds")]
    public float xBound = 20f;          // horizontal field limit

    [Header("UI Elements")]
    public Text player1ScoreText;
    public Text player2ScoreText;

    private Rigidbody rb;
    private float currentSpeed;

    private int player1Score = 0;
    private int player2Score = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.linearDamping = 0f;
        rb.angularDamping = 0.05f; // allows spin
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.freezeRotation = false; // allow spinning

        currentSpeed = baseSpeed;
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
        Vector3 vel = rb.linearVelocity;

        if (collision.gameObject.CompareTag("Paddle"))
        {
            float directionX = collision.transform.position.x < 0 ? 1 : -1;
            float paddleY = collision.transform.position.y;
            float hitPoint = (transform.position.y - paddleY) / collision.collider.bounds.size.y;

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

    void Update()
    {
        // Check for point scored
        if (transform.position.x < -xBound)
        {
            player2Score++;
            UpdateScoreUI();
            ResetBall();
        }
        else if (transform.position.x > xBound)
        {
            player1Score++;
            UpdateScoreUI();
            ResetBall();
        }
    }

    void ResetBall()
    {
        transform.position = Vector3.zero;
        currentSpeed = baseSpeed;
        LaunchBall();
    }

    void UpdateScoreUI()
    {
        if (player1ScoreText != null)
            player1ScoreText.text = player1Score.ToString();
        if (player2ScoreText != null)
            player2ScoreText.text = player2Score.ToString();
    }
}
