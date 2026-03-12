using UnityEngine;
using System.Collections.Generic;

public class AttackHitboxWave : MonoBehaviour
{
    public float damage = 5f;
    public bool isHeavyAttack = false;
    public float stunDuration = 0.5f;
    public PlayerActionWave owner;

    [Header("Stun")]
    public bool causeStun = false;
    public float stunDuration = 2f;

    private HashSet<GameObject> hitTargets = new HashSet<GameObject>();

    public float CurrentDamage { get; private set; }

    void Awake()
    {
        CurrentDamage = damage;
    }

    private void OnEnable()
    {
        hitTargets.Clear();
        CurrentDamage = damage;
    }

    public void ResetDamage()
    {
        CurrentDamage = damage;
        isHeavyAttack = false;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (owner == null) return;

        if (other.gameObject == owner.gameObject)
            return;

        if (hitTargets.Contains(other.gameObject))
            return;

        SmashDamageSystem target = other.GetComponent<SmashDamageSystem>();

        if (target != null)
        {
            hitTargets.Add(other.gameObject);

            Vector2 dir = other.transform.position - owner.transform.position;

            target.TakeHit(CurrentDamage, dir, isHeavyAttack);
            target.ApplyStun(stunDuration);

            // ===== STUN =====
            if (causeStun)
            {
                target.ApplyStun(stunDuration);
            }
        }
    }
}