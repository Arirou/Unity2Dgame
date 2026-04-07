using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject basicEnemyPrefab;
    public GameObject swarmEnemyPrefab;
    public GameObject rangedEnemyPrefab;
    public GameObject tankEnemyPrefab;

    public float spawnDistance = 12f;

    private Transform player;
    private float timer;

    private float basicSpawnTimer;
    private float swarmWaveTimer;
    private float rangedSpawnTimer;
    private float tankSpawnTimer;

    void Update()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

            if (playerObj != null)
            {
                player = playerObj.transform;
            }
            else
            {
                return;
            }
        }

        timer += Time.deltaTime;

        if (timer < 180f)
        {
            HandlePhase1();
        }
        else if (timer < 420f)
        {
            HandlePhase2();
        }
        else if (timer < 600f)
        {
            HandlePhase3();
        }
        else
        {
            HandlePhase4();
        }
    }

    void HandlePhase1()
    {
        float currentSpawnInterval = Mathf.Lerp(2f, 0.5f, timer / 180f);

        basicSpawnTimer -= Time.deltaTime;

        if (basicSpawnTimer <= 0f)
        {
            SpawnEnemy(basicEnemyPrefab);
            basicSpawnTimer = currentSpawnInterval;
        }
    }

    void HandlePhase2()
    {
        basicSpawnTimer -= Time.deltaTime;
        swarmWaveTimer -= Time.deltaTime;

        if (basicSpawnTimer <= 0f)
        {
            SpawnEnemy(basicEnemyPrefab);
            basicSpawnTimer = 1.5f;
        }

        if (swarmWaveTimer <= 0f)
        {
            SpawnSwarmWave();
            swarmWaveTimer = 30f;
        }
    }

    void HandlePhase3()
    {
        basicSpawnTimer -= Time.deltaTime;
        rangedSpawnTimer -= Time.deltaTime;

        if (basicSpawnTimer <= 0f)
        {
            SpawnEnemy(basicEnemyPrefab);
            basicSpawnTimer = 2f;
        }

        if (rangedSpawnTimer <= 0f)
        {
            SpawnEnemy(rangedEnemyPrefab);
            rangedSpawnTimer = 3f;
        }
    }

    void HandlePhase4()
    {
        basicSpawnTimer -= Time.deltaTime;
        rangedSpawnTimer -= Time.deltaTime;
        tankSpawnTimer -= Time.deltaTime;

        if (basicSpawnTimer <= 0f)
        {
            SpawnEnemy(basicEnemyPrefab);
            basicSpawnTimer = 2.2f;
        }

        if (rangedSpawnTimer <= 0f)
        {
            SpawnEnemy(rangedEnemyPrefab);
            rangedSpawnTimer = 3.5f;
        }

        if (tankSpawnTimer <= 0f)
        {
            SpawnEnemy(tankEnemyPrefab);
            tankSpawnTimer = 12f;
        }
    }

    void SpawnEnemy(GameObject enemyPrefab)
    {
        if (enemyPrefab == null || player == null)
        {
            return;
        }

        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        Vector2 spawnPosition = (Vector2)player.position + randomDirection * spawnDistance;

        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }

    void SpawnSwarmWave()
    {
        if (swarmEnemyPrefab == null || player == null)
        {
            return;
        }

        int count = Random.Range(10, 13);
        Vector2 baseDirection = Random.insideUnitCircle.normalized;
        Vector2 basePosition = (Vector2)player.position + baseDirection * spawnDistance;

        for (int i = 0; i < count; i++)
        {
            Vector2 offset = Random.insideUnitCircle * 1.5f;
            Instantiate(swarmEnemyPrefab, basePosition + offset, Quaternion.identity);
        }
    }

    public float GetElapsedTime()
    {
        return timer;
    }
}
