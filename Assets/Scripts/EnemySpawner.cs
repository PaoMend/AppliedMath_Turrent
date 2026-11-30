using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public BezierPath path;
    public float spawnRate = 2f;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        GameObject enemy = Instantiate(
            enemyPrefab,
            path.startPoint.position,
            Quaternion.identity
        );

        BezierEnemyMovement movement = enemy.GetComponent<BezierEnemyMovement>();
        movement.path = path;
    }
}
