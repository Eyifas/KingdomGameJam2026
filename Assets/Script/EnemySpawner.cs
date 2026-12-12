using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public Transform[] spawnPoints;
    public Transform[] exitPoints;

    public Transform player1;
    public Transform player2;

    public float spawnInterval = 4f;
    public float difficultyInterval = 30f;
    public float difficultyMultiplier = 0.8f;
    public float minimumSpawnInterval = 0.15f;

    private float timer;
    private float difficultyTimer;

    private void Update()
    {
        timer += Time.deltaTime;
        difficultyTimer += Time.deltaTime;

        if (difficultyTimer >= difficultyInterval)
        {
            spawnInterval = Mathf.Max(
                minimumSpawnInterval,
                spawnInterval * difficultyMultiplier
            );

            difficultyTimer = 0f;
        }

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    private void SpawnEnemy()
    {
        int randomIndex = Random.Range(
            0, spawnPoints.Length
        );

        Transform spawnPoint = spawnPoints[randomIndex];

        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPoint.position,
            Quaternion.identity
        );

        EnemyMovement enemyMovement =
            enemy.GetComponent<EnemyMovement>();

        enemyMovement.player1 = player1;
        enemyMovement.player2 = player2;

        enemyMovement.exitPoint =
            exitPoints[randomIndex];
    }
}
