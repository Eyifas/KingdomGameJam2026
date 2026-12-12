using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class MagneticBond : MonoBehaviour
{
    public Transform player1;
    public Transform player2;

    [Header("Magnetic Settings")]
    public float magneticRange = 3.5f;
    public float magneticStrength = 5f;

    public bool isInRange;

    [Header("Lock Settings")]
    public float lockDuration = 1f;
    public float separationSpeed = 4f;
    public float separationDuration = 0.3f;

    public bool isLocked;

    [Header("Bond Healing")]
    public int healAmount = 5;
    public float healDelay = 0.25f;

    [Header("Bond Knockback")]
    public float knockbackRadius = 2.5f;
    public float knockbackSpeed = 7f;
    public float knockbackDuration = 0.4f;

    private bool hasHealedThisLock;

    private Collider2D collider1;
    private Collider2D collider2;

    private PlayerHealth health1;
    private PlayerHealth health2;

    private float lockTimer;
    private float separationTimer;

    private Vector2 separationDirection;

    public bool IsSeparating =>
        separationTimer > 0f;

    // YENİ: Manyetik bağın geçici olarak kapanması.
    private bool IsBondDisabled =>
        health1 == null ||
        health2 == null ||
        health1.isDead ||
        health2.isDead ||
        health1.IsReviveProtected ||
        health2.IsReviveProtected;

    private void Awake()
    {
        collider1 = player1.GetComponent<Collider2D>();
        collider2 = player2.GetComponent<Collider2D>();

        health1 = player1.GetComponent<PlayerHealth>();
        health2 = player2.GetComponent<PlayerHealth>();
    }

    private void FixedUpdate()
    {
        // Oyunculardan biri ölü veya yeni canlandıysa
        // manyetik bağ tamamen devre dışı kalır.
        if (IsBondDisabled)
        {
            isLocked = false;
            isInRange = false;

            lockTimer = 0f;
            separationTimer = 0f;

            hasHealedThisLock = false;

            return;
        }

        float distance = Vector2.Distance(
            player1.position,
            player2.position
        );

        isInRange = distance <= magneticRange;

        // YAPIŞMA SİSTEMİ
        if (isLocked)
        {
            lockTimer -= Time.fixedDeltaTime;

            float elapsedTime =
                lockDuration - lockTimer;

            // Birleşme sırasında can yenileme.
            if (!hasHealedThisLock &&
                elapsedTime >= healDelay &&
                lockTimer > 0f)
            {
                health1.Heal(healAmount);
                health2.Heal(healAmount);

                hasHealedThisLock = true;
            }

            // Yapışma süresi tamamlandı.
            if (lockTimer <= 0f)
            {
                isLocked = false;

                separationTimer = separationDuration;

                KnockbackEnemies();
            }

            return;
        }

        // AYRILMA SİSTEMİ
        if (separationTimer > 0f)
        {
            separationTimer -= Time.fixedDeltaTime;
            return;
        }

        // Oyuncular temas ettiğinde birleş.
        ColliderDistance2D colliderDistance =
            collider1.Distance(collider2);

        if (colliderDistance.isValid &&
            colliderDistance.distance <= 0.03f)
        {
            isLocked = true;

            lockTimer = lockDuration;
            hasHealedThisLock = false;

            separationDirection =
                ((Vector2)(player2.position -
                           player1.position)).normalized;

            if (separationDirection == Vector2.zero)
            {
                separationDirection = Vector2.right;
            }
        }
    }

    // OYUNCU HAREKETİ
    public Vector2 GetVelocity(
        Transform player,
        Vector2 movementVelocity)
    {
        // Ölü veya yeni canlanan oyuncu varsa
        // normal hareket devam eder.
        if (IsBondDisabled)
        {
            return movementVelocity;
        }

        // Yapışırken hareket etme.
        if (isLocked)
        {
            return Vector2.zero;
        }

        // Oyuncuları birbirinden ayır.
        if (separationTimer > 0f)
        {
            if (player == player1)
            {
                return -separationDirection *
                       separationSpeed;
            }
            else
            {
                return separationDirection *
                       separationSpeed;
            }
        }

        // Normal hareket + manyetik çekim.
        return movementVelocity +
               GetMagneticVelocity(player);
    }

    // MANYETİK ÇEKİM
    public Vector2 GetMagneticVelocity(Transform player)
    {
        // Canlanma korumasında çekim uygulanmaz.
        if (IsBondDisabled)
        {
            return Vector2.zero;
        }

        Transform otherPlayer =
            player == player1 ? player2 : player1;

        Vector2 direction =
            otherPlayer.position - player.position;

        float distance = direction.magnitude;

        if (distance > magneticRange ||
            distance <= 0.001f)
        {
            return Vector2.zero;
        }

        float strength =
            (1f - distance / magneticRange) *
            magneticStrength;

        return direction.normalized * strength;
    }

    // İSKELETLERİ SAVURMA
    private void KnockbackEnemies()
    {
        Vector2 center =
            ((Vector2)player1.position +
             (Vector2)player2.position) / 2f;

        Collider2D[] nearbyColliders =
            Physics2D.OverlapCircleAll(
                center,
                knockbackRadius
            );

        HashSet<EnemyMovement> affectedEnemies =
            new HashSet<EnemyMovement>();

        foreach (Collider2D col in nearbyColliders)
        {
            EnemyMovement enemy =
                col.GetComponentInParent<EnemyMovement>();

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
}
