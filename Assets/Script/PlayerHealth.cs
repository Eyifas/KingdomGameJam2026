using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public int enemyDamage = 10;
    public float damageCooldown = 1f;

    public Slider healthBar;
    public PlayerHealth otherPlayer;

    public bool isDead = false;

    // Hasar efekti
    public Color damageColor = Color.red;
    public float flashDuration = 0.15f;

    // Manyetik bağ efektleri
    public MagneticBond magneticBond;

    public Color lockColor = new Color(0.7f, 0.4f, 1f);
    public Color separationColor = Color.white;
    public float separationFlashDuration = 0.15f;

    private SpriteRenderer[] sprites;
    private Color[] originalColors;
    private Coroutine flashCoroutine;

    private float nextDamageTime;

    private bool wasSeparating;
    private bool bondTintApplied;
    private float separationFlashUntil;

    private void Awake()
    {
        currentHealth = maxHealth;
        isDead = false;

        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;

        // Orijinal karakter renklerini sakla.
        sprites = GetComponentsInChildren<SpriteRenderer>();
        originalColors = new Color[sprites.Length];

        for (int i = 0; i < sprites.Length; i++)
        {
            originalColors[i] = sprites[i].color;
        }
    }

    private void LateUpdate()
    {
        if (isDead || magneticBond == null)
            return;

        bool separating = magneticBond.IsSeparating;

        // Ayrılma anını kontrol et.
        if (separating && !wasSeparating)
        {
            separationFlashUntil =
                Time.time + separationFlashDuration;
        }

        wasSeparating = separating;

        // Hasar efekti öncelikli.
        if (flashCoroutine != null)
            return;

        // Birleşme sırasında mor renk.
        if (otherPlayer != null &&
            !otherPlayer.isDead &&
            magneticBond.isLocked)
        {
            ApplyBondColor(lockColor);
        }

        // Ayrılma sırasında beyaz renk.
        else if (otherPlayer != null &&
                 !otherPlayer.isDead &&
                 Time.time < separationFlashUntil)
        {
            ApplyBondColor(separationColor);
        }

        // Normal renge dön.
        else if (bondTintApplied)
        {
            ResetColors();
            bondTintApplied = false;
        }
    }

    private void ApplyBondColor(Color color)
    {
        for (int i = 0; i < sprites.Length; i++)
        {
            Color tint = color;
            tint.a = originalColors[i].a;
            sprites[i].color = tint;
        }

        bondTintApplied = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckDamage(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckDamage(collision);
    }

    private void CheckDamage(Collision2D collision)
    {
        if (isDead)
            return;

        if (collision.gameObject.GetComponent<EnemyMovement>() != null)
        {
            if (Time.time >= nextDamageTime)
            {
                TakeDamage(enemyDamage);
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        healthBar.value = currentHealth;

        if (currentHealth == 0)
        {
            Die();
        }
        else
        {
            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);

            flashCoroutine = StartCoroutine(DamageFlash());
        }
    }

    private IEnumerator DamageFlash()
    {
        foreach (SpriteRenderer sprite in sprites)
        {
            sprite.color = damageColor;
        }

        yield return new WaitForSeconds(flashDuration);

        ResetColors();

        flashCoroutine = null;
    }

    private void ResetColors()
    {
        for (int i = 0; i < sprites.Length; i++)
        {
            sprites[i].color = originalColors[i];
        }
    }

    private void Die()
    {
        isDead = true;

        // Hasar efektini durdur.
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }

        ResetColors();

        // Karakteri silik hale getir.
        foreach (SpriteRenderer sprite in
                 GetComponentsInChildren<SpriteRenderer>())
        {
            Color color = sprite.color;
            color.a = 0.35f;
            sprite.color = color;
        }

        // Karakterin üzerinden geçilebilsin.
        foreach (Collider2D col in
                 GetComponentsInChildren<Collider2D>())
        {
            col.isTrigger = true;
        }

        // Fiziksel hareketi durdur.
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;

        // Hareket sistemini kapat.
        if (GetComponent<Player1Movement>() != null)
            GetComponent<Player1Movement>().enabled = false;

        if (GetComponent<Player2Movement>() != null)
            GetComponent<Player2Movement>().enabled = false;

        // Ateş etme sistemini kapat.
        if (GetComponent<PlayerShooting>() != null)
            GetComponent<PlayerShooting>().enabled = false;

        Debug.Log(gameObject.name + " öldü!");

        // İki oyuncu da öldüğünde sonuçları kaydet.
        if (otherPlayer.isDead)
        {
            GameResults.player1Score =
                ScoreManager.Instance.player1Score;

            GameResults.player2Score =
                ScoreManager.Instance.player2Score;

            GameResults.survivalTime =
                ScoreManager.Instance.survivalTime;

            Time.timeScale = 1f;

            SceneManager.LoadScene("EndScene");
        }
    }
}
