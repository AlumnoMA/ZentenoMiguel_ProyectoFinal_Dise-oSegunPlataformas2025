using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public GameObject taxiPrefab;
    public float spawnInterval = 1.5f;
    public float minX = -1f;
    public float maxX = 1f;

    private bool taxiSpawned = false;

    void Start()
    {
        InvokeRepeating("SpawnEnemy", 1f, spawnInterval);
    }

    void SpawnEnemy()
    {
        // 1) Spawn autos y camiones normales
        int index = Random.Range(0, enemyPrefabs.Length);
        GameObject enemy = Instantiate(enemyPrefabs[index]);

        float randomX = Random.Range(minX, maxX);
        enemy.transform.position = new Vector3(randomX, transform.position.y, 0);

        // 2) Spawn del taxi especial (una sola vez)
        if (!taxiSpawned && Random.value < 0.01f) // 1% de chance por spawn
        {
            GameObject taxi = Instantiate(taxiPrefab);
            float tx = Random.Range(minX, maxX);
            taxi.transform.position = new Vector3(tx, transform.position.y - 2f, 0);
            taxiSpawned = true;
        }
    }
}
