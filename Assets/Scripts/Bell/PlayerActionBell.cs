using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerActionBell : MonoBehaviour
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

    [SerializeField] private AttackHitboxBell Hitbox;
    [SerializeField] private SmashDamageSystem Stun;

    [Header("Movement Control")]
    public bool canMove = true;
    public bool canRotate = true;

    [Header("Cooldown")]
    public float comboCooldown = 0.8f;
    private bool isOnCooldown = false;

    [Header("Heavy Attack Cooldown")]
    public float heavyAttackCooldown = 5f;
    private bool heavyAttackOnCooldown = false;

    void Start()
    {
        canUltimate = false;
        anim = GetComponent<Animator>();
    }

    void Update()
    {

        // ===== Ultimate =====
        if (UltimateKeyPressed() && canUltimate)
        {
            Ultimate();
            return;
        }

        // ===== Heavy Attack =====
        if (HeavyAttackKeyPressed() && !isOnCooldown && !heavyAttackOnCooldown)
        {
            if (comboStep > 0)
            {
                ResetCombo();
            }
            HeavyAttack();
            return;
        }

        // ===== Combo Attack =====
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

    // ===== ปุ่ม =====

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
        if (playerType == PlayerType.Player1)
            return Keyboard.current.sKey.isPressed &&
                   Keyboard.current.fKey.wasPressedThisFrame;

        if (playerType == PlayerType.Player2)
            return Keyboard.current.downArrowKey.isPressed &&
                   Keyboard.current.numpad1Key.wasPressedThisFrame;

        return false;
    }

    bool UltimateKeyPressed()
    {
        if (playerType == PlayerType.Player1)
            return Keyboard.current.hKey.wasPressedThisFrame;

        return false;
    }

    // ===== Ultimate =====

    void Ultimate()
    {
        comboQueued = false;
        comboStep = 0;
        comboTimer = 0f;
        canUltimate = false;

        anim.SetTrigger("isUltimate");
    }

    // ===== Combo Attack =====

    void Attack()
    {
        if (characterData == null) return;

        canAcceptInput = false;
        comboTimer = 0f;
        comboStep++;

        Hitbox.ResetDamage();
        Hitbox.isHeavyAttack = false;

        if (comboStep == 1)
        {
            Hitbox.damage = characterData.combo1Damage;
            anim.SetTrigger("isAttack1");
        }
        else if (comboStep == 2)
        {
            Hitbox.damage = characterData.combo2Damage;
            anim.SetTrigger("isAttack2");
        }
        else if (comboStep == 3)
        {
            Hitbox.damage = characterData.combo3Damage;
            anim.SetTrigger("isAttack3");
        }
    }

    // ===== Heavy Attack =====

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

    // ===== End Attack (Animation Event) =====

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

    void ResetHeavyAttackCooldown()
    {
        heavyAttackOnCooldown = false;
    }

    // ===== Reset Combo =====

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

    // ===== Reset State =====

    public void ResetState()
    {
        // restore control
        canMove = true;
        canRotate = true;
        canAcceptInput = true;
        canUltimate = false;

        // reset combos & cooldowns
        ResetCombo();
        isOnCooldown = false;
        heavyAttackOnCooldown = false;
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

    // ===== Ultimate =====

    [Header("Ultimate")]
    public GameObject UlimateObject;

    public void EnableUltimate()
    {
        if (UlimateObject != null)
            UlimateObject.SetActive(true);
    }

    public void DisableUltimate()
    {
        if (UlimateObject != null)
            UlimateObject.SetActive(false);
    }
}