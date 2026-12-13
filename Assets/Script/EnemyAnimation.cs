using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    [Header("Attack Settings")]
    public float attackDuration = 0.33f;

    private Rigidbody2D rb;

    private string currentAnimation;
    private Vector2 lastDirection = Vector2.down;

    private float attackEndTime;
    private bool isAttacking;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // Saldırı sırasında yürüme animasyonuna geçme.
        if (isAttacking)
        {
            if (Time.time < attackEndTime)
                return;

            isAttacking = false;
            currentAnimation = null;
        }

        Vector2 movement = rb.linearVelocity;

        bool isMoving = movement.sqrMagnitude > 0.01f;

        if (isMoving)
        {
            lastDirection = movement.normalized;
        }

        string animationName =
            "Walk" + GetDirectionName(lastDirection);

        spriteRenderer.flipX = lastDirection.x < -0.38f;

        animator.speed = isMoving ? 1f : 0f;

        if (currentAnimation != animationName)
        {
            animator.Play(animationName, 0, 0f);
            currentAnimation = animationName;
        }
    }

    public void PlayAttack(Vector2 direction)
    {
      Debug.Log("ISKELET SALDIRIYOR");
        if (isAttacking)
            return;

        if (direction.sqrMagnitude > 0.001f)
        {
            lastDirection = direction.normalized;
        }

        isAttacking = true;

        attackEndTime = Time.time + attackDuration;

        spriteRenderer.flipX = lastDirection.x < -0.38f;

        string animationName =
            "Attack" + GetDirectionName(lastDirection);

        animator.speed = 1f;

        animator.Play(animationName, 0, 0f);

        currentAnimation = animationName;
    }

    private string GetDirectionName(Vector2 direction)
    {
        bool horizontal = Mathf.Abs(direction.x) > 0.38f;
        bool vertical = Mathf.Abs(direction.y) > 0.38f;

        if (horizontal && vertical)
        {
            return direction.y > 0
                ? "DiagonalBack"
                : "DiagonalFront";
        }

        if (horizontal)
            return "Side";

        if (direction.y > 0)
            return "Back";

        return "Front";
    }
}