using UnityEngine;

public class XPOrb : MonoBehaviour
{
    public int xpAmount = 5;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerStats playerStats = collision.GetComponent<PlayerStats>();

            if (playerStats != null)
            {
                playerStats.AddXP(xpAmount);
            }

            Destroy(gameObject);
        }
    }
}