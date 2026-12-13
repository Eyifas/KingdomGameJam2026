using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public int playerID = 1;

    public InputActionReference moveAction;
    public InputActionReference shootAction;

    public GameObject bulletPrefab;
    public MagneticBond magneticBond;
    public ParticleSystem shootEffect;

    public float spawnOffset = 0.65f;

    // SES SİSTEMİ
    [Header("Audio Settings")]
    public float shootVolume = 0.45f;
    public float shootSoundInterval = 0.2f;

    private float nextShootSoundTime;

    // AIM SİSTEMİ
    public Transform aimPivot;

    private PlayerAimDirection aimDirection;

    // RAPID FIRE
    public float rapidFireDuration = 5f;
    public float rapidFireInterval = 0.1f;

    public bool isRapidFireActive;

    public ParticleSystem rapidFireEffect;
    public ParticleSystem rapidFirePickupEffect;

    private float rapidFireEndTime;
    private float nextShotTime;

    private Vector2 lastDirection = Vector2.down;

    private void Awake()
    {
        aimDirection = GetComponent<PlayerAimDirection>();
    }

    private void OnEnable()
    {
        shootAction.action.Enable();
    }

    private void OnDisable()
    {
        shootAction.action.Disable();
        StopRapidFire();
    }

    private void Start()
    {
        UpdateAim();
    }

    private void Update()
    {
        if (isRapidFireActive &&
            Time.time >= rapidFireEndTime)
        {
            StopRapidFire();
        }

        // Ortak bakış yönünü kullan.
        if (aimDirection != null)
        {
            lastDirection = aimDirection.CurrentDirection;
        }

        UpdateAim();

        // Birleşirken ateş etme.
        if (magneticBond != null &&
            magneticBond.isLocked)
            return;

        // Rapid Fire
        if (isRapidFireActive)
        {
            if (shootAction.action.IsPressed() &&
                Time.time >= nextShotTime)
            {
                Shoot();

                nextShotTime =
                    Time.time + rapidFireInterval;
            }
        }

        // Normal ateş
        else
        {
            if (shootAction.action.WasPressedThisFrame())
            {
                Shoot();
            }
        }
    }

    private void UpdateAim()
    {
        if (aimPivot == null)
            return;

        float angle = Mathf.Atan2(
            lastDirection.y,
            lastDirection.x
        ) * Mathf.Rad2Deg;

        aimPivot.rotation =
            Quaternion.Euler(0f, 0f, angle);
    }

    public void ActivateRapidFire()
    {
        isRapidFireActive = true;

        rapidFireEndTime =
            Time.time + rapidFireDuration;

        nextShotTime = Time.time;

        if (rapidFirePickupEffect != null)
        {
            rapidFirePickupEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            rapidFirePickupEffect.Play();
        }

        if (rapidFireEffect != null &&
            !rapidFireEffect.isEmitting)
        {
            rapidFireEffect.Play();
        }
    }

    private void StopRapidFire()
    {
        isRapidFireActive = false;
        rapidFireEndTime = 0f;

        if (rapidFireEffect != null)
        {
            rapidFireEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }
    }

    private void Shoot()
    {
        Vector2 spawnPosition =
            (Vector2)transform.position +
            lastDirection * spawnOffset;

        GameObject bullet = Instantiate(
            bulletPrefab,
            spawnPosition,
            Quaternion.identity
        );

        bullet.GetComponent<Bullet>().Initialize(
            lastDirection,
            playerID
        );

        if (shootEffect != null)
        {
            shootEffect.transform.position =
                spawnPosition;

            shootEffect.Emit(8);
        }

        // Ateş etme sesi.
        if (AudioManager.Instance != null &&
            Time.time >= nextShootSoundTime)
        {
            AudioManager.Instance.PlaySound(
                AudioManager.Instance.shootSound,
                shootVolume
            );

            nextShootSoundTime =
                Time.time + shootSoundInterval;
        }
    }
}