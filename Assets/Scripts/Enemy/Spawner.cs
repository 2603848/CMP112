using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public float SpawnTimer = 6.0f;
    bool CanSpawn = true;
    public GameObject[] prefabs;

    public Transform[] SpawnPoints;

    public bool spawning = false;

    // Start is called before the first frame update
    void Start()
    {
        
    }
    // Spawns a random object from the prefabs list at a random SpawnPoint
    void SpawnRandom()
    {
        int randPrefabIndex = Random.Range(0, prefabs.Length);
        
        GameObject spawned = GameObject.Instantiate(prefabs[randPrefabIndex]);

        int randSpawnPointIndex = Random.Range(0, SpawnPoints.Length);
        spawned.transform.position = SpawnPoints[randSpawnPointIndex].position;

    }
    void ResetSpawnTimer()
    {
        CanSpawn = true;
    }
    // Update is called once per frame
    void Update()
    {
        if (CanSpawn && spawning)
        {
            CanSpawn = false;
            SpawnRandom();
            Invoke(nameof(ResetSpawnTimer), SpawnTimer);
        }
    }
    public void ToggleSpawning(bool shouldSpawn)
    {
        spawning = shouldSpawn;
        CanSpawn = true;

        if (shouldSpawn == false)
        {
            CancelInvoke();
        }
    }
}
