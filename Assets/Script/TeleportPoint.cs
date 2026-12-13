using UnityEngine;

public class TeleportPoint : MonoBehaviour
{
    public Transform destination;
    public float cooldown = 1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger)
            return;

        if (destination == null)
            return;

        Rigidbody2D rb = other.attachedRigidbody;

        if (rb == null)
            return;

        TeleportState state = rb.GetComponent<TeleportState>();

        if (state == null)
            return;

        if (!state.CanTeleport())
            return;

        state.RegisterTeleport(cooldown);

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.position = destination.position;

        if (AudioManager.Instance != null)
{
    AudioManager.Instance.PlaySound(
        AudioManager.Instance.teleportSound,
        0.6f
    );
}
    }
}