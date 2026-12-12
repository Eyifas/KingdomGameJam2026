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

    // Shield sistemi
    private PlayerShield playerShield;

    // Hasar efekti
    public Color damageColor = Color.red;
    public float flashDuration = 0.15f;

    // İyileşme efektleri
    public ParticleSystem healEffect;
    public Color healColor = Color.green;
    public float healFlashDuration = 1f;

    private float healFlashUntil;

    // İyileşme yazısı
    public FloatingHealText healTextPrefab;
    public float healTextOffset = 0.8f;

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

        playerShield = GetComponent<PlayerShield>();

        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;

        sprites = GetComponentsInChildren<SpriteRenderer>();
        originalColors = new Color[sprites.Length];

        for (int i = 0; i < sprites.Length; i++)
        {
            originalColors[i] = sprites[i].color;
        }
    }

    private void LateUpdate()
    {
        // Ayrılınca veya ölünce iyileşme efektini durdur.
        if (isDead || magneticBond == null ||
            !magneticBond.isLocked ||
            (otherPlayer != null && otherPlayer.isDead))
        {
            healFlashUntil = 0f;

            if (healEffect != null && healEffect.isEmitting)
            {
                healEffect.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmitting
                );
            }
        }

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

        // İyileşme sırasında yeşil renk.
        if (otherPlayer != null &&
            !otherPlayer.isDead &&
            magneticBond.isLocked &&
            Time.time < healFlashUntil)
        {
            ApplyBondColor(healColor);
        }

        // Birleşme sırasında mor renk.
        else if (otherPlayer != null &&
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

        // Orijinal renge dön.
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

    // FİZİKSEL COLLIDER

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckDamage(collision.collider);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckDamage(collision.collider);
    }

    // VÜCUT HASAR COLLIDER'I

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        CheckDamage(other);
    }

    // HASAR KONTROLÜ

    private void CheckDamage(Collider2D other)
    {
        if (isDead)
            return;

        // Kalkan aktifken hasar alma.
        if (playerShield != null &&
            playerShield.IsShieldActive)
            return;

        EnemyMovement enemy =
            other.GetComponentInParent<EnemyMovement>();

        if (enemy == null || !enemy.enabled)
            return;

        // İki collider aynı anda temas etse bile
        // yalnızca cooldown süresine göre hasar al.
        if (Time.time >= nextDamageTime)
        {
            TakeDamage(enemyDamage);
            nextDamageTime = Time.time + damageCooldown;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        // Kalkan aktifken bütün hasarları engelle.
        if (playerShield != null &&
            playerShield.IsShieldActive)
            return;

        currentHealth = Mathf.Max(
            0, currentHealth - damage
        );

        healthBar.value = currentHealth;

        if (currentHealth == 0)
        {
            Die();
        }
        else
        {
            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);

            flashCoroutine =
                StartCoroutine(DamageFlash());
        }
    }

    // BOND HEALING

    public void Heal(int amount)
    {
        if (isDead || currentHealth >= maxHealth ||
            amount <= 0)
            return;

        int previousHealth = currentHealth;

        currentHealth = Mathf.Min(
            maxHealth, currentHealth + amount
        );

        int actualHeal =
            currentHealth - previousHealth;

        healthBar.value = currentHealth;

        // Yeşil renk efekti.
        healFlashUntil =
            Time.time + healFlashDuration;

        // İyileşme parçacıkları.
        if (healEffect != null)
        {
            healEffect.Play();
        }

        // Yükselen iyileşme yazısı.
        if (healTextPrefab != null && actualHeal > 0)
        {
            Vector3 textPosition =
                transform.position +
                Vector3.up * healTextOffset;

            FloatingHealText floatingText = Instantiate(
                healTextPrefab,
                textPosition,
                Quaternion.identity
            );

            floatingText.Initialize(actualHeal);
        }
    }

    // HASAR RENK EFEKTİ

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

    // ÖLÜM SİSTEMİ

    private void Die()
    {
        isDead = true;

        healFlashUntil = 0f;

        // İyileşme efektini durdur.
        if (healEffect != null)
        {
            healEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }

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

        // Ölen karakterin üzerinden geçilebilsin.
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
