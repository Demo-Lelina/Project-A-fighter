using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAction : MonoBehaviour
{
    public GameObject standSprite;
    public GameObject attackSprite;

    void Start()
    {
        ShowStand();
    }

    void Update()
    {
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            ShowAttack();
        }
        else
        {
            ShowStand();
        }
    }

    void ShowStand()
    {
        standSprite.SetActive(true);
        attackSprite.SetActive(false);
    }

    void ShowAttack()
    {
        standSprite.SetActive(false);
        attackSprite.SetActive(true);
    }
}
