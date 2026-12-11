using UnityEngine;

// Moves the shepherd. Keyboard on the laptop, joystick on the phone.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float speed = 4f;
    public Vector2 joystickInput; // the on-screen joystick will write here

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f; // top-down game
    }

    void FixedUpdate()
    {
        Vector2 input = joystickInput;

        // keyboard for testing in the editor
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        if (x != 0f || y != 0f) input = new Vector2(x, y);

        rb.linearVelocity = input.normalized * speed;
    }
}
