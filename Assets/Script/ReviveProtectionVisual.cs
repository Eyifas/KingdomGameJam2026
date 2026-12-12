using UnityEngine;

[DefaultExecutionOrder(100)]
public class ReviveProtectionVisual : MonoBehaviour
{
    public float blinkSpeed = 5f;
    public float minimumAlpha = 0.35f;

    private PlayerHealth playerHealth;
    private SpriteRenderer[] sprites;
    private float[] originalAlphas;

    private bool wasProtected;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();

        sprites = playerHealth.aliveVisual
            .GetComponentsInChildren<SpriteRenderer>(true);

        originalAlphas = new float[sprites.Length];

        for (int i = 0; i < sprites.Length; i++)
        {
            originalAlphas[i] = sprites[i].color.a;
        }
    }

    private void LateUpdate()
    {
        if (playerHealth.IsReviveProtected)
        {
            float alpha = Mathf.Lerp(
                minimumAlpha,
                1f,
                Mathf.PingPong(Time.time * blinkSpeed, 1f)
            );

            for (int i = 0; i < sprites.Length; i++)
            {
                Color color = sprites[i].color;

                color.a = originalAlphas[i] * alpha;

                sprites[i].color = color;
            }

            wasProtected = true;
        }
        else if (wasProtected)
        {
            for (int i = 0; i < sprites.Length; i++)
            {
                Color color = sprites[i].color;

                color.a = originalAlphas[i];

                sprites[i].color = color;
            }

            wasProtected = false;
        }
    }
}