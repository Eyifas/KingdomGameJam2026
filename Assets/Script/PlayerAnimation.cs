using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimation : MonoBehaviour
{
    public InputActionReference moveAction;

    public Animator animator;
    public SpriteRenderer spriteRenderer;

    public MagneticBond magneticBond;
    public PlayerHealth playerHealth;

    private Vector2 lastDirection = Vector2.down;

    private string currentAnimation;

    private void Update()
    {
        Vector2 movement =
            moveAction.action.ReadValue<Vector2>();

        bool isMoving = movement.sqrMagnitude > 0.01f;

        // Birleşirken yürüme animasyonunu durdur.
        if (magneticBond != null && magneticBond.isLocked)
            isMoving = false;

        // Ölen karakter yürümesin.
        if (playerHealth != null && playerHealth.isDead)
            isMoving = false;

        // Son hareket yönünü kaydet.
        if (isMoving)
            lastDirection = movement.normalized;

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

        // Sol tarafa bakarken görseli aynala.
        spriteRenderer.flipX =
            horizontal && lastDirection.x < 0;

        // Yürüme veya durma animasyonunu seç.
        string animationName =
            (isMoving ? "Walk" : "Idle") + direction;

        // Aynı animasyonu sürekli baştan başlatma.
        if (currentAnimation != animationName)
        {
            animator.Play(animationName);
            currentAnimation = animationName;
        }
    }
}
