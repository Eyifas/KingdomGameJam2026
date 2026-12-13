using UnityEngine;

public class RapidFirePowerUp : MonoBehaviour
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

        PlayerShooting shooting =
            player.GetComponent<PlayerShooting>();

        if (shooting == null)
            return;

        isCollected = true;

        // Rapid Fire özelliğini başlat.
        shooting.ActivateRapidFire();

        // Power-up toplama sesi.
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySound(
                AudioManager.Instance.pickupSound,
                0.7f
            );
        }

        Debug.Log(player.gameObject.name +
            " Rapid Fire topladı!");

        Destroy(gameObject);
    }
}