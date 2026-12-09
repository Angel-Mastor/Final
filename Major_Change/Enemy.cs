using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int enemyHealth = 20;
    public float speed = 2f;
    public Transform player;

    public GameObject shieldPrefab;

    public PlayerHealth playerHealth;

    bool isDead = false;

    void Update()
    {
        Move();
        Death();
    }

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        player = playerObject.transform;
        playerHealth = playerObject.GetComponent<PlayerHealth>();
    }


    void Move()
    {
        transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Wand") || other.CompareTag("Bullet"))
        {
            enemyHealth -= 10;
        }

        if (other.CompareTag("Player"))
        {
            playerHealth = other.GetComponent<PlayerHealth>();
            playerHealth.TakeDamage(10);
        }
    }

    void Death()
    {
        if (enemyHealth <= 0 && isDead == false)
        {
            isDead = true;

            Instantiate(shieldPrefab, transform.position, transform.rotation);

            Destroy(gameObject);
        }
    }
}