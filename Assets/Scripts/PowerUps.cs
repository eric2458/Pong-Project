using UnityEngine;

public enum PowerUpType
{
    BallSpeedUp,
    PaddleGrow
}

public class PowerUp : MonoBehaviour
{
    public PowerUpType type;

    [Header("General")]
    public float duration = 5f;

    [Header("Ball Speed Up")]
    public float speedMultiplier = 1.4f;

    [Header("Paddle Grow")]
    public float paddleScaleMultiplier = 1.5f;
    public GameObject leftPaddle;
    public GameObject rightPaddle;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball")) return;

        BallMovement ball = other.GetComponent<BallMovement>();
        if (ball == null) return;

        if (type == PowerUpType.BallSpeedUp)
        {
            ball.ApplyBallSpeedBoost(speedMultiplier, duration);
        }
        else if (type == PowerUpType.PaddleGrow)
        {
            GameObject target = (transform.position.x < 0f) ? leftPaddle : rightPaddle;
            if (target != null)
                ball.ApplyPaddleGrow(target, paddleScaleMultiplier, duration);
        }

        Destroy(gameObject);
    }
}