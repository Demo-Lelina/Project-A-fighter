using UnityEngine;
using System.Collections;

public class BoundMap : MonoBehaviour
{
    public PlayerControllerBell1 P1;
    public PlayerControllerBell2 P2;
    public PlayerControllerWave1 PWave1;
    public PlayerControllerWave2 PWave2;

    private SmashDamageSystem dmgP1;
    private SmashDamageSystem dmgP2;
    private SmashDamageSystem dmgPWave1;
    private SmashDamageSystem dmgPWave2;

    public float deathY = -15f;
    public float respawnY = 15f;
    private float reDelay = 0.5f;

    float rebirthP1;
    float rebirthP2;
    float rebirthPWave1;
    float rebirthPWave2;

    bool p1Respawning = false;
    bool p2Respawning = false;
    bool pWave1Respawning = false;
    bool pWave2Respawning = false;
    // ตัวแปรสำหรับจัดการเสียง
    private Audio_MainGame audioManager;

    void Start()
    {
        audioManager = FindObjectOfType<Audio_MainGame>();

        if (P1 == null)
            P1 = FindFirstObjectByType<PlayerControllerBell1>();

        if (P2 == null)
            P2 = FindFirstObjectByType<PlayerControllerBell2>();

        if (PWave1 == null)
            PWave1 = FindFirstObjectByType<PlayerControllerWave1>();

        if (PWave2 == null)
            PWave2 = FindFirstObjectByType<PlayerControllerWave2>();

        if (P1 != null)
        {
            dmgP1 = P1.GetComponent<SmashDamageSystem>();
            rebirthP1 = P1.transform.position.x;
        }

        if (P2 != null)
        {
            dmgP2 = P2.GetComponent<SmashDamageSystem>();
            rebirthP2 = P2.transform.position.x;
        }

        if (PWave1 != null)
        {
            dmgPWave1 = PWave1.GetComponent<SmashDamageSystem>();
            rebirthPWave1 = PWave1.transform.position.x;
        }

        if (PWave2 != null)
        {
            dmgPWave2 = PWave2.GetComponent<SmashDamageSystem>();
            rebirthPWave2 = PWave2.transform.position.x;
        }
    }

    void Update()
    {
        if (P1 != null && !p1Respawning && P1.transform.position.y <= deathY)
        {
            audioManager.FallSound();
            StartCoroutine(RespawnP1());
        }

        if (P2 != null && !p2Respawning && P2.transform.position.y <= deathY)
        {
            audioManager.FallSound();
            StartCoroutine(RespawnP2());
        }

        if (PWave1 != null && !pWave1Respawning && PWave1.transform.position.y <= deathY)
        {
            audioManager.FallSound();
            StartCoroutine(RespawnPWave1());
        }

        if (PWave2 != null && !pWave2Respawning && PWave2.transform.position.y <= deathY)
        {
            audioManager.FallSound();
            StartCoroutine(RespawnPWave2());
        }
    }

    IEnumerator RespawnP1()
    {
        if (P1 == null) yield break;

        p1Respawning = true;

        yield return new WaitForSeconds(reDelay);

        P1.transform.position = new Vector3(
            rebirthP1,
            respawnY,
            P1.transform.position.z
        );

        if (dmgP1 != null)
            dmgP1.ResetDamage();

        // reset controller state
        if (P1 != null)
        {
            P1.isBlocking = false;
            P1.isKnockback = false;
            P1.blockBroken = false;
            var act = P1.GetComponent<PlayerActionBell>();
            if (act != null) act.ResetState();
        }

        p1Respawning = false;
    }

    IEnumerator RespawnP2()
    {
        if (P2 == null) yield break;

        p2Respawning = true;

        yield return new WaitForSeconds(reDelay);

        P2.transform.position = new Vector3(
            rebirthP2,
            respawnY,
            P2.transform.position.z
        );

        if (dmgP2 != null)
            dmgP2.ResetDamage();

        if (P2 != null)
        {
            P2.isBlocking = false;
            P2.isKnockback = false;
            P2.blockBroken = false;
            var act = P2.GetComponent<PlayerActionWave>();
            if (act != null) act.ResetState();
        }

        p2Respawning = false;
    }

    IEnumerator RespawnPWave1()
    {
        if (PWave1 == null) yield break;

        pWave1Respawning = true;

        yield return new WaitForSeconds(reDelay);

        PWave1.transform.position = new Vector3(
            rebirthPWave1,
            respawnY,
            PWave1.transform.position.z
        );

        if (dmgPWave1 != null)
            dmgPWave1.ResetDamage();

        if (PWave1 != null)
        {
            PWave1.isBlocking = false;
            PWave1.isKnockback = false;
            PWave1.blockBroken = false;
            var act = PWave1.GetComponent<PlayerActionWave>();
            if (act != null) act.ResetState();
        }

        pWave1Respawning = false;
    }

    IEnumerator RespawnPWave2()
    {
        if (PWave2 == null) yield break;

        pWave2Respawning = true;

        yield return new WaitForSeconds(reDelay);

        PWave2.transform.position = new Vector3(
            rebirthPWave2,
            respawnY,
            PWave2.transform.position.z
        );

        if (dmgPWave2 != null)
            dmgPWave2.ResetDamage();

        if (PWave2 != null)
        {
            PWave2.isBlocking = false;
            PWave2.isKnockback = false;
            PWave2.blockBroken = false;
            var act = PWave2.GetComponent<PlayerActionBell>();
            if (act != null) act.ResetState();
        }

        pWave2Respawning = false;
    }
}