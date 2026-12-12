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

    private float nextDamageTime;

    private void Awake()
    {
        currentHealth = maxHealth;
        isDead = false;

        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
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
    }

    private void Die()
    {
        isDead = true;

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

        // İki oyuncu da öldüğünde sahneyi değiştir.
        if (otherPlayer.isDead)
{
    GameResults.player1Score = ScoreManager.Instance.player1Score;
    GameResults.player2Score = ScoreManager.Instance.player2Score;
    GameResults.survivalTime = ScoreManager.Instance.survivalTime;

    Time.timeScale = 1f;
    SceneManager.LoadScene("EndScene");
}
    }
}
