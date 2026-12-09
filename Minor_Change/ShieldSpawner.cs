using UnityEngine;
using System.Collections;

public class ShieldSpawner : MonoBehaviour
{
    public GameObject shieldPrefab;
    public float spawnRangeX;
    public float spawnRangeY;
    public bool isSpawning = true;

    void Start()
    {
        StartCoroutine(SpawnShieldNow());
    }

    IEnumerator SpawnShieldNow()
    {
        while (true)
        {
            if (isSpawning == true)
            {
                Spawn();
            }

            yield return new WaitForSeconds(10f);
        }
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        Instantiate(shieldPrefab, spawnPosition, Quaternion.identity);
    }
}