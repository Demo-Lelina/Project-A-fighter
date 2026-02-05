using UnityEngine;
using UnityEngine.InputSystem;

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

    private int comboStep = 0;
    private float comboTimer = 0f;
    private bool canAcceptInput = true;
    private bool comboQueued = false;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (AttackKeyPressed())
        {
            if (canAcceptInput)
                Attack();
            else
                comboQueued = true; // กดค้าง / กดแทรกระหว่างโจมตี
        }

        if (comboStep > 0)
        {
            comboTimer += Time.deltaTime;
            if (comboTimer > comboWindow)
                ResetCombo();
        }
    }

    // ===== แยกปุ่มตาม Player =====
    bool AttackKeyPressed()
    {
        if (playerType == PlayerType.Player1)
            return Keyboard.current.fKey.wasPressedThisFrame;

        if (playerType == PlayerType.Player2)
            return Keyboard.current.numpad1Key.wasPressedThisFrame;

        return false;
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
        else if (comboStep == 3)
            anim.SetTrigger("isAttack3");
    }

    // 🔔 Animation Event (ใส่ปลายคลิป Attack ทุกอัน)
    public void EndAttack()
    {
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
        canAcceptInput = true;
        comboQueued = false;
    }
}
