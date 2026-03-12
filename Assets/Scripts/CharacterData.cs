using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Combat/Character")]
public class CharacterData : ScriptableObject
{
    [Header("Combo Damage")]
    public float combo1Damage = 5f;
    public float combo2Damage = 6f;
    public float combo3Damage = 12f;

    [Header("Heavy Attack")]
    public float heavyDamage = 18f;

    [Header("Block")]
    public bool heavyBreakBlock = true;

    [Header("Projectile")]
    public GameObject projectilePrefab;
}