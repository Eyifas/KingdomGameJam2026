using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 3f;

    public int ownerID;

    private Rigidbody2D rb;
    private bool hasHit;

    public void Initialize(Vector2 direction, int playerID)
    {
        rb = GetComponent<Rigidbody2D>();

        ownerID = playerID;

        rb.linearVelocity = direction.normalized * speed;

        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyMovement enemy =
            other.GetComponent<EnemyMovement>();

        if (enemy == null || !enemy.enabled || hasHit)
            return;

        hasHit = true;
        enemy.enabled = false;

        ScoreManager.Instance.AddKill(ownerID);

        // Power-up düşürme sistemi
        EnemyPowerUpDrop powerUpDrop =
            other.GetComponent<EnemyPowerUpDrop>();

        if (powerUpDrop != null)
        {
            powerUpDrop.TryDrop();
        }

        Destroy(other.gameObject);
        Destroy(gameObject);
    }
}
