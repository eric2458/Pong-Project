using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle : MonoBehaviour
{
    public float speed = 15f;

    private Rigidbody rb;
    private float movement;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Unity 6-compatible input callback
    public void OnMove(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<float>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(0, movement * speed, 0);
    }
}
