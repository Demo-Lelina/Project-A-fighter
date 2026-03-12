using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerActionWave : MonoBehaviour
{
    public enum PlayerType
    {
        Player1,
        Player2
    }

    [Header("Player")]
    public PlayerType playerType;

    [Header("Character Data")]
    public CharacterData characterData;

    [SerializeField] private Animator anim;

    [Header("Combo")]
    public float comboWindow = 0.6f;
    public int maxCombo = 3;

    private int comboStep = 0;
    private float comboTimer = 0f;
    private bool canAcceptInput = true;
    private bool canUltimate;
    private bool comboQueued = false;

    [SerializeField] private AttackHitboxWave Hitbox;

    private PlayerControllerWave1 playerController;

    private float originalGravityScale = 1f;

    [Header("Movement Control")]
    public bool canMove = true;
    public bool canRotate = true;
    public bool isTransform = false;

    [Header("Ground Check")]
    public bool hasTouchedGround = false;

    [Header("Transform")]
    public float transformDuration = 5f;

    [Header("Transform Cooldown")]
    public float transformCooldown = 10f;
    private bool transformOnCooldown = false;

    Coroutine transformRoutine;

    [Header("Cooldown")]
    public float comboCooldown = 0.8f;
    private bool isOnCooldown = false;

    // =========================
    // HEAVY ATTACK
    // =========================

    [Header("Heavy Attack Cooldown")]
    public float heavyAttackCooldown = 5f;
    private bool heavyAttackOnCooldown = false;

    // =========================

    [Header("Projectile")]
    public GameObject projectilePrefab;
    public Transform projectileSpawnPoint;

    void Start()
    {
        anim = GetComponent<Animator>();
        playerController = GetComponent<PlayerControllerWave1>();

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
            originalGravityScale = rb.gravityScale;
    }

    void Update()
    {
            // เช็คแตะพื้นครั้งแรก
        if (playerController != null && playerController.IsGrounded)
        {
            hasTouchedGround = true;
        }

        // Ultimate
        if (UltimateKeyPressed() && canUltimate)
        {
            Ultimate();
            return;
        }

        // =========================
        // HEAVY ATTACK
        // =========================

        if (HeavyAttackKeyPressed() && !heavyAttackOnCooldown)
        {
            if (comboStep > 0)
                ResetCombo();

            HeavyAttack();
            return;
        }

        // =========================
        // Transform
        // =========================

        if (TransformAttackKeyPressed() && !isOnCooldown && !transformOnCooldown && !isTransform) 
        {
            if (comboStep > 0)
                ResetCombo();

            Transform();
            return;
        }

        
        bool TransformAttackKeyPressed()
    {
        if (playerType == PlayerType.Player1)
            return Keyboard.current.sKey.isPressed &&
            Keyboard.current.fKey.wasPressedThisFrame;

        if (playerType == PlayerType.Player2)
            return Keyboard.current.downArrowKey.isPressed &&
            Keyboard.current.numpad1Key.wasPressedThisFrame;

        return false;
    }
        // Attack
        if (AttackKeyPressed() && !isOnCooldown)
        {
            if (canAcceptInput)
                Attack();
            else
                comboQueued = true;
        }

        if (comboStep > 0)
        {
            comboTimer += Time.deltaTime;

            if (comboTimer > comboWindow)
                ResetCombo();
        }
    }

    bool AttackKeyPressed()
    {
        if (playerType == PlayerType.Player1)
            return Keyboard.current.fKey.wasPressedThisFrame;

        if (playerType == PlayerType.Player2)
            return Keyboard.current.numpad1Key.wasPressedThisFrame;

        return false;
    }

    bool HeavyAttackKeyPressed()
    {
        return false;
    }

    bool UltimateKeyPressed()
    {
        if (playerType == PlayerType.Player1)
            return Keyboard.current.hKey.wasPressedThisFrame;

        return false;
    }

    void Ultimate()
    {
        comboQueued = false;
        comboStep = 0;
        comboTimer = 0f;
        canUltimate = false;

        anim.SetTrigger("isUltimate");
    }

    void Attack()
    {
        if (characterData == null) return;

        if (playerController != null && playerController.isBlocking)
            return;

        canAcceptInput = false;
        comboTimer = 0f;
        comboStep++;

        Hitbox.ResetDamage();
        Hitbox.isHeavyAttack = false;

        if (comboStep == 1)
        {
            Hitbox.damage = characterData.combo1Damage;

            if (isTransform)
            {
                anim.SetTrigger("isTransformAttack");
            }
            else
            {
                anim.SetTrigger("isAttack1");
                ShootProjectile();
            }
        }
    }

    // =========================
    // HEAVY ATTACK
    // =========================

    void HeavyAttack()
    {
        if (characterData == null) return;

        Hitbox.ResetDamage();
        Hitbox.damage = characterData.heavyDamage;
        Hitbox.isHeavyAttack = true;

        canMove = false;
        canRotate = false;

        heavyAttackOnCooldown = true;
        Invoke(nameof(ResetHeavyAttackCooldown), heavyAttackCooldown);

        anim.SetTrigger("isHeavyAttack");
    }

    void ResetHeavyAttackCooldown()
    {
        heavyAttackOnCooldown = false;
    }

    // =========================

    void ShootProjectile()
    {
        if (projectilePrefab == null) return;

        GameObject proj = Instantiate(
            projectilePrefab,
            projectileSpawnPoint.position,
            Quaternion.identity
        );

        Vector2 dir = transform.localScale.x > 0 ? Vector2.right : Vector2.left;

        Vector3 scale = proj.transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(dir.x);
        proj.transform.localScale = scale;

        ProjectileWave wave = proj.GetComponent<ProjectileWave>();

        if (wave != null)
        {
            SmashDamageSystem owner = GetComponent<SmashDamageSystem>();
            wave.Init(characterData.heavyDamage, true, dir, owner);
        }
    }

    void Transform()
    {
        if (characterData == null || playerController == null) return;

        if (transformOnCooldown) return;

        isTransform = true;
        transformOnCooldown = true;

        playerController.jumpForce = 12f;
        playerController.maxJump = int.MaxValue;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, playerController.jumpForce);

        anim.SetBool("isTransform", true);

        if (transformRoutine != null)
            StopCoroutine(transformRoutine);

        transformRoutine = StartCoroutine(TransformTimer());

        StartCoroutine(TransformCooldown());
    }

    IEnumerator TransformCooldown()
    {
        yield return new WaitForSeconds(transformCooldown);
        transformOnCooldown = false;
    }

    IEnumerator TransformTimer()
    {
        yield return new WaitForSeconds(transformDuration);
        EndTransform();
    }

    void EndTransform()
    {
        isTransform = false;
        hasTouchedGround = false;
        playerController.jumpForce = 18f;
        playerController.maxJump = 2;

        anim.SetBool("isTransform", false);

        canMove = false;
        canRotate = false;

        StartCoroutine(CanRun());
    }

    IEnumerator CanRun()
    {
        yield return new WaitUntil(() => playerController.IsGrounded);
        yield return new WaitForSeconds(0.7f);

        canMove = true;
        canRotate = true;
    }

    public void EndAttack()
    {
        Hitbox.isHeavyAttack = false;
        Hitbox.ResetDamage();

        canUltimate = true;
        canAcceptInput = true;

        canMove = true;
        canRotate = true;

        if (comboQueued && comboStep < maxCombo)
        {
            comboQueued = false;
            Attack();
        }
        else if (comboStep >= maxCombo)
        {
            ResetCombo();
        }
    }

    public void ResetCombo()
    {
        comboStep = 0;
        comboTimer = 0f;
        comboQueued = false;

        Hitbox.ResetDamage();

        StartCoroutine(ComboCooldownRoutine());
    }

    IEnumerator ComboCooldownRoutine()
    {
        isOnCooldown = true;
        canAcceptInput = false;

        yield return new WaitForSeconds(comboCooldown);

        canAcceptInput = true;
        isOnCooldown = false;
    }

    // ===== Hitbox =====

    [Header("Hitbox")]
    public GameObject attackHitbox;

    public void EnableHitbox()
    {
        if (attackHitbox != null)
            attackHitbox.SetActive(true);
    }

    public void DisableHitbox()
    {
        if (attackHitbox != null)
            attackHitbox.SetActive(false);
    }

    public void ResetState()
    {
        canMove = true;
        canRotate = true;
        canAcceptInput = true;
        canUltimate = false;
        hasTouchedGround = false;
        isTransform = false;

        comboStep = 0;
        comboTimer = 0f;
        comboQueued = false;

        if (Hitbox != null)
            Hitbox.ResetDamage();

        if (playerController != null)
        {
            playerController.jumpForce = 18f;
            playerController.maxJump = 2;
        }

        anim.SetBool("isTransform", false);
    }
}