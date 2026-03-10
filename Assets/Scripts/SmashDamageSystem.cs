using UnityEngine;
using System.Collections;

public class SmashDamageSystem : MonoBehaviour
{
    [Header("Damage %")]
    public float damagePercent = 0f;

    [Header("Knockback")]
    public float baseKnockback = 8f;
    public float scaling = 3f;
    public float launchAngle = 35f;

    public bool rageActive = false;
    public float rageKnockback = 100f;

    private Rigidbody2D rb;
    private Animator anim;

    private PlayerControllerBell1 controller1;
    private PlayerControllerBell2 controller2;
    private PlayerControllerWave1 controllerWave1;
    private PlayerControllerWave2 controllerWave2;

    private bool isInvincible = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        controller1 = GetComponent<PlayerControllerBell1>();
        controller2 = GetComponent<PlayerControllerBell2>();
        controllerWave1 = GetComponent<PlayerControllerWave1>();
        controllerWave2 = GetComponent<PlayerControllerWave2>();
    }

    public void TakeHit(float damage, Vector2 hitDirection, bool heavyAttack)
    {
        if (isInvincible) return;

        bool blocking =
            (controller1 != null && controller1.isBlocking) ||
            (controller2 != null && controller2.isBlocking) ||
            (controllerWave1 != null && controllerWave1.isBlocking) ||
            (controllerWave2 != null && controllerWave2.isBlocking);

        if (blocking && !heavyAttack)
            return;

        if (blocking && heavyAttack)
            StartCoroutine(BlockBreak());

        damagePercent += damage;

        if (damagePercent >= 100)
        {
            damagePercent = 100;
            rageActive = true;
        }

        anim.SetTrigger("isHit");

        float direction = hitDirection.x >= 0 ? 1f : -1f;
        float rad = launchAngle * Mathf.Deg2Rad;

        float knockback;

        if (rageActive)
        {
            knockback = rageKnockback;
        }
        else
        {
            knockback = baseKnockback + Mathf.Sqrt(damagePercent) * scaling;
        }

        Vector2 launchVelocity = new Vector2(
            Mathf.Cos(rad) * knockback * direction,
            Mathf.Sin(rad) * knockback
        );

        if (controller1 != null) controller1.isKnockback = true;
        if (controller2 != null) controller2.isKnockback = true;
        if (controllerWave1 != null) controllerWave1.isKnockback = true;
        if (controllerWave2 != null) controllerWave2.isKnockback = true;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(launchVelocity, ForceMode2D.Impulse);

        isInvincible = true;

        Invoke(nameof(EndKnockback), 0.3f + damagePercent * 0.005f);
        Invoke(nameof(ResetInvincible), 0.1f);
    }

    IEnumerator BlockBreak()
    {
        if (controller1 != null) controller1.blockBroken = true;
        if (controller2 != null) controller2.blockBroken = true;
        if (controllerWave1 != null) controllerWave1.blockBroken = true;
        if (controllerWave2 != null) controllerWave2.blockBroken = true;

        anim.SetTrigger("isBlockBreak");

        yield return new WaitForSeconds(2f);

        if (controller1 != null) controller1.blockBroken = false;
        if (controller2 != null) controller2.blockBroken = false;
        if (controllerWave1 != null) controllerWave1.blockBroken = false;
        if (controllerWave2 != null) controllerWave2.blockBroken = false;
    }

    void EndKnockback()
    {
        if (controller1 != null) controller1.isKnockback = false;
        if (controller2 != null) controller2.isKnockback = false;
        if (controllerWave1 != null) controllerWave1.isKnockback = false;
        if (controllerWave2 != null) controllerWave2.isKnockback = false;
    }

    void ResetInvincible()
    {
        isInvincible = false;
    }

    public void ResetDamage()
    {
        damagePercent = 0f;
        rageActive = false;
    }
}