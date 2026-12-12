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

    private PlayerShield playerShield;
    private PlayerAimDirection aimDirection;

    // ÖLÜM GÖRSELLERİ
    [Header("Death Visuals")]

    public GameObject aliveVisual;
    public GameObject deadVisual;
    public GameObject aimPivot;

    public Sprite deathFront;
    public Sprite deathBack;
    public Sprite deathSide;
    public Sprite deathDiagonalFront;
    public Sprite deathDiagonalBack;

    // HASAR EFEKTİ
    public Color damageColor = Color.red;
    public float flashDuration = 0.15f;

    // İYİLEŞME EFEKTİ
    public ParticleSystem healEffect;
    public Color healColor = Color.green;
    public float healFlashDuration = 1f;

    private float healFlashUntil;

    public FloatingHealText healTextPrefab;
    public float healTextOffset = 0.8f;

    // MANYETİK BAĞ
    public MagneticBond magneticBond;

    public Color lockColor =
        new Color(0.7f, 0.4f, 1f);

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
        aimDirection = GetComponent<PlayerAimDirection>();

        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;

        // Sadece yaşayan karakterin renklerini yönet.
        sprites = aliveVisual != null
            ? aliveVisual.GetComponentsInChildren<SpriteRenderer>()
            : GetComponentsInChildren<SpriteRenderer>();

        originalColors = new Color[sprites.Length];

        for (int i = 0; i < sprites.Length; i++)
        {
            originalColors[i] = sprites[i].color;
        }

        if (deadVisual != null)
            deadVisual.SetActive(false);
    }

    private void LateUpdate()
    {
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

        if (separating && !wasSeparating)
        {
            separationFlashUntil =
                Time.time + separationFlashDuration;
        }

        wasSeparating = separating;

        if (flashCoroutine != null)
            return;

        if (otherPlayer != null &&
            !otherPlayer.isDead &&
            magneticBond.isLocked &&
            Time.time < healFlashUntil)
        {
            ApplyBondColor(healColor);
        }
        else if (otherPlayer != null &&
                 !otherPlayer.isDead &&
                 magneticBond.isLocked)
        {
            ApplyBondColor(lockColor);
        }
        else if (otherPlayer != null &&
                 !otherPlayer.isDead &&
                 Time.time < separationFlashUntil)
        {
            ApplyBondColor(separationColor);
        }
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

    // COLLIDER SİSTEMİ

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckDamage(collision.collider);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckDamage(collision.collider);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        CheckDamage(other);
    }

    private void CheckDamage(Collider2D other)
    {
        if (isDead)
            return;

        if (playerShield != null &&
            playerShield.IsShieldActive)
            return;

        EnemyMovement enemy =
            other.GetComponentInParent<EnemyMovement>();

        if (enemy == null || !enemy.enabled)
            return;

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

        healFlashUntil =
            Time.time + healFlashDuration;

        if (healEffect != null)
            healEffect.Play();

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

    private IEnumerator DamageFlash()
    {
        for (int i = 0; i < sprites.Length; i++)
        {
            Color tint = damageColor;
            tint.a = originalColors[i].a;
            sprites[i].color = tint;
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

    // SEKİZ YÖNLÜ ÖLÜM GÖRSELİ

    private void ShowDeathVisual()
    {
        if (deadVisual == null)
            return;

        Vector2 direction = aimDirection != null
            ? aimDirection.CurrentDirection
            : Vector2.down;

        SpriteRenderer deadRenderer =
            deadVisual.GetComponentInChildren<SpriteRenderer>(true);

        if (deadRenderer == null)
            return;

        bool horizontal =
            Mathf.Abs(direction.x) > 0.1f;

        bool vertical =
            Mathf.Abs(direction.y) > 0.1f;

        Sprite selectedSprite;

        if (horizontal && vertical)
        {
            selectedSprite = direction.y > 0
                ? deathDiagonalBack
                : deathDiagonalFront;
        }
        else if (horizontal)
        {
            selectedSprite = deathSide;
        }
        else if (direction.y > 0)
        {
            selectedSprite = deathBack;
        }
        else
        {
            selectedSprite = deathFront;
        }

        if (selectedSprite != null)
            deadRenderer.sprite = selectedSprite;

        deadRenderer.flipX =
            horizontal && direction.x < 0;

        deadRenderer.color = Color.white;

        deadVisual.SetActive(true);
    }

    // ÖLÜM SİSTEMİ

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        healFlashUntil = 0f;

        if (healEffect != null)
        {
            healEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }

        ResetColors();

        // Ölüm görselini göster.
        ShowDeathVisual();

        // Yaşayan karakteri gizle.
        if (aliveVisual != null)
            aliveVisual.SetActive(false);

        // Nişangâhı gizle.
        if (aimPivot != null)
            aimPivot.SetActive(false);

        // Fiziksel çarpışmayı kaldır.
        foreach (Collider2D col in
                 GetComponentsInChildren<Collider2D>())
        {
            col.isTrigger = true;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        rb.bodyType = RigidbodyType2D.Kinematic;

        // Hareketi kapat.
        if (GetComponent<Player1Movement>() != null)
            GetComponent<Player1Movement>().enabled = false;

        if (GetComponent<Player2Movement>() != null)
            GetComponent<Player2Movement>().enabled = false;

        // Ateş etmeyi kapat.
        if (GetComponent<PlayerShooting>() != null)
            GetComponent<PlayerShooting>().enabled = false;

        // Animasyon kontrolünü kapat.
        if (GetComponent<PlayerAnimation>() != null)
            GetComponent<PlayerAnimation>().enabled = false;

        Debug.Log(gameObject.name + " öldü!");

        // İki oyuncu da ölürse oyun biter.
        if (otherPlayer != null && otherPlayer.isDead)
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
