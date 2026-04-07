using UnityEngine;

public class ExplosionDamage : MonoBehaviour
{
    public float radius = 2f;
    public int damage = 2;
    public LayerMask enemyLayer;
    private bool hasExploded = false;

    void Start()
    {
        Explode();
    }

    void Explode()
    {
        if (hasExploded)
        {
            return;
        }

        hasExploded = true;

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, radius, enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}