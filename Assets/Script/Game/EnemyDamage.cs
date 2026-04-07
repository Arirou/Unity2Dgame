using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damage = 1;
    public float damageCooldown = 1f;

    private float timer;

    void Update()
    {
        timer -= Time.deltaTime;
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (timer <= 0f)
            {
                PlayerStats player = collision.gameObject.GetComponent<PlayerStats>();

                if (player != null)
                {
                    player.TakeDamage(damage);
                }

                timer = damageCooldown;
            }
        }
    }
}