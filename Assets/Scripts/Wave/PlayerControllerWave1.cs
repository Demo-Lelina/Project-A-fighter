using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerWave1 : MonoBehaviour
{
    [Header("Move")]
    public float moveSpeed = 8f;
    public float Sizep = 2.5f;

    [Header("Effects")]
    public ParticleSystem Dust;
    ParticleSystem.EmissionModule dustEmission;

    [Header("Jump")]
    public float jumpForce = 18f;
    public int maxJump = 2;
    private int jumpCount = 0;

    [Header("Fall")]
    public float fallThreshold = -0.1f;

    [SerializeField] private Animator anim;
    [SerializeField] private SmashDamageSystem HitTake;
    private Rigidbody2D rb;

    private PlayerActionWave playerAction;

    private bool isGrounded = false;
    public bool IsGrounded => isGrounded;
    // ตัวแปรสำหรับจัดการเสียง
    private Audio_MainGame audioManager;

    [HideInInspector] public bool isBlocking = false;
    [HideInInspector] public bool isKnockback = false;
    [HideInInspector] public bool blockBroken = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerAction = GetComponent<PlayerActionWave>();

        if (Dust != null)
        {
            dustEmission = Dust.emission;
            dustEmission.enabled = false;
        }


        // หา Audio_MainGame ในฉากเพื่อใช้เล่นเสียงต่างๆ
        audioManager = FindObjectOfType<Audio_MainGame>();

    }

    void LateUpdate()
    {
         if (Dust != null)
        {
            if (isGrounded && Mathf.Abs(rb.linearVelocity.x) > 0.1f)
            {
                dustEmission.enabled = true;
            }
            else
            {
                dustEmission.enabled = false;
            }
        }
        if (isKnockback) return;

        float move = 0f;

        if (playerAction.canRotate)
        {
            if (Keyboard.current.aKey.isPressed)
            {
                move = -1f;
                transform.localScale = new Vector3(-Sizep, Sizep, Sizep);
            }
            else if (Keyboard.current.dKey.isPressed)
            {
                move = 1f;
                transform.localScale = new Vector3(Sizep, Sizep, Sizep);
            }
        }

        if (!playerAction.canMove) move = 0f;

        // BLOCK
        if (Keyboard.current.gKey.isPressed && !blockBroken)
        {            
            isBlocking = true;
        }
        else
        {
            isBlocking = false;
        }

        anim.SetBool("isBlock", isBlocking);

        if (isBlocking)
            move = 0f;

        anim.SetBool("isRunning", move != 0);

        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);

        if (Keyboard.current.wKey.wasPressedThisFrame && jumpCount < maxJump && !isBlocking)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpCount++;
            isGrounded = false;
            // เสียงกระโดด
            audioManager.JumpSound();
        }

        anim.SetBool("isFall", !isGrounded && rb.linearVelocity.y < fallThreshold);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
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

