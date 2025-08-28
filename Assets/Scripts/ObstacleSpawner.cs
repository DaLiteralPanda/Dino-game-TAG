using System.Collections;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;

    // The range for the time between each obstacle spawn
    public float minSpawnInterval = 1.0f;
    public float maxSpawnInterval = 2.5f;

    // A list of possible Y positions for the obstacles
    public float[] spawnYPositions;

    public Transform spawnPoint;

    void Start()
    {
        StartCoroutine(SpawnObstacles());
    }

    IEnumerator SpawnObstacles()
    {
        while (true)
        {
            // First, choose a random time to wait before spawning the next obstacle
            float randomInterval = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(randomInterval);

            // Now, choose a random Y position from our list
            float randomY = spawnYPositions[Random.Range(0, spawnYPositions.Length)];

            // Create a new position using our fixed X and the random Y
            Vector2 spawnPosition = new Vector2(spawnPoint.position.x, randomY);

            // Create a new obstacle at that random position
            Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
        }
    }
}