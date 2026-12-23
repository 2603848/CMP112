using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Rendering;
using static WaveSpawner;

[Serializable]
public class Wave
{
    [SerializeField]
    public WaveEnemy[] enemies;

    public float NumberOfRollsPerSecondEasy = 1;
    public float NumberOfRollsPerSecondMedium = 1;
    public float NumberOfRollsPerSecondHard = 1;

    // Wave growth / s, more enemies come every second
    public float GrowthPerSecond = 0.01f;

    public int waveLengthSeconds = 30;

    public float RandTimeBetweenEnemies = 0.2f;

}


[Serializable]
public class WaveEnemy
{
    public GameObject prefab;
    public float EasyChance = 1;
    public float MediumChance = 1;
    public float HardChance = 1;

    public float GetTotalChances()
    {
        return EasyChance + MediumChance + HardChance;
    }
    public float GetChanceForDifficultyLevel(WaveSpawner.Difficulty difficulty)
    {
        switch (difficulty)
        {
            case WaveSpawner.Difficulty.Easy:
                return EasyChance;
            case WaveSpawner.Difficulty.Medium:
                return MediumChance;
            case WaveSpawner.Difficulty.Hard:
                return HardChance;
            default:
                return 0;
        }

    }
}


public class WaveSpawner : MonoBehaviour
{
    public enum Difficulty
    { 
        Easy,
        Medium,
        Hard
    }

    public Transform[] SpawnPoints;


    // This is here so that the RNG can stay consitent on a single seed, rather than using Unity's Random
    System.Random rng;

    public Wave[] waves;

    bool WaveSpawning = false;
    float timer = 0;
    bool ShouldSpawn = false;

    public Difficulty difficulty = Difficulty.Medium;


    public int GetNumWaves()
    {
        return waves.Length;
    }

    float GetNumberOfRollsPerSecond(Wave wave, Difficulty _difficulty)
    {
        switch (_difficulty)
        {
            case Difficulty.Easy:
                return wave.NumberOfRollsPerSecondEasy;
            case Difficulty.Medium:
                return wave.NumberOfRollsPerSecondMedium;
            case Difficulty.Hard:
                return wave.NumberOfRollsPerSecondHard;
            default:
                return 0;
        }
    }
    int TotalEnemiesToSpawn(float rollsPerSec, float growthPerSec, float len)
    {
        // rps = rolls per second
        // gps = growth per second
        // len = wave length in seconds
        // number of enemies(t) = (rps + gps(t)) * len
        float numEnemies = (rollsPerSec + growthPerSec * len) * len;
        return (int)Math.Floor(numEnemies);
    }

    public void GenerateWave(int seed)
    {
        rng = new System.Random(seed);
    }

    public void StartWave()
    {
        WaveSpawning = true;
        ShouldSpawn = true;
        timer = 0;
    }

    float GetNextSpawn(float rollsPerSec, float growthPerSec, float time)
    {
        return (1/rollsPerSec) - growthPerSec * time;
    }



    WaveEnemy GetRandomEnemy(Wave wave)
    {
        // Get total amount so that the random chance for each enemy can be normalised
        float total = 0;
        for (int i = 0; i < wave.enemies.Length; i++)
        {
            total += wave.enemies[i].GetChanceForDifficultyLevel(difficulty);
        }

        if (total <= 0)
        {
            Debug.Log("GetRandomEnemy(): weighted random total is <= 0");
            return null;
        }

        // weighted random
        // based on AndyGainey's solution @ https://discussions.unity.com/t/random-numbers-with-a-weighted-chance/646590
        for (int i = 0; i < wave.enemies.Length; i++)
        {
            // get random between 0..total
            double sampled = (rng.NextDouble() * total);

            if (sampled <= wave.enemies[i].GetChanceForDifficultyLevel(difficulty))
            {
                return wave.enemies[i];
            }

            total -= wave.enemies[i].GetChanceForDifficultyLevel(difficulty);
        }
        Debug.Log("GetRandomEnemy(): weighted random total is <= 0");
        return null;
    }

    Transform GetRandomSpawnpoint()
    {
        if (SpawnPoints.Length < 0)
        {
            Debug.Log("GetRandomSpawnpoint(): no spawn points in WaveSpawner");
            return this.transform;
        }

        int spawn = rng.Next(0, SpawnPoints.Length);
        return SpawnPoints[spawn];
    }
    // Returns true if the current wave we're on is a valid index
    bool CanSpawnFromWave()
    {
        return GameController.GetWaveNumber() < waves.Length;
    }
    // Spawns a random enemy, at a random spawn point
    void SpawnEnemy()
    {
        if (CanSpawnFromWave())
        { 
            WaveEnemy enemy = GetRandomEnemy(waves[GameController.GetWaveNumber()]);
            GameObject spawned = GameObject.Instantiate(enemy.prefab);

            Transform selectedSpawn = GetRandomSpawnpoint();
            spawned.transform.position = selectedSpawn.transform.position;
        }
    }
    void AllowSpawn()
    {
        ShouldSpawn = true;
    }
    private void FixedUpdate()
    {
        if (WaveSpawning && CanSpawnFromWave())
        {
            Wave wave = waves[GameController.GetWaveNumber()];

            timer += Time.fixedDeltaTime;

            if (timer >= wave.waveLengthSeconds)
            {
                WaveSpawning = false;
                GameController.EndWave();
            }
            if (ShouldSpawn)
            {
                // get random value in range of -RandTimeBetweenEnemies..RandTimeBetweenEnemies
                float randomTime = ((float)rng.NextDouble() * wave.RandTimeBetweenEnemies * 2) - wave.RandTimeBetweenEnemies;
                float nextSpawnTime = GetNextSpawn(GetNumberOfRollsPerSecond(wave, difficulty), wave.GrowthPerSecond, timer) + randomTime;
                // Make there be a minimum spawn time of 0.001 so that there isn't any problems with calling Invoke on a negative/zero value (not sure what happens there but it feels like UB)
                nextSpawnTime = Mathf.Max(nextSpawnTime, 0.001f);

                Invoke(nameof(SpawnEnemy), nextSpawnTime);
                Invoke(nameof(AllowSpawn), nextSpawnTime);

                ShouldSpawn = false;
            }
            HUD.UpdateWaveProgress(timer / wave.waveLengthSeconds);
        }
        else
        {
            HUD.UpdateWaveProgress(1);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
