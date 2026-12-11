using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed = 2f;

    public Transform player1;
    public Transform player2;

    private Rigidbody2D rb;
    private Transform target;

    private PlayerHealth health1;
    private PlayerHealth health2;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        health1 = player1.GetComponent<PlayerHealth>();
        health2 = player2.GetComponent<PlayerHealth>();
    }

    private void FixedUpdate()
    {
        bool p1Alive = !health1.isDead;
        bool p2Alive = !health2.isDead;

        if (!p1Alive && !p2Alive)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (!p1Alive)
        {
            target = player2;
        }
        else if (!p2Alive)
        {
            target = player1;
        }
        else
        {
            float distance1 = Vector2.Distance(
                transform.position, player1.position);

            float distance2 = Vector2.Distance(
                transform.position, player2.position);

            target = distance1 < distance2
                ? player1 : player2;
        }

        Vector2 direction =
            ((Vector2)target.position -
             rb.position).normalized;

        rb.linearVelocity = direction * moveSpeed;
    }
}
