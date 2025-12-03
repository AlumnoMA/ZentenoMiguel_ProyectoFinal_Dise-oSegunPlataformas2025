using UnityEngine;

public class TrafficManager : MonoBehaviour
{
    public GameObject[] vehiclePrefabs; // autos y camiones
    public float minSpawnTime = 0.8f;
    public float maxSpawnTime = 1.8f;

    public float laneLeft = -1.2f;
    public float laneRight = 1.2f;
    public float spawnY = 6f;

    private float nextSpawnTime;

    // TAXI ESPECIAL
    public GameObject taxiPrefab;
    public bool specialTaxiSpawned = false;
    public float minTaxiTime = 5f;
    public float maxTaxiTime = 15f;
    private float taxiSpawnTime;

    void Start()
    {
        ScheduleNextSpawn();
        taxiSpawnTime = Random.Range(minTaxiTime, maxTaxiTime);
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnVehicle();
            ScheduleNextSpawn();
        }

        if (!specialTaxiSpawned && Time.time >= taxiSpawnTime)
        {
            SpawnSpecialTaxi();
            specialTaxiSpawned = true;
        }
    }

    void ScheduleNextSpawn()
    {
        nextSpawnTime = Time.time + Random.Range(minSpawnTime, maxSpawnTime);
    }

    void SpawnVehicle()
    {
        int index = Random.Range(0, vehiclePrefabs.Length);
        GameObject prefab = vehiclePrefabs[index];

        float laneX = Random.value < 0.5f ? laneLeft : laneRight;

        Vector3 pos = new Vector3(laneX, spawnY, 0);

        Instantiate(prefab, pos, Quaternion.identity);
    }

    void SpawnSpecialTaxi()
    {
        Vector3 pos = new Vector3(0, -6f, 0); // aparece por detrás
        Instantiate(taxiPrefab, pos, Quaternion.identity);
    }
}
