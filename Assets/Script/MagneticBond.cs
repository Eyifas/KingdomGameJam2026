using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class MagneticBond : MonoBehaviour
{
    public Transform player1;
    public Transform player2;

    [Header("Magnetic Settings")]
    public float magneticRange = 3.5f;
    public float magneticStrength = 5f;

    public bool isInRange;

    [Header("Lock Settings")]
    public float lockDuration = 1f;
    public float separationSpeed = 4f;
    public float separationDuration = 0.3f;

    public bool isLocked;

    [Header("Bond Healing")]
    public int healAmount = 5;
    public float healDelay = 0.25f;

    [Header("Bond Knockback")]
    public float knockbackRadius = 2.5f;
    public float knockbackSpeed = 7f;
    public float knockbackDuration = 0.4f;

    [Header("Audio Settings")]
    public float magneticVolume = 0.5f;
    public float healVolume = 0.6f;
    public float separationVolume = 0.5f;

    private AudioSource bondAudio;
    private bool hasHealedThisLock;
    private Collider2D collider1;
    private Collider2D collider2;
    private PlayerHealth health1;
    private PlayerHealth health2;
    private float lockTimer;
    private float separationTimer;
    private Vector2 separationDirection;

    public bool IsSeparating => separationTimer > 0f;

    private bool IsBondDisabled =>
        health1 == null || health2 == null ||
        health1.isDead || health2.isDead ||
        health1.IsReviveProtected || health2.IsReviveProtected;

    private void Awake()
    {
        collider1 = player1.GetComponent<Collider2D>();
        collider2 = player2.GetComponent<Collider2D>();
        health1 = player1.GetComponent<PlayerHealth>();
        health2 = player2.GetComponent<PlayerHealth>();

        // Bag seslerini diger efektlerden bagimsiz durdurabilmek icin.
        bondAudio = gameObject.AddComponent<AudioSource>();
        bondAudio.playOnAwake = false;
        bondAudio.loop = false;
        bondAudio.spatialBlend = 0f;
    }

    private void PlayBondSound(AudioClip clip, float volume)
    {
        StopBondSound();
        if (clip == null || bondAudio == null)
            return;

        AudioSource mainSource = AudioManager.Instance != null
            ? AudioManager.Instance.GetComponent<AudioSource>() : null;

        bondAudio.outputAudioMixerGroup = mainSource != null
            ? mainSource.outputAudioMixerGroup : null;
        bondAudio.volume = Mathf.Clamp01(volume *
            (mainSource != null ? mainSource.volume : 1f));
        bondAudio.clip = clip;
        bondAudio.Play();
    }

    private void StopBondSound()
    {
        if (bondAudio != null && bondAudio.isPlaying)
            bondAudio.Stop();
    }

    private void OnDisable()
    {
        StopBondSound();
    }

    private void FixedUpdate()
    {
        if (IsBondDisabled)
        {
            StopBondSound();
            isLocked = false;
            isInRange = false;
            lockTimer = 0f;
            separationTimer = 0f;
            hasHealedThisLock = false;
            return;
        }

        float distance = Vector2.Distance(player1.position, player2.position);
        isInRange = distance <= magneticRange;

        if (isLocked)
        {
            lockTimer -= Time.fixedDeltaTime;
            float elapsedTime = lockDuration - lockTimer;

            if (!hasHealedThisLock && elapsedTime >= healDelay && lockTimer > 0f)
            {
                int previousHealth1 = health1.currentHealth;
                int previousHealth2 = health2.currentHealth;

                health1.Heal(healAmount);
                health2.Heal(healAmount);
                hasHealedThisLock = true;

                if ((health1.currentHealth > previousHealth1 ||
                     health2.currentHealth > previousHealth2) &&
                    AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySound(
                        AudioManager.Instance.healSound, healVolume);
                }
            }

            if (lockTimer <= 0f)
            {
                StopBondSound();
                isLocked = false;
                separationTimer = separationDuration;
                KnockbackEnemies();

                if (separationTimer > 0f && AudioManager.Instance != null)
                    PlayBondSound(AudioManager.Instance.separationSound, separationVolume);
            }

            return;
        }

        if (separationTimer > 0f)
        {
            separationTimer -= Time.fixedDeltaTime;
            if (separationTimer <= 0f)
                StopBondSound();
            return;
        }

        StopBondSound();
        ColliderDistance2D colliderDistance = collider1.Distance(collider2);

        if (colliderDistance.isValid && colliderDistance.distance <= 0.03f)
        {
            isLocked = true;
            lockTimer = lockDuration;
            hasHealedThisLock = false;
            separationDirection = ((Vector2)(player2.position - player1.position)).normalized;

            if (separationDirection == Vector2.zero)
                separationDirection = Vector2.right;

            if (AudioManager.Instance != null)
                PlayBondSound(AudioManager.Instance.magneticSound, magneticVolume);
        }
    }

    public Vector2 GetVelocity(Transform player, Vector2 movementVelocity)
    {
        if (IsBondDisabled)
            return movementVelocity;

        if (isLocked)
            return Vector2.zero;

        if (separationTimer > 0f)
        {
            if (player == player1)
                return -separationDirection * separationSpeed;
            else
                return separationDirection * separationSpeed;
        }

        return movementVelocity + GetMagneticVelocity(player);
    }

    public Vector2 GetMagneticVelocity(Transform player)
    {
        if (IsBondDisabled)
            return Vector2.zero;

        Transform otherPlayer = player == player1 ? player2 : player1;
        Vector2 direction = otherPlayer.position - player.position;
        float distance = direction.magnitude;

        if (distance > magneticRange || distance <= 0.001f)
            return Vector2.zero;

        float strength = (1f - distance / magneticRange) * magneticStrength;
        return direction.normalized * strength;
    }

    private void KnockbackEnemies()
    {
        Vector2 center = ((Vector2)player1.position + (Vector2)player2.position) / 2f;
        Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(center, knockbackRadius);
        HashSet<EnemyMovement> affectedEnemies = new HashSet<EnemyMovement>();

        foreach (Collider2D col in nearbyColliders)
        {
            EnemyMovement enemy = col.GetComponentInParent<EnemyMovement>();
            if (enemy == null || !enemy.enabled)
                continue;
            if (!affectedEnemies.Add(enemy))
                continue;

            enemy.ApplyKnockback(center, knockbackSpeed, knockbackDuration);
        }
    }
}
