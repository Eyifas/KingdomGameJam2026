using UnityEngine;
using System.Collections.Generic;

[DefaultExecutionOrder(-100)]
public class MagneticBond : MonoBehaviour
{
    public Transform player1;
    public Transform player2;

    public float distance;
    public float magneticRange = 3.5f;
    public float magneticStrength = 5f;
    public bool isInRange;

    public float lockDuration = 1f;
    public float separationSpeed = 4f;
    public float separationDuration = 0.3f;

    public bool isLocked;

    // BOND HEALING
    public int healAmount = 5;
    public float healDelay = 0.25f;

    // BOND KNOCKBACK
    [Header("Bond Knockback")]

    public float knockbackRadius = 2.5f;
    public float knockbackSpeed = 5f;
    public float knockbackDuration = 0.3f;

    private bool hasHealedThisLock;

    private Collider2D collider1;
    private Collider2D collider2;

    private PlayerHealth health1;
    private PlayerHealth health2;

    private float lockTimer;
    private float separationTimer;

    public bool IsSeparating => separationTimer > 0f;

    private Vector2 separationDirection;

    private void Awake()
    {
        collider1 = player1.GetComponent<Collider2D>();
        collider2 = player2.GetComponent<Collider2D>();

        health1 = player1.GetComponent<PlayerHealth>();
        health2 = player2.GetComponent<PlayerHealth>();
    }

    private void FixedUpdate()
    {
        // Bir oyuncu öldüyse manyetik bağ sona erer.
        if (health1.isDead || health2.isDead)
        {
            isLocked = false;
            isInRange = false;

            lockTimer = 0f;
            separationTimer = 0f;

            hasHealedThisLock = false;

            return;
        }

        distance = Vector2.Distance(
            player1.position,
            player2.position
        );

        isInRange = distance <= magneticRange;

        if (isLocked)
        {
            lockTimer -= Time.fixedDeltaTime;

            float elapsedTime =
                lockDuration - lockTimer;

            // Birleşme sırasında iyileştir.
            if (!hasHealedThisLock &&
                elapsedTime >= healDelay &&
                lockTimer > 0f)
            {
                hasHealedThisLock = true;

                health1.Heal(healAmount);
                health2.Heal(healAmount);
            }

            // Birleşme süresi tamamlandı.
            if (lockTimer <= 0f)
            {
                isLocked = false;
                separationTimer = separationDuration;

                // Ayrılma anında iskeletleri savur.
                KnockbackEnemies();
            }

            return;
        }

        if (separationTimer > 0f)
        {
            separationTimer -= Time.fixedDeltaTime;
            return;
        }

        ColliderDistance2D contact =
            collider1.Distance(collider2);

        if (contact.isValid && contact.distance <= 0.03f)
        {
            isLocked = true;
            lockTimer = lockDuration;

            hasHealedThisLock = false;

            separationDirection =
                ((Vector2)player2.position -
                 (Vector2)player1.position).normalized;

            if (separationDirection == Vector2.zero)
                separationDirection = Vector2.right;
        }
    }

    // YAKINDAKİ İSKELETLERİ SAVUR
    private void KnockbackEnemies()
    {
        // İki oyuncunun birleştiği merkez.
        Vector2 center =
            ((Vector2)player1.position +
             (Vector2)player2.position) / 2f;

        Collider2D[] nearbyObjects =
            Physics2D.OverlapCircleAll(
                center,
                knockbackRadius
            );

        // İki collider yüzünden aynı iskeleti
        // birden fazla kez savurmayı engelle.
        HashSet<EnemyMovement> affectedEnemies =
            new HashSet<EnemyMovement>();

        foreach (Collider2D nearby in nearbyObjects)
        {
            EnemyMovement enemy =
                nearby.GetComponentInParent<EnemyMovement>();

            if (enemy == null || !enemy.enabled)
                continue;

            if (!affectedEnemies.Add(enemy))
                continue;

            enemy.ApplyKnockback(
                center,
                knockbackSpeed,
                knockbackDuration
            );
        }
    }

    public Vector2 GetVelocity(
        Transform player, Vector2 movementVelocity)
    {
        if (health1.isDead || health2.isDead)
            return movementVelocity;

        if (isLocked)
            return Vector2.zero;

        if (separationTimer > 0f)
        {
            return player == player1
                ? -separationDirection * separationSpeed
                : separationDirection * separationSpeed;
        }

        return movementVelocity +
            GetMagneticVelocity(player);
    }

    public Vector2 GetMagneticVelocity(Transform player)
    {
        if (health1.isDead || health2.isDead)
            return Vector2.zero;

        Transform otherPlayer =
            player == player1 ? player2 : player1;

        Vector2 direction =
            (Vector2)otherPlayer.position -
            (Vector2)player.position;

        float currentDistance = direction.magnitude;

        if (currentDistance >= magneticRange ||
            currentDistance <= 0.001f)
        {
            return Vector2.zero;
        }

        float strength =
            1f - currentDistance / magneticRange;

        return direction.normalized *
            magneticStrength * strength;
    }
}
