using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    public int obstacleCount = 20;
    public float mapWidth = 24f;
    public float mapHeight = 24f;
    public float minDistanceBetweenObstacles = 2f;
    public float playerSafeRadius = 3f;

    private List<Vector2> usedPositions = new List<Vector2>();

    void Start()
    {
        GenerateObstacles();
    }

    void GenerateObstacles()
    {
        int spawned = 0;
        int attempts = 0;

        while (spawned < obstacleCount && attempts < 500)
        {
            attempts++;

            Vector2 randomPosition = new Vector2(
                Random.Range(-mapWidth / 2f, mapWidth / 2f),
                Random.Range(-mapHeight / 2f, mapHeight / 2f)
            );

            if (Vector2.Distance(randomPosition, Vector2.zero) < playerSafeRadius)
            {
                continue;
            }

            bool tooClose = false;

            foreach (Vector2 usedPosition in usedPositions)
            {
                if (Vector2.Distance(randomPosition, usedPosition) < minDistanceBetweenObstacles)
                {
                    tooClose = true;
                    break;
                }
            }

            if (tooClose)
            {
                continue;
            }

            GameObject obstaclePrefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
            Instantiate(obstaclePrefab, randomPosition, Quaternion.identity);
            usedPositions.Add(randomPosition);
            spawned++;
        }
    }
}