using UnityEngine;
using System.Collections.Generic;

public class EnemyPowerUpDrop : MonoBehaviour
{
    public GameObject rapidFirePrefab;
    public GameObject shieldPrefab;
    public GameObject shockwavePrefab;

    [Range(0f, 1f)]
    public float dropChance = 0.1f;

    public float powerUpLifeTime = 5f;
    public int maxActivePowerUps = 2;

    private static List<GameObject> activePowerUps =
        new List<GameObject>();

    public void TryDrop()
    {
        activePowerUps.RemoveAll(item => item == null);

        if (activePowerUps.Count >= maxActivePowerUps)
            return;

        if (Random.value >= dropChance)
            return;

        float randomValue = Random.value;

        GameObject selectedPrefab;

        // Rapid Fire: %45
        if (randomValue < 0.45f)
        {
            selectedPrefab = rapidFirePrefab;
        }

        // Shield: %35
        else if (randomValue < 0.80f)
        {
            selectedPrefab = shieldPrefab;
        }

        // Shockwave: %20
        else
        {
            selectedPrefab = shockwavePrefab;
        }

        if (selectedPrefab == null)
            return;

        GameObject powerUp = Instantiate(
            selectedPrefab,
            transform.position,
            Quaternion.identity
        );

        activePowerUps.Add(powerUp);

        Destroy(powerUp, powerUpLifeTime);
    }
}
