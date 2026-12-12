using System.Collections;
using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
    public GameObject corpsePrefab;

    [Header("Corpse Settings")]
    public float visibleDuration = 1f;
    public float fadeDuration = 1f;

    private bool isDead;

    public bool Die(int playerID)
    {
        if (isDead)
            return false;

        isDead = true;

        // Hareketi durdur.
        EnemyMovement movement =
            GetComponent<EnemyMovement>();

        if (movement != null)
            movement.enabled = false;

        // Fizik sistemini kapat.
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        // Collider'ları kapat.
        foreach (Collider2D col in
                 GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        // Yaşayan iskeletin görselini gizle.
        foreach (SpriteRenderer sprite in
                 GetComponentsInChildren<SpriteRenderer>())
        {
            sprite.enabled = false;
        }

        // Animasyonu durdur.
        EnemyAnimation animation =
            GetComponent<EnemyAnimation>();

        if (animation != null)
            animation.enabled = false;

        // Skoru oyuncuya ver.
        ScoreManager.Instance.AddKill(playerID);

        // Power-up düşürme sistemi.
        EnemyPowerUpDrop drop =
            GetComponent<EnemyPowerUpDrop>();

        if (drop != null)
            drop.TryDrop();

        // Cesedi oluştur.
        if (corpsePrefab != null)
        {
            GameObject corpse = Instantiate(
                corpsePrefab,
                transform.position,
                Quaternion.identity
            );

            StartCoroutine(FadeCorpse(corpse));
        }
        else
        {
            Destroy(gameObject);
        }

        return true;
    }

    private IEnumerator FadeCorpse(GameObject corpse)
    {
        SpriteRenderer sprite =
            corpse.GetComponentInChildren<SpriteRenderer>();

        // İlk 1 saniye ceset olduğu gibi kalsın.
        yield return new WaitForSeconds(visibleDuration);

        if (sprite != null)
        {
            Color originalColor = sprite.color;

            float elapsedTime = 0f;

            // Sonraki 1 saniye yavaşça silinsin.
            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;

                Color color = originalColor;

                color.a = Mathf.Lerp(
                    originalColor.a,
                    0f,
                    elapsedTime / fadeDuration
                );

                sprite.color = color;

                yield return null;
            }
        }

        // Cesedi ve eski iskeleti tamamen sil.
        Destroy(corpse);
        Destroy(gameObject);
    }
}
