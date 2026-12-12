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

    // Rapid Fire
    public float rapidFireDuration = 5f;
    public float rapidFireInterval = 0.1f;

    public bool isRapidFireActive;

    // Rapid Fire görsel efektleri
    public ParticleSystem rapidFireEffect;
    public ParticleSystem rapidFirePickupEffect;

    private float rapidFireEndTime;
    private float nextShotTime;

    private Vector2 lastDirection = Vector2.up;

    private void OnEnable()
    {
        shootAction.action.Enable();
    }

    private void OnDisable()
    {
        shootAction.action.Disable();

        StopRapidFire();
    }

    private void Update()
    {
        Vector2 movement =
            moveAction.action.ReadValue<Vector2>();

        if (movement != Vector2.zero)
        {
            lastDirection = movement.normalized;
        }

        // Rapid Fire süresini kontrol et.
        if (isRapidFireActive &&
            Time.time >= rapidFireEndTime)
        {
            StopRapidFire();
        }

        // Birleşme sırasında ateş edilemez.
        if (magneticBond.isLocked)
            return;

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
        else
        {
            if (shootAction.action.WasPressedThisFrame())
            {
                Shoot();
            }
        }
    }

    public void ActivateRapidFire()
    {
        isRapidFireActive = true;

        rapidFireEndTime =
            Time.time + rapidFireDuration;

        nextShotTime = Time.time;

        // Toplama patlamasını çalıştır.
        if (rapidFirePickupEffect != null)
        {
            rapidFirePickupEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            rapidFirePickupEffect.Play();
        }

        // Sürekli turuncu enerji efektini başlat.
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

        // Sürekli enerji efektini durdur.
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

        // Ateş etme efekti.
        if (shootEffect != null)
        {
            shootEffect.transform.position =
                spawnPosition;

            shootEffect.Emit(8);
        }
    }
}
