using UnityEngine;
using System.Collections.Generic;

public class EnemyPowerUpDrop : MonoBehaviour
{
    public GameObject rapidFirePrefab;

    [Range(0f, 1f)]
    public float dropChance = 0.1f;

    public float powerUpLifeTime = 5f;
    public int maxActivePowerUps = 2;

    private static List<GameObject> activePowerUps =
        new List<GameObject>();

    public void TryDrop()
    {
        // Kaybolan veya toplanan power-up'ları listeden çıkar.
        activePowerUps.RemoveAll(item => item == null);

        if (activePowerUps.Count >= maxActivePowerUps)
            return;

        if (rapidFirePrefab == null)
            return;

        if (Random.value >= dropChance)
            return;

        // İskeletin öldüğü yerde power-up oluştur.
        GameObject powerUp = Instantiate(
            rapidFirePrefab,
            transform.position,
            Quaternion.identity
        );

        activePowerUps.Add(powerUp);

        // Toplanmazsa 5 saniye sonra sil.
        Destroy(powerUp, powerUpLifeTime);
    }
}
