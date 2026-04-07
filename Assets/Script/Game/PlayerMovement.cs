using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private PlayerStats playerStats;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerStats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;
    }

    void FixedUpdate()
    {
        float finalSpeed = moveSpeed;

        if (playerStats != null)
        {
            finalSpeed += playerStats.bonusMoveSpeed;
        }

        rb.MovePosition(rb.position + movement * finalSpeed * Time.fixedDeltaTime);
    }
}