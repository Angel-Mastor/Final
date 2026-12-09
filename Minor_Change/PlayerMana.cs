
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class playerMana : MonoBehaviour
{
    public int mana = 100;
    public int maxMana = 100;
    public TMP_Text manaText;

    void Start()
    {
        manaText.text = "Mana: " + mana;

        InvokeRepeating("RegenerateMana", 1f, 1f);
    }

    void Update()
    {
        manaText.text = "Mana: " + mana;
    }

    void RegenerateMana()
    {
        if (mana < maxMana)
        {
            mana += 10;

            if (mana > maxMana)
            {
                mana = maxMana;
            }
        }
    }
    public bool UseMana()
    {
        if (mana >= 10)
        {
            mana -= 10;
            return true;
        }

        return false;
    }
}