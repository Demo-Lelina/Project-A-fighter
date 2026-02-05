using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController2 : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float fall = 0f;
    public int maxJump = 2;
    private int jumpCount = 0;

    [SerializeField] private Animator anim;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float move = 0f;

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            move = -1f;
            transform.localScale = new Vector3(-2f, 2f, 2f);
        }
        else if (Keyboard.current.rightArrowKey.isPressed)
        {
            move = 1f;
            transform.localScale = new Vector3(2f, 2f, 2f);
        }

        anim.SetBool("isRunning", move != 0);

        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);

        // กระโดด (จำกัด 3 ครั้ง)
        if (Keyboard.current.upArrowKey.wasPressedThisFrame && jumpCount < maxJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpCount++;

            anim.SetBool("isFall", false);
        }

        // ตรวจจับการตก
        if (rb.linearVelocity.y < fall)
        {
            anim.SetBool("isFall", true);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpCount = 0;              // ⭐ รีเซ็ตกระโดด
            anim.SetBool("isFall", false);
        }
    }


}
