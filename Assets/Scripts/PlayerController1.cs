using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController1 : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float fall = 0f;
    public int maxJump = 2;
    private int jumpCount = 0;
    private bool isGrounded = false;

    [SerializeField] private Animator anim;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float move = 0f;

        if (Keyboard.current.aKey.isPressed)
        {
            move = -1f;
            transform.localScale = new Vector3(-2f, 2f, 2f);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            move = 1f;
            transform.localScale = new Vector3(2f, 2f, 2f);
        }

        anim.SetBool("isRunning", move != 0);

        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);

        // กระโดด (จำกัด 3 ครั้ง)
        if (Keyboard.current.wKey.wasPressedThisFrame && jumpCount < maxJump)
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
            isGrounded = true;
            jumpCount = 0;              // ⭐ รีเซ็ตกระโดด
            anim.SetBool("isFall", false);
        }
    }


}
