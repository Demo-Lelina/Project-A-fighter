// using UnityEngine;

// [CreateAssetMenu(fileName = "CharacterData", menuName = "Combat/Character")]
// public class CharacterData : ScriptableObject
// {
//     public float lightDamage = 5f;
//     public float heavyDamage = 12f;

//     public bool heavyIsProjectile;

//     public GameObject heavyProjectile;
// }
using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Combat/Character")]
public class CharacterData : ScriptableObject
{
    public float combo1Damage = 5f;
    public float combo2Damage = 6f;
    public float combo3Damage = 12f;

    public float heavyDamage = 18f;

    public bool heavyBreakBlock = true;
}