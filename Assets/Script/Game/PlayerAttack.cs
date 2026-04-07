using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public bool useProjectileAttack = false;

    public float attackCooldown = 1f;
    public int damage = 1;

    public float attackRange = 2f;
    public LayerMask enemyLayer;
    public GameObject attackEffectPrefab;

    public GameObject projectilePrefab;
    public float maxTargetDistance = 12f;

    private float attackTimer;
    private PlayerStats playerStats;

    void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            if (useProjectileAttack)
            {
                ShootProjectile();
            }
            else
            {
                MeleeAttack();
            }

            attackTimer = GetFinalCooldown();
        }
    }

    float GetFinalCooldown()
    {
        float finalCooldown = attackCooldown;

        if (playerStats != null)
        {
            finalCooldown -= playerStats.bonusAttackCooldownReduction;
        }

        if (finalCooldown < 0.1f)
        {
            finalCooldown = 0.1f;
        }

        return finalCooldown;
    }

    int GetFinalDamage()
    {
        int finalDamage = damage;

        if (playerStats != null)
        {
            finalDamage += playerStats.bonusDamage;
        }

        return finalDamage;
    }

    float GetFinalAttackRange()
    {
        float finalRange = attackRange;

        if (playerStats != null)
        {
            finalRange += playerStats.bonusAttackRange;
        }

        return finalRange;
    }

    void MeleeAttack()
    {
        if (attackEffectPrefab != null)
        {
            Instantiate(attackEffectPrefab, transform.position, Quaternion.identity);
        }

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, GetFinalAttackRange(), enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(GetFinalDamage());
            }
        }
    }

    void ShootProjectile()
    {
        GameObject closestEnemy = FindClosestEnemy();

        if (closestEnemy == null || projectilePrefab == null)
        {
            return;
        }

        float distance = Vector2.Distance(transform.position, closestEnemy.transform.position);

        if (distance > maxTargetDistance)
        {
            return;
        }

        Vector2 direction = (closestEnemy.transform.position - transform.position).normalized;

        GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

        ProjectileBase projectileScript = projectile.GetComponent<ProjectileBase>();

        if (projectileScript != null)
        {
            projectileScript.damage = GetFinalDamage();
            projectileScript.SetDirection(direction);
        }
    }

    GameObject FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        GameObject closestEnemy = null;
        float minDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance < minDistance)
            {
                minDistance = distance;
                closestEnemy = enemy;
            }
        }

        return closestEnemy;
    }

    void OnDrawGizmosSelected()
    {
        if (!useProjectileAttack)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
