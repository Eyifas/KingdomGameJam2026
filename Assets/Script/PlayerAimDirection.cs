using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class PlayerAimDirection : MonoBehaviour
{
    public InputActionReference moveAction;
    public MagneticBond magneticBond;
    public PlayerHealth playerHealth;

    public float diagonalTolerance = 0.08f;

    public Vector2 CurrentDirection { get; private set; }
        = Vector2.down;

    public bool IsMoving { get; private set; }

    private Vector2 pendingDirection;
    private float pendingStartTime;

    private void Update()
    {
        Vector2 movement =
            moveAction.action.ReadValue<Vector2>();

        IsMoving = movement.sqrMagnitude > 0.01f;

        // Birleşirken veya ölünce yönü koru.
        if ((magneticBond != null && magneticBond.isLocked) ||
            (playerHealth != null && playerHealth.isDead))
        {
            IsMoving = false;
        }

        // Durduğunda son bakış yönünü koru.
        if (!IsMoving)
        {
            pendingDirection = Vector2.zero;
            return;
        }

        // Yönü 45 derecelik açılara sabitle.
        float angle = Mathf.Atan2(
            movement.y, movement.x
        ) * Mathf.Rad2Deg;

        angle = Mathf.Round(angle / 45f) * 45f;

        float radians = angle * Mathf.Deg2Rad;

        Vector2 newDirection = new Vector2(
            Mathf.Cos(radians),
            Mathf.Sin(radians)
        );

        bool wasDiagonal =
            IsDiagonal(CurrentDirection);

        bool newDiagonal =
            IsDiagonal(newDirection);

        // Çaprazdan komşu düz yöne geçerken
        // kısa süre bekle.
        if (wasDiagonal && !newDiagonal &&
            Vector2.Dot(CurrentDirection, newDirection) > 0.5f)
        {
            if (pendingDirection != newDirection)
            {
                pendingDirection = newDirection;
                pendingStartTime = Time.time;
            }

            if (Time.time - pendingStartTime <
                diagonalTolerance)
                return;
        }

        CurrentDirection = newDirection;
        pendingDirection = Vector2.zero;
    }

    private bool IsDiagonal(Vector2 direction)
    {
        return Mathf.Abs(direction.x) > 0.1f &&
               Mathf.Abs(direction.y) > 0.1f;
    }
}