using UnityEngine;
using System.Collections;

public class BoundMap : MonoBehaviour
{
    public PlayerController1 P1;
    public PlayerController2 P2;

    public float deathY = -10f;
    public float respawnY = 10f;
    private float reDelay = 0.5f;

    float rebirthP1;
    float rebirthP2;

    bool p1Respawning = false;
    bool p2Respawning = false;

    void Start()
    {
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

        p2Respawning = false;
    }
}
