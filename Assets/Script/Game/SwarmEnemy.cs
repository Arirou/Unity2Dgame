using UnityEngine;

public class SwarmEnemy : MonoBehaviour
{
    public float speed = 5f;
    public float lifetime = 8f;

    private Vector2 moveDirection;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            moveDirection = ((Vector2)player.transform.position - (Vector2)transform.position).normalized;
        }

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += (Vector3)(moveDirection * speed * Time.deltaTime);
    }
}