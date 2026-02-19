using UnityEngine;

public class SmashDamageSystem : MonoBehaviour
{
    [Header("Damage %")]
    public float damagePercent = 0f;

    [Header("Knockback Settings")]
    public float baseKnockback = 8f;
    public float scaling = 0.6f;
    public float launchAngle = 35f;

    private Rigidbody2D rb;

    private PlayerController1 controller1;
    private PlayerController2 controller2;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        controller1 = GetComponent<PlayerController1>();
        controller2 = GetComponent<PlayerController2>();
    }

    public void TakeHit(float damage, Vector2 hitDirection)
    {
        damagePercent += damage;

        float knockback = baseKnockback + (damagePercent * scaling);
        float direction = hitDirection.x >= 0 ? 1f : -1f;
        float rad = launchAngle * Mathf.Deg2Rad;

        Vector2 launchVelocity = new Vector2(
            Mathf.Cos(rad) * knockback * direction,
            Mathf.Sin(rad) * knockback
        );

        // ✅ เปิด Knockback ตาม controller ที่มีอยู่
        if (controller1 != null)
            controller1.isKnockback = true;

        if (controller2 != null)
            controller2.isKnockback = true;

        rb.linearVelocity  = Vector2.zero;
        rb.AddForce(launchVelocity, ForceMode2D.Impulse);

        float stunTime = 0.2f + (damagePercent * 0.01f);
        Invoke(nameof(EndKnockback), stunTime);
    }

    void EndKnockback()
    {
        if (controller1 != null)
            controller1.isKnockback = false;

        if (controller2 != null)
            controller2.isKnockback = false;
    }
}
