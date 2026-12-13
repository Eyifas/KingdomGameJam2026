using UnityEngine;

public class ShockwavePowerUp : MonoBehaviour
{
    public float shockwaveRadius = 2.5f;

    public GameObject shockwaveEffect;
    public GameObject shockwavePickupEffect;

    private bool isCollected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected)
            return;

        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player == null || player.isDead)
            return;

        PlayerShooting shooting =
            player.GetComponent<PlayerShooting>();

        if (shooting == null)
            return;

        isCollected = true;

        // SES EFEKTLERİ
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySound(
                AudioManager.Instance.pickupSound,
                0.7f
            );

            AudioManager.Instance.PlaySound(
                AudioManager.Instance.shockwaveSound,
                0.8f
            );
        }

        // Toplama patlaması
        if (shockwavePickupEffect != null)
        {
            Instantiate(
                shockwavePickupEffect,
                player.transform.position,
                Quaternion.identity
            );
        }

        // Büyük enerji dalgası
        if (shockwaveEffect != null)
        {
            Instantiate(
                shockwaveEffect,
                player.transform.position,
                Quaternion.identity
            );
        }

        Collider2D[] nearbyObjects =
            Physics2D.OverlapCircleAll(
                player.transform.position,
                shockwaveRadius
            );

        foreach (Collider2D nearby in nearbyObjects)
        {
            EnemyDeath enemy =
                nearby.GetComponentInParent<EnemyDeath>();

            if (enemy == null)
                continue;

            enemy.Die(shooting.playerID);
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            shockwaveRadius
        );
    }
}