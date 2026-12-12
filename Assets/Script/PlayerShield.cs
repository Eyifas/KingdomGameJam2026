using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    public float shieldDuration = 5f;

    public GameObject shieldVisual;
    public ParticleSystem shieldPickupEffect;

    private float shieldEndTime;
    private PlayerHealth health;

    public bool IsShieldActive =>
        health != null &&
        !health.isDead &&
        Time.time < shieldEndTime;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();

        if (shieldVisual != null)
            shieldVisual.SetActive(false);
    }

    private void Update()
    {
        if (shieldVisual != null)
            shieldVisual.SetActive(IsShieldActive);
    }

    public void ActivateShield()
    {
        if (health == null || health.isDead)
            return;

        shieldEndTime = Time.time + shieldDuration;

        if (shieldVisual != null)
            shieldVisual.SetActive(true);

        // Kalkan toplama patlaması
        if (shieldPickupEffect != null)
        {
            shieldPickupEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            shieldPickupEffect.Play();
        }
    }
}
