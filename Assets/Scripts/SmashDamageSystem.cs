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
    
    [Header("Stun")]
    public bool isStunned = false;

    [Header("Effects")]
    public GameObject Sayonara;

    private Rigidbody2D rb;
    private Animator anim;

    private PlayerControllerBell1 controllerBell1;
    private PlayerControllerBell2 controllerBell2;
    private PlayerControllerWave1 controllerWave1;
    private PlayerControllerWave2 controllerWave2;

    private PlayerActionWave actionWave;
    private PlayerActionBell actionBell;

    private bool isInvincible = false;

    Vector3 originalScale;
    bool stretchActive = false;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        controllerBell1 = GetComponent<PlayerControllerBell1>();
        controllerBell2 = GetComponent<PlayerControllerBell2>();
        controllerWave1 = GetComponent<PlayerControllerWave1>();
        controllerWave2 = GetComponent<PlayerControllerWave2>();

        actionWave = GetComponent<PlayerActionWave>();
        actionBell = GetComponent<PlayerActionBell>();

        originalScale = transform.localScale;

    }

    public void TakeHit(float damage, Vector2 hitDirection, bool heavyAttack)
    {
        if (isInvincible) return;

        bool blocking =
            (controllerBell1 != null && controllerBell1.isBlocking) ||
            (controllerBell2 != null && controllerBell2.isBlocking) ||
            (controllerWave1 != null && controllerWave1.isBlocking) ||
            (controllerWave2 != null && controllerWave2.isBlocking);

        if (blocking && !heavyAttack)
            return;

        if (blocking && heavyAttack)
            StartCoroutine(BlockBreak());


        anim.SetTrigger("isHit");
        damagePercent += damage;

        if (damagePercent >= 100)
        {
            damagePercent = 100;
            rageActive = true;
            if (Sayonara != null)
            Sayonara.SetActive(true);
            HitStop(0.5f);
            SupCam cam = FindFirstObjectByType<SupCam>();
            if (cam != null)
            {
                cam.CameraShake(0.25f, 0.4f);
                cam.CameraZoomKick(2f);
            }
        }
        else
        {
            if (!stretchActive)
            {
                StartCoroutine(SquashStretch(0.3f, 0.1f));
            }
        SupCam cam = FindFirstObjectByType<SupCam>();
            if (cam != null)
            {
                cam.CameraShake(0.05f, 0.15f);
                cam.CameraZoomKick(0.5f);
            }
            // HitStop ปกติ
            if (heavyAttack)
            {
                float stretchAmount = heavyAttack ? 0.4f : 0.2f;
                StartCoroutine(SquashStretch(stretchAmount, 0.05f));
                HitStop(0.08f);
            }
            else
                HitStop(0.05f);
        }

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

        if (controllerBell1 != null) controllerBell1.isKnockback = true;
        if (controllerBell2 != null) controllerBell2.isKnockback = true;
        if (controllerWave1 != null) controllerWave1.isKnockback = true;
        if (controllerWave2 != null) controllerWave2.isKnockback = true;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(launchVelocity, ForceMode2D.Impulse);

        isInvincible = true;

        Invoke(nameof(EndKnockback), 0.3f + damagePercent * 0.005f);
        Invoke(nameof(ResetInvincible), 0.1f);
    }

    // =============================
    // STUN SYSTEM
    // =============================

   public void ApplyStun(float duration)
    {
        bool blocking =
            (controllerBell1 != null && controllerBell1.isBlocking) ||
            (controllerBell2 != null && controllerBell2.isBlocking) ||
            (controllerWave1 != null && controllerWave1.isBlocking) ||
            (controllerWave2 != null && controllerWave2.isBlocking);

        if (blocking) return;

        if (!isStunned)
            StartCoroutine(StunRoutine(duration));
    }

        IEnumerator StunRoutine(float duration)
    {
        isStunned = true;

        // ปิด Block ทันที
        if (controllerBell1 != null) controllerBell1.isBlocking = false;
        if (controllerBell2 != null) controllerBell2.isBlocking = false;
        if (controllerWave1 != null) controllerWave1.isBlocking = false;
        if (controllerWave2 != null) controllerWave2.isBlocking = false;

        if (actionWave != null)
        {
            actionWave.canMove = false;
            actionWave.canRotate = false;
        }

        if (actionBell != null)
        {
            actionBell.canMove = false;
            actionBell.canRotate = false;
        }

        anim.SetBool("isStun", true);

        yield return new WaitForSeconds(duration);

        if (actionWave != null)
        {
            actionWave.canMove = true;
            actionWave.canRotate = true;
        }

        if (actionBell != null)
        {
            actionBell.canMove = true;
            actionBell.canRotate = true;
        }

        anim.SetBool("isStun", false);

        isStunned = false;
    }

    // =============================

    IEnumerator BlockBreak()
    {
        if (controllerBell1 != null) controllerBell1.blockBroken = true;
        if (controllerBell2 != null) controllerBell2.blockBroken = true;
        if (controllerWave1 != null) controllerWave1.blockBroken = true;
        if (controllerWave2 != null) controllerWave2.blockBroken = true;

        anim.SetTrigger("isHit");



        yield return new WaitForSeconds(4f);

        if (controllerBell1 != null) controllerBell1.blockBroken = false;
        if (controllerBell2 != null) controllerBell2.blockBroken = false;
        if (controllerWave1 != null) controllerWave1.blockBroken = false;
        if (controllerWave2 != null) controllerWave2.blockBroken = false;
    }

    void EndKnockback()
    {
        if (controllerBell1 != null) controllerBell1.isKnockback = false;
        if (controllerBell2 != null) controllerBell2.isKnockback = false;
        if (controllerWave1 != null) controllerWave1.isKnockback = false;
        if (controllerWave2 != null) controllerWave2.isKnockback = false;
    }
    void ResetInvincible()
    {
        isInvincible = false;
    }
    public void ActivateRespawnInvincible(float duration)
    {
        isInvincible = true;
        Invoke(nameof(ResetInvincible), duration);
    }

    public void ResetDamage()
    {
        damagePercent = 0f;
        rageActive = false;
        isStunned = false;
        isInvincible = false;

        if (Sayonara != null)
        Sayonara.SetActive(false);
        
        rb.linearVelocity = Vector2.zero;

        if (anim != null)
            anim.SetBool("isStun", false);

        if (actionWave != null)
        {
            actionWave.canMove = true;
            actionWave.canRotate = true;
        }

        if (actionBell != null)
        {
            actionBell.canMove = true;
            actionBell.canRotate = true;
        }

        StopAllCoroutines();
    }
    bool hitStopActive;

    public void HitStop(float duration)
    {
        if (hitStopActive) return;
        StartCoroutine(HitStopRoutine(duration));
    }

    IEnumerator HitStopRoutine(float duration)
    {
        hitStopActive = true;

        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = 1f;

        hitStopActive = false;
    }
    IEnumerator SquashStretch(float amount, float duration)
{
    stretchActive = true;

    Vector3 squash = new Vector3(
        originalScale.x + amount,
        originalScale.y - amount,
        originalScale.z
    );

    Vector3 stretch = new Vector3(
        originalScale.x - amount,
        originalScale.y + amount,
        originalScale.z
    );

    float t = 0;

    // squash
    while (t < duration)
    {
        transform.localScale = Vector3.Lerp(originalScale, squash, t / duration);
        t += Time.unscaledDeltaTime;
        yield return null;
    }

    t = 0;

    // stretch
    while (t < duration)
    {
        transform.localScale = Vector3.Lerp(squash, stretch, t / duration);
        t += Time.unscaledDeltaTime;
        yield return null;
    }

    t = 0;

    // กลับสู่ปกติ
    while (t < duration)
    {
        transform.localScale = Vector3.Lerp(stretch, originalScale, t / duration);
        t += Time.unscaledDeltaTime;
        yield return null;
    }

    transform.localScale = originalScale;

    stretchActive = false;
}
}