using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    private Rigidbody2D rb;
    private Vector2 lastDirection = Vector2.down;

    private string currentAnimation;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Vector2 movement = rb.linearVelocity;

        if (movement.sqrMagnitude > 0.01f)
        {
            lastDirection = movement.normalized;
        }

        string direction;

        bool horizontal =
            Mathf.Abs(lastDirection.x) > 0.38f;

        bool vertical =
            Mathf.Abs(lastDirection.y) > 0.38f;

        // Çapraz yönler
        if (horizontal && vertical)
        {
            if (lastDirection.y > 0)
                direction = "DiagonalBack";
            else
                direction = "DiagonalFront";
        }

        // Yan yön
        else if (horizontal)
        {
            direction = "Side";
        }

        // Arka yön
        else if (lastDirection.y > 0)
        {
            direction = "Back";
        }

        // Ön yön
        else
        {
            direction = "Front";
        }

        // Sol yönleri aynala.
        spriteRenderer.flipX =
            horizontal && lastDirection.x < 0;

        string animationName = "Walk" + direction;

        // Aynı animasyonu yeniden başlatma.
        if (currentAnimation != animationName)
        {
            animator.Play(animationName);
            currentAnimation = animationName;
        }

        // İskelet durursa animasyonu dondur.
        animator.speed =
            movement.sqrMagnitude > 0.01f ? 1f : 0f;
    }
}
