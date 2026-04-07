using UnityEngine;

public class RangedEnemy : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float desiredDistance = 6f;
    public float stopTolerance = 1f;

    public GameObject projectilePrefab;
    public float shootCooldown = 2f;

    private Transform player;
    private float shootTimer;

    void Start()
    {
        FindPlayer();
    }

    void Update()
    {
        if (player == null)
        {
            FindPlayer();
            return;
        }

        Vector2 directionToPlayer = (Vector2)player.position - (Vector2)transform.position;
        float distance = directionToPlayer.magnitude;
        Vector2 dir = directionToPlayer.normalized;

        Debug.Log("RangedEnemy distance = " + distance);

        if (distance > desiredDistance + stopTolerance)
        {
            transform.position += (Vector3)(dir * moveSpeed * Time.deltaTime);
        }
        else if (distance < desiredDistance - stopTolerance)
        {
            transform.position -= (Vector3)(dir * moveSpeed * Time.deltaTime);
        }

        shootTimer -= Time.deltaTime;

        if (shootTimer <= 0f)
        {
            Shoot(dir);
            shootTimer = shootCooldown;
        }
    }

    void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
            Debug.Log("RangedEnemy found player: " + playerObj.name);
        }
        else
        {
            Debug.Log("RangedEnemy did not find player");
        }
    }

    void Shoot(Vector2 direction)
    {
        if (projectilePrefab == null)
        {
            return;
        }

        GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        EnemyProjectile enemyProjectile = projectile.GetComponent<EnemyProjectile>();

        if (enemyProjectile != null)
        {
            enemyProjectile.SetDirection(direction);
        }
    }
}
