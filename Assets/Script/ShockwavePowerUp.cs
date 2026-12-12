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

        // Küçük toplama patlaması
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

        // Yakındaki düşmanları bul.
        Collider2D[] nearbyObjects =
            Physics2D.OverlapCircleAll(
                player.transform.position,
                shockwaveRadius
            );

        foreach (Collider2D nearby in nearbyObjects)
        {
            EnemyMovement enemy =
                nearby.GetComponentInParent<EnemyMovement>();

            if (enemy == null || !enemy.enabled)
                continue;

            enemy.enabled = false;

            // Skoru doğru oyuncuya ver.
            ScoreManager.Instance.AddKill(shooting.playerID);

            // Power-up düşürme sistemi
            EnemyPowerUpDrop drop =
                enemy.GetComponent<EnemyPowerUpDrop>();

            if (drop != null)
                drop.TryDrop();

            Destroy(enemy.gameObject);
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
