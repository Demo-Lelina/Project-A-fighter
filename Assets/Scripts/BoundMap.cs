using UnityEngine;
using System.Collections;

public class BoundMap : MonoBehaviour
{
    public PlayerController1 P1;
    public PlayerController2 P2;

    private SmashDamageSystem dmgP1;
    private SmashDamageSystem dmgP2;

    public float deathY = -15f;
    public float respawnY = 15f;
    private float reDelay = 0.5f;

    float rebirthP1;
    float rebirthP2;

    bool p1Respawning = false;
    bool p2Respawning = false;

    void Start()
    {
        if (P1 == null)
            P1 = FindFirstObjectByType<PlayerController1>();

        if (P2 == null)
            P2 = FindFirstObjectByType<PlayerController2>();

        // 🔥 ดึง SmashDamageSystem
        dmgP1 = P1.GetComponent<SmashDamageSystem>();
        dmgP2 = P2.GetComponent<SmashDamageSystem>();

        rebirthP1 = P1.transform.position.x;
        rebirthP2 = P2.transform.position.x;
    }

    void Update()
    {
        if (!p1Respawning && P1.transform.position.y <= deathY)
        {
            StartCoroutine(RespawnP1());
        }

        if (!p2Respawning && P2.transform.position.y <= deathY)
        {
            StartCoroutine(RespawnP2());
        }
    }

    IEnumerator RespawnP1()
    {
        p1Respawning = true;

        yield return new WaitForSeconds(reDelay);

        P1.transform.position = new Vector3(
            rebirthP1,
            respawnY,
            P1.transform.position.z
        );

        // ✅ รีเซ็ตดาเมจ
        if (dmgP1 != null)
            dmgP1.damagePercent = 0f;

        p1Respawning = false;
    }

    IEnumerator RespawnP2()
    {
        p2Respawning = true;

        yield return new WaitForSeconds(reDelay);

        P2.transform.position = new Vector3(
            rebirthP2,
            respawnY,
            P2.transform.position.z
        );

        // ✅ รีเซ็ตดาเมจ
        if (dmgP2 != null)
            dmgP2.damagePercent = 0f;

        p2Respawning = false;
    }
}
