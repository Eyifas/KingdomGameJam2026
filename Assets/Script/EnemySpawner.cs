using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public Transform[] spawnPoints;
    public Transform[] exitPoints;

    public Transform player1;
    public Transform player2;

    [Header("Start Settings")]

    public float initialDelay = 3f;

    [Header("Wave Settings")]

    public int currentWave = 1;

    public float waveDuration = 10f;
    public float breakDuration = 1f;

    [Header("Difficulty Settings")]

    public int difficultyOffset = 2;

    [Header("Spawn Settings")]

    public float spawnInterval = 2.8f;
    public float minimumSpawnInterval = 0.5f;

    [Header("Enemy Speed")]

    public float startEnemySpeed = 1.4f;
    public float maximumEnemySpeed = 3f;
    public float speedIncrease = 0.1f;

    [Header("Audio Settings")]

    public float spawnVolume = 0.25f;
    public float spawnSoundInterval = 0.5f;

    private float nextSpawnSoundTime;

    public bool isBreak;

    private IEnumerator Start()
    {
        currentWave = 1;

        yield return new WaitForSeconds(initialDelay);

        StartCoroutine(WaveSystem());
    }

    private IEnumerator WaveSystem()
    {
        while (true)
        {
            isBreak = false;

            float waveEndTime =
                Time.time + waveDuration;

            // Eski üçüncü dalganın zorluğundan başla.
            int difficultyWave =
                currentWave + difficultyOffset;

            float currentInterval = Mathf.Max(
                minimumSpawnInterval,
                spawnInterval -
                Mathf.Min(difficultyWave - 1, 3) * 0.5f -
                Mathf.Max(difficultyWave - 4, 0) * 0.3f
            );

            float currentSpeed = Mathf.Min(
                maximumEnemySpeed,
                startEnemySpeed +
                (difficultyWave - 1) * speedIncrease
            );

            Debug.Log("WAVE " + currentWave);

            while (Time.time < waveEndTime)
            {
                SpawnEnemy(currentSpeed);

                float remainingTime =
                    waveEndTime - Time.time;

                if (remainingTime > 0f)
                {
                    yield return new WaitForSeconds(
                        Mathf.Min(currentInterval, remainingTime)
                    );
                }
            }

            // Dalgalar arasında yeni iskelet doğmaz.
            isBreak = true;

            yield return new WaitForSeconds(breakDuration);

            currentWave++;
        }
    }

    private void SpawnEnemy(float enemySpeed)
    {
        if (enemyPrefab == null || spawnPoints.Length == 0)
            return;

        int randomIndex =
            Random.Range(0, spawnPoints.Length);

        if (randomIndex >= exitPoints.Length)
            return;

        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPoints[randomIndex].position,
            Quaternion.identity
        );

        EnemyMovement movement =
            enemy.GetComponent<EnemyMovement>();

        if (movement != null)
        {
            movement.player1 = player1;
            movement.player2 = player2;

            movement.exitPoint =
                exitPoints[randomIndex];

            movement.moveSpeed = enemySpeed;
        }

        // İskelet ortaya çıkma sesi.
        if (AudioManager.Instance != null &&
            Time.time >= nextSpawnSoundTime)
        {
            AudioManager.Instance.PlaySound(
                AudioManager.Instance.skeletonSpawnSound,
                spawnVolume
            );

            nextSpawnSoundTime =
                Time.time + spawnSoundInterval;
        }
    }
}