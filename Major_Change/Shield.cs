using UnityEngine;

public class Shield : MonoBehaviour
{
    public int shieldAmount = 30;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

            playerHealth.GiveShield(shieldAmount);

            Destroy(gameObject);
        }
    }
}