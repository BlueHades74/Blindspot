using System.Collections.Generic;
using UnityEngine;

public class MapSpawnManager : MonoBehaviour
{
    // allow other scripts to use this
    public static MapSpawnManager Instance { get; private set; }

    [Header("Spawn Points For Players")]
    [SerializeField] private List<Transform> survivorSpawns = new();
    [SerializeField] private List<Transform> zombieSpawns = new();

    // hold the last used spawns to prevent pileup
    private Transform lastSurvivorSpawn;
    private Transform lastZombieSpawn;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public Transform GetSpawn(bool isZombie)
    {
        // grab the spawns based on player state
        var pool = isZombie ? zombieSpawns : survivorSpawns;
        // if it's empty just return the SpawnManager transform
        if (pool == null || pool.Count == 0) return transform;

        Transform last = isZombie ? lastZombieSpawn : lastSurvivorSpawn;
        Transform chosen = pool[Random.Range(0, pool.Count)];

        // try again if it was the last chosen spot
        if (pool.Count > 1 && chosen == last)
        {
            chosen = pool[(pool.IndexOf(chosen) + 1) % pool.Count];
        }

        if (isZombie) lastZombieSpawn = chosen;
        else lastSurvivorSpawn = chosen;

        return chosen;
    }
}