using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerComboAttack : MonoBehaviour
{
    public enum PlayerType
    {
        Player1,
        Player2
    }

    [Header("Player")]
    public PlayerType playerType;

    private Animator anim;
    [Header("Combo")]
    public float comboWindow = 0.6f;
    public int maxCombo = 3;
    private AttackHitbox attack;

    private int comboStep = 0;
    private float comboTimer = 0f;
    private bool canAcceptInput = true;
    private bool canUltimate;
    private bool comboQueued = false;
    [SerializeField] private AttackHitbox Hitbox;

    [Header("Cooldown")]
    public float comboCooldown = 1f;
    private bool isOnCooldown = false;

    void Start()
    {
        attack = GetComponent<AttackHitbox>();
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
        canAcceptInput = false;
        comboTimer = 0f;
        comboStep++;

        if (comboStep == 1)
            anim.SetTrigger("isAttack1");
        else if (comboStep == 2)
            anim.SetTrigger("isAttack2");
        else if (comboStep == 3) { 
            Hitbox.damage += 10f;
            anim.SetTrigger("isAttack3");
            Hitbox.ResetDamage();
        }
    }

    // 🔔 ใส่ Animation Event ตอนจบแต่ละ Attack
    public void EndAttack()
    {

        canUltimate = true;
        canAcceptInput = true;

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

    void ResetCombo()
    {
        comboStep = 0;
        comboTimer = 0f;
        comboQueued = false;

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
    [Header("Ultimate")]
    public GameObject UlimateIbject;
    public void EnableUltimate()
    {
        if (UlimateIbject != null)
            UlimateIbject.SetActive(true);
    }

    public void DisableUltimate()
    {
        if (UlimateIbject != null)
            UlimateIbject.SetActive(false);
    }
}
