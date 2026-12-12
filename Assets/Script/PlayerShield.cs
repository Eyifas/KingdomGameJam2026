using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    public float shieldDuration = 5f;

    private float shieldEndTime;
    private PlayerHealth health;

    public bool IsShieldActive =>
        health != null &&
        !health.isDead &&
        Time.time < shieldEndTime;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
    }

    public void ActivateShield()
    {
        if (health == null || health.isDead)
            return;

        shieldEndTime = Time.time + shieldDuration;
    }
}