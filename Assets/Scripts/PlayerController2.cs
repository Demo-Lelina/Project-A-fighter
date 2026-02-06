using System.Drawing;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController2 : MonoBehaviour
{
    [Header("Move")]
    public float moveSpeed = 5f;
    public float Sizep = 3f;
    [Header("Jump")]
    public float jumpForce = 10f;
    public int maxJump = 2;
    private int jumpCount = 0;

    [Header("Fall")]
    public float fallThreshold = -0.1f;

    [SerializeField] private Animator anim;
    private Rigidbody2D rb;

    private bool isGrounded = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void LateUpdate()
    {
        float move = 0f;

        // Move + Flip
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            move = -1f;
            transform.localScale = new Vector3(-Sizep, Sizep, Sizep);
        }
        else if (Keyboard.current.rightArrowKey.isPressed)
        {
            move = 1f;
            transform.localScale = new Vector3(Sizep, Sizep, Sizep);
        }

        anim.SetBool("isRunning", move != 0);
        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);

        // Jump
        if (Keyboard.current.upArrowKey.wasPressedThisFrame && jumpCount < maxJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpCount++;
            isGrounded = false;
        }

        // Fall (เฉพาะตอนลอย)
        anim.SetBool("isFall", !isGrounded && rb.linearVelocity.y < fallThreshold);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // นับเฉพาะพื้นจริง ๆ
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            jumpCount = 0;
            anim.SetBool("isFall", false);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
