using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;
    public int shieldHP = 0;
    public TMP_Text healthText;
    public GameObject shieldVisual;

    void Start()
    {
        healthText.text = "Health: " + health;
        shieldVisual.SetActive(false);
    }

    void Update()
    {
        healthText.text = "Health: " + health;
    }

    public void TakeDamage(int damage)
    {
        if (shieldHP > 0)
        {
            shieldHP -= damage;

            if (shieldHP <= 0)
            {
                damage = -shieldHP;
                shieldHP = 0;
                shieldVisual.SetActive(false);
            }
            else
            {
                damage = 0;
            }
        }

        health -= damage;
    }

    public void GiveShield(int amount)
    {
        shieldHP = amount;
        shieldVisual.SetActive(true);
    }
}