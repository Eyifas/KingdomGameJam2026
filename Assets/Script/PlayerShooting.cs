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

    private Vector2 lastDirection = Vector2.up;

    private void OnEnable()
    {
        shootAction.action.Enable();
    }

    private void OnDisable()
    {
        shootAction.action.Disable();
    }

    private void Update()
    {
        Vector2 movement =
            moveAction.action.ReadValue<Vector2>();

        if (movement != Vector2.zero)
        {
            lastDirection = movement.normalized;
        }

        if (shootAction.action.WasPressedThisFrame()
            && !magneticBond.isLocked)
        {
            Shoot();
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

        // Ateş etme efekti
        if (shootEffect != null)
        {
            shootEffect.transform.position =
                spawnPosition;

            shootEffect.Emit(8);
        }
    }
}
