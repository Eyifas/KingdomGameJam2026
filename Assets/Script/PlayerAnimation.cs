using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    private PlayerAimDirection aimDirection;

    private string currentAnimation;

    private void Awake()
    {
        aimDirection = GetComponent<PlayerAimDirection>();
    }

    private void Update()
    {
        if (aimDirection == null)
            return;

        Vector2 lastDirection =
            aimDirection.CurrentDirection;

        bool isMoving = aimDirection.IsMoving;

        string direction;

        bool horizontal =
            Mathf.Abs(lastDirection.x) > 0.1f;

        bool vertical =
            Mathf.Abs(lastDirection.y) > 0.1f;

        // Çapraz yönler
        if (horizontal && vertical)
        {
            if (lastDirection.y > 0)
                direction = "DiagonalBack";
            else
                direction = "DiagonalFront";
        }

        // Yan yönler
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

        string animationName =
            (isMoving ? "Walk" : "Idle") + direction;

        if (currentAnimation != animationName)
        {
            animator.Play(animationName, 0, 0f);

            currentAnimation = animationName;
        }
    }
}
