using UnityEngine;
using System.Collections;

public class SpawnHealthPack : MonoBehaviour
{
    public GameObject healthPackPrefab;
    public float spawnRangeX;
    public float spawnRangeY;
    public float spawnInterval = 5f;
    public bool isSpawning = true;

    void Start()
    {
        StartCoroutine(SpawnHealthPackNow());
    }

    IEnumerator SpawnHealthPackNow()
    {
        while (isSpawning)
        {
            Spawn();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);
        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        // Despawns after 10 seconds if the player doesn't grab it
        Destroy(Instantiate(healthPackPrefab, spawnPosition, Quaternion.identity), 10f);
    }
}