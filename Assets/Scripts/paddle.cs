using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle : MonoBehaviour
{
    public float speed = 15f;

    [Header("Walls")]
    public Collider topWall;
    public Collider bottomWall;

    private Rigidbody rb;
    private float movement;
    private Collider paddleCollider;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        paddleCollider = GetComponent<Collider>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<float>();
    }

    void FixedUpdate()
    {
        Vector3 pos = rb.position;
        pos.y += movement * speed * Time.fixedDeltaTime;

        // Calculate paddle half height
        float halfPaddle = paddleCollider.bounds.extents.y;

        // Calculate allowed bounds based on walls
        float maxY = topWall.bounds.min.y - halfPaddle;
        float minY = bottomWall.bounds.max.y + halfPaddle;

        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        rb.MovePosition(pos);
    }
}
