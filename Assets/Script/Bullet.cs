using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 3f;

    private int ownerID;
    private bool hasHit;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    public void Initialize(Vector2 direction, int playerID)
    {
        ownerID = playerID;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        rb.linearVelocity = direction.normalized * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        EnemyDeath enemy =
            other.GetComponentInParent<EnemyDeath>();

        if (enemy == null)
            return;

        if (enemy.Die(ownerID))
        {
            hasHit = true;

            Destroy(gameObject);
        }
    }
}