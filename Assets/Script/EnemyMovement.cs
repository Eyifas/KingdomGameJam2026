using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed = 2f;

    public Transform player1;
    public Transform player2;
    public Transform exitPoint;

    private Rigidbody2D rb;
    private Transform target;

    private PlayerHealth health1;
    private PlayerHealth health2;

    // BOND KNOCKBACK
    private float knockbackTimer;
    private Vector2 knockbackVelocity;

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

        // Savrulurken oyuncuyu takip etme.
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;

            rb.linearVelocity = knockbackVelocity;

            return;
        }

        // Önce kapıdan çık.
        if (exitPoint != null)
        {
            Vector2 direction =
                (Vector2)exitPoint.position - rb.position;

            if (direction.magnitude > 0.1f)
            {
                float speed = Mathf.Min(
                    moveSpeed,
                    direction.magnitude / Time.fixedDeltaTime
                );

                rb.linearVelocity =
                    direction.normalized * speed;

                return;
            }

            exitPoint = null;
        }

        // Kapıdan çıktıktan sonra oyuncuyu takip et.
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

        Vector2 targetDirection =
            ((Vector2)target.position -
             rb.position).normalized;

        rb.linearVelocity =
            targetDirection * moveSpeed;
    }

    // İskeleti geriye doğru savur.
    public void ApplyKnockback(
        Vector2 origin,
        float speed,
        float duration)
    {
        if (!enabled)
            return;

        Vector2 direction =
            rb.position - origin;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = Vector2.right;
        }

        knockbackVelocity =
            direction.normalized * speed;

        knockbackTimer = duration;

        rb.linearVelocity = knockbackVelocity;
    }
}
