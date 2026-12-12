using UnityEngine;
using System.Collections.Generic;

public class EnemyPowerUpDrop : MonoBehaviour
{
    public GameObject rapidFirePrefab;
    public GameObject shieldPrefab;

    [Range(0f, 1f)]
    public float dropChance = 0.1f;

    public float powerUpLifeTime = 5f;
    public int maxActivePowerUps = 2;

    private static List<GameObject> activePowerUps =
        new List<GameObject>();

    public void TryDrop()
    {
        // Toplanan veya kaybolan power-up'ları çıkar.
        activePowerUps.RemoveAll(item => item == null);

        if (activePowerUps.Count >= maxActivePowerUps)
            return;

        if (Random.value >= dropChance)
            return;

        // Rastgele power-up seç.
        GameObject selectedPrefab;

        if (Random.value < 0.5f)
        {
            selectedPrefab = rapidFirePrefab;
        }
        else
        {
            selectedPrefab = shieldPrefab;
        }

        if (selectedPrefab == null)
            return;

        // İskeletin öldüğü yerde oluştur.
        GameObject powerUp = Instantiate(
            selectedPrefab,
            transform.position,
            Quaternion.identity
        );

        activePowerUps.Add(powerUp);

        // Toplanmazsa 5 saniye sonra sil.
        Destroy(powerUp, powerUpLifeTime);
    }
}
