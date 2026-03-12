using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class AutoDamageUI : MonoBehaviour
{
    [Header("UI")]
    public List<TextMeshProUGUI> damageTexts = new List<TextMeshProUGUI>();

    List<SmashDamageSystem> players = new List<SmashDamageSystem>();

    float[] lastDamage;
    Vector3[] baseScale;

    [Header("Bounce")]
    public float bounceScale = 1.3f;
    public float bounceTime = 0.15f;

    void Start()
    {
        FindPlayers();

        lastDamage = new float[players.Count];
        baseScale = new Vector3[players.Count];

        for (int i = 0; i < players.Count; i++)
        {
            baseScale[i] = damageTexts[i].transform.localScale;
        }
    }

    void FindPlayers()
    {
        SmashDamageSystem[] found = FindObjectsByType<SmashDamageSystem>(FindObjectsSortMode.None);

        SmashDamageSystem p1 = null;
        SmashDamageSystem p2 = null;

        foreach (var p in found)
        {
            if (p.name.EndsWith("(1)"))
                p1 = p;

            else if (p.name.EndsWith("(2)"))
                p2 = p;
        }

        players.Clear();

        if (p1 != null) players.Add(p1);
        if (p2 != null) players.Add(p2);
    }

    void Update()
    {
        for (int i = 0; i < players.Count; i++)
        {
            if (players[i] == null) continue;

            float dmg = players[i].damagePercent;

            damageTexts[i].text = Mathf.RoundToInt(dmg) + "%";

            damageTexts[i].color = Color.Lerp(Color.white, new Color(1f,0.5f,0f), dmg / 100f);

            if (dmg >= 100)
            {
                float t = Mathf.Sin(Time.time * 6f) * 0.5f + 0.5f;
                damageTexts[i].color = Color.Lerp(Color.red, Color.white, t);
            }

            if (dmg > lastDamage[i])
            {
                StartCoroutine(Bounce(damageTexts[i].transform, baseScale[i]));
            }

            lastDamage[i] = dmg;
        }
    }

    IEnumerator Bounce(Transform t, Vector3 baseS)
    {
        float timer = 0;

        while (timer < bounceTime)
        {
            float s = Mathf.Lerp(bounceScale, 1f, timer / bounceTime);
            t.localScale = baseS * s;

            timer += Time.deltaTime;
            yield return null;
        }

        t.localScale = baseS;
    }
}