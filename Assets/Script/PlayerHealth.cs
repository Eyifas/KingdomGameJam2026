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

    // CANLANDIRMA SİSTEMİ
    [Header("Revive Settings")]

    public float reviveRange = 1.5f;
    public float reviveDuration = 3f;
    public int reviveHealth = 30;
    public float reviveProtectionDuration = 2f;

    public ParticleSystem reviveEffect;

    private float reviveTimer;
    private float reviveProtectionUntil;

    public bool IsReviving =>
        isDead && reviveTimer > 0f;

    public float ReviveProgress =>
        Mathf.Clamp01(
            reviveTimer / Mathf.Max(0.01f, reviveDuration)
        );

    public bool IsReviveProtected =>
        !isDead && Time.time < reviveProtectionUntil;

    // FİZİK AYARLARI
    private Rigidbody2D rb;
    private RigidbodyType2D originalBodyType;

    private Collider2D[] playerColliders;
    private bool[] originalTriggerStates;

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
    public MagneticShake magneticShake;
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
    private float nextShieldSoundTime;

    private void PlayShieldHitSound()
    {
        if (AudioManager.Instance == null ||
            Time.time < nextShieldSoundTime)
            return;

        AudioManager.Instance.PlaySound(
            AudioManager.Instance.shieldHitSound, 0.6f);
        nextShieldSoundTime = Time.time + Mathf.Max(0.1f, damageCooldown);
    }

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

        // Başlangıç fizik ayarlarını sakla.
        rb = GetComponent<Rigidbody2D>();
        originalBodyType = rb.bodyType;

        playerColliders =
            GetComponentsInChildren<Collider2D>(true);

        originalTriggerStates =
            new bool[playerColliders.Length];

        for (int i = 0; i < playerColliders.Length; i++)
        {
            originalTriggerStates[i] =
                playerColliders[i].isTrigger;
        }

        // Yaşayan karakterin renklerini sakla.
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

    private void Update()
    {
        if (isDead)
            CheckRevive();
    }

    // CANLANDIRMA KONTROLÜ
    private void CheckRevive()
    {
        if (otherPlayer == null || otherPlayer.isDead)
        {
            reviveTimer = 0f;
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            otherPlayer.transform.position
        );

        // Diğer oyuncu yeterince yakınsa süreyi artır.
        if (distance <= reviveRange)
        {
            reviveTimer += Time.deltaTime;

            if (reviveTimer >= reviveDuration)
            {
                Revive();
            }
        }
        else
        {
            // Uzaklaşırsa süre sıfırlanır.
            reviveTimer = 0f;
        }
    }

    // YENİDEN CANLANMA
    private void Revive()
    {
        if (!isDead)
            return;

        isDead = false;
        reviveTimer = 0f;

        currentHealth =
            Mathf.Clamp(reviveHealth, 1, maxHealth);

        healthBar.value = currentHealth;

        // Geçici dokunulmazlık.
        reviveProtectionUntil =
            Time.time + reviveProtectionDuration;

        nextDamageTime = 0f;

        healFlashUntil = 0f;
        separationFlashUntil = 0f;

        wasSeparating = false;
        bondTintApplied = false;

        // Cesedi gizle.
        if (deadVisual != null)
            deadVisual.SetActive(false);

        // Yaşayan karakteri geri getir.
        if (aliveVisual != null)
            aliveVisual.SetActive(true);

        // Nişangâhı geri getir.
        if (aimPivot != null)
            aimPivot.SetActive(true);

        ResetColors();

        // Collider'ları eski hallerine döndür.
        for (int i = 0; i < playerColliders.Length; i++)
        {
            playerColliders[i].isTrigger =
                originalTriggerStates[i];
        }

        // Fizik sistemini geri aç.
        rb.bodyType = originalBodyType;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        // Animasyonu doğru duruşla başlat.
        if (aliveVisual != null)
        {
            Animator animator =
                aliveVisual.GetComponentInChildren<Animator>();

            if (animator != null)
            {
                Vector2 direction = aimDirection != null
                    ? aimDirection.CurrentDirection
                    : Vector2.down;

                animator.Play(
                    "Idle" + GetDirectionName(direction),
                    0,
                    0f
                );
            }
        }

        // Hareket sistemlerini geri aç.
        if (GetComponent<Player1Movement>() != null)
            GetComponent<Player1Movement>().enabled = true;

        if (GetComponent<Player2Movement>() != null)
            GetComponent<Player2Movement>().enabled = true;

        // Ateş etme sistemini geri aç.
        if (GetComponent<PlayerShooting>() != null)
            GetComponent<PlayerShooting>().enabled = true;

        // Animasyon kontrolünü geri aç.
        if (GetComponent<PlayerAnimation>() != null)
            GetComponent<PlayerAnimation>().enabled = true;

        // YENİ: Canlandırma patlaması.
        if (reviveEffect != null)
        {
            reviveEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            reviveEffect.Play();
        }

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound(
                AudioManager.Instance.healSound, 0.6f);

        Debug.Log(gameObject.name + " yeniden canlandı!");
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

    // HASAR KONTROLÜ
    private void CheckDamage(Collider2D other)
    {
        if (isDead || IsReviveProtected)
            return;

        // Shield aktifken hasar alma.
        if (playerShield != null &&
            playerShield.IsShieldActive)
        {
            EnemyMovement blockedEnemy =
                other.GetComponentInParent<EnemyMovement>();
            if (blockedEnemy != null && blockedEnemy.enabled)
                PlayShieldHitSound();
            return;
        }

        EnemyMovement enemy =
            other.GetComponentInParent<EnemyMovement>();

        if (enemy == null || !enemy.enabled)
            return;

        if (Time.time >= nextDamageTime)
        {
            // Saldıran iskeletin animasyonunu oynat.
            EnemyAnimation enemyAnimation =
                enemy.GetComponent<EnemyAnimation>();

            if (enemyAnimation != null)
            {
                Vector2 attackDirection =
                    transform.position - enemy.transform.position;

                enemyAnimation.PlayAttack(attackDirection);
            }

            TakeDamage(enemyDamage);
            nextDamageTime = Time.time + damageCooldown;
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || IsReviveProtected)
            return;

        if (playerShield != null &&
            playerShield.IsShieldActive)
        {
            if (damage > 0)
                PlayShieldHitSound();
            return;
        }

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
            if (damage > 0 && AudioManager.Instance != null)
                AudioManager.Instance.PlaySound(
                    AudioManager.Instance.playerHitSound, 0.6f);

            // Yalnızca hasar alan oyuncunun görselini sars.
            if (magneticShake != null && aliveVisual != null)
            {
                magneticShake.PlayHitShake(aliveVisual.transform);
            }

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

    // HASAR RENK EFEKTİ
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

    // YÖNÜ BELİRLE
    private string GetDirectionName(Vector2 direction)
    {
        bool horizontal =
            Mathf.Abs(direction.x) > 0.1f;

        bool vertical =
            Mathf.Abs(direction.y) > 0.1f;

        if (horizontal && vertical)
        {
            return direction.y > 0
                ? "DiagonalBack"
                : "DiagonalFront";
        }

        if (horizontal)
            return "Side";

        if (direction.y > 0)
            return "Back";

        return "Front";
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

        Sprite selectedSprite;

        switch (GetDirectionName(direction))
        {
            case "DiagonalBack":
                selectedSprite = deathDiagonalBack;
                break;

            case "DiagonalFront":
                selectedSprite = deathDiagonalFront;
                break;

            case "Side":
                selectedSprite = deathSide;
                break;

            case "Back":
                selectedSprite = deathBack;
                break;

            default:
                selectedSprite = deathFront;
                break;
        }

        if (selectedSprite != null)
            deadRenderer.sprite = selectedSprite;

        deadRenderer.flipX = direction.x < -0.1f;
        deadRenderer.color = Color.white;

        deadVisual.SetActive(true);
    }

    // ÖLÜM SİSTEMİ
    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySound(
                AudioManager.Instance.playerDeathSound, 0.8f);

        reviveTimer = 0f;
        reviveProtectionUntil = 0f;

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

        ShowDeathVisual();

        // Yaşayan karakteri gizle.
        if (aliveVisual != null)
            aliveVisual.SetActive(false);

        // Nişangâhı gizle.
        if (aimPivot != null)
            aimPivot.SetActive(false);

        // Cesedin üzerinden geçilebilsin.
        foreach (Collider2D col in playerColliders)
        {
            col.isTrigger = true;
        }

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
