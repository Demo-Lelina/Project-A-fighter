using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController2 : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float move = 0f;

        if (Keyboard.current.leftArrowKey.isPressed)
            move = -1f;
        else if (Keyboard.current.rightArrowKey.isPressed)
            move = 1f;

        rb.velocity = new Vector2(move * moveSpeed, rb.velocity.y);

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }
}
