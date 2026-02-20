using UnityEngine;
using System.Collections.Generic;

public class AttackHitbox : MonoBehaviour
{
    public float damage = 5f;
    public PlayerComboAttack owner;

    private HashSet<GameObject> hitTargets = new HashSet<GameObject>();

    public float CurrentDamage { get; private set; }

    void Awake()
    {
        CurrentDamage = damage;
    }

    private void OnEnable()
    {
        hitTargets.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == owner.gameObject)
            return;

        if (hitTargets.Contains(other.gameObject))
            return;

        hitTargets.Add(other.gameObject);

        SmashDamageSystem target = other.GetComponent<SmashDamageSystem>();
        if (target != null)
        {
            Vector2 dir = other.transform.position - owner.transform.position;
            target.TakeHit(damage, dir);
        }
    }
    public void ResetDamage()
    {
        CurrentDamage = damage;
    }
}
