using UnityEngine;

public class ShieldPowerUp : MonoBehaviour
{
    private bool isCollected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected)
            return;

        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player == null || player.isDead)
            return;

        PlayerShield shield =
            player.GetComponent<PlayerShield>();

        if (shield == null)
            return;

        isCollected = true;

        shield.ActivateShield();

        Debug.Log(player.gameObject.name +
            " Shield topladı!");

        Destroy(gameObject);
    }
}
