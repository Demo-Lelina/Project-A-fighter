using UnityEngine;

public class ProjectileWave : MonoBehaviour
{
    public float speed = 14f;
    public float lifeTime = 3f;

    float damage;
    bool heavyAttack;
    SmashDamageSystem owner;

    Rigidbody2D rb;

    public void Init(float dmg, bool heavy, Vector2 dir, SmashDamageSystem ownerCharacter = null)
    {
        damage = dmg += 2;
        heavyAttack = heavy;
        owner = ownerCharacter;

        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = dir * speed;

        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        SmashDamageSystem target = other.GetComponent<SmashDamageSystem>();

        if (target != null && target != owner)
        {
            Vector2 hitDir = other.transform.position - transform.position;
            target.TakeHit(damage, hitDir,!heavyAttack);
            Destroy(gameObject);
        }

    }
}