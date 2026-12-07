using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Spawner sinh ngẫu nhiên chướng ngại vật và quái (Crate, Frog, Eagle) bằng Object Pooling.
/// Tự điều chỉnh khoảng cách sinh theo tốc độ game để đảm bảo người chơi luôn né được.
/// </summary>
public class ObstacleSpawner : MonoBehaviour
{
    [Serializable]
    public class SpawnEntry
    {
        public string name;
        public Hazard prefab;
        [Min(1)] public int initialPoolSize = 4;
        [Min(0.1f)] public float spawnWeight = 1f;
        [Min(0)] public int minScoreToSpawn = 0;
        public float[] spawnYPositions = new float[] { -2.45f };
    }

    [Header("Danh sách Prefab sinh bằng Object Pooling")]
    [SerializeField] private SpawnEntry[] spawnEntries;

    [Header("Vị trí & Nhịp sinh")]
    [SerializeField] private float spawnX = 10.5f;
    [SerializeField, Min(0.2f)] private float firstSpawnDelay = 1.0f;
    [SerializeField, Min(0.4f)] private float minSpawnInterval = 1.15f;
    [SerializeField, Min(0.5f)] private float maxSpawnInterval = 2.15f;
    [SerializeField, Min(0.4f)] private float absoluteMinInterval = 0.78f;

    [Header("Tốc độ chuẩn khớp mặt đất")]
    [SerializeField, Min(0.1f)] private float referenceGroundSpeed = 5f;

    private readonly List<ObstaclePool> pools = new List<ObstaclePool>();
    private readonly List<int> eligibleIndices = new List<int>();

    private Transform poolContainer;
    private float currentSpeed = 5f;
    private int currentScore;
    private float spawnTimer;
    private bool isSpawning;

    public bool IsSpawning => isSpawning;

    public int TotalPooledCreated
    {
        get
        {
            int total = 0;
            for (int i = 0; i < pools.Count; i++) total += pools[i].TotalCreated;
            return total;
        }
    }

    public int TotalActiveHazards
    {
        get
        {
            int total = 0;
            for (int i = 0; i < pools.Count; i++) total += pools[i].ActiveCount;
            return total;
        }
    }

    public int TotalAvailableInPool
    {
        get
        {
            int total = 0;
            for (int i = 0; i < pools.Count; i++) total += pools[i].AvailableCount;
            return total;
        }
    }

    public int TotalSpawned
    {
        get
        {
            int total = 0;
            for (int i = 0; i < pools.Count; i++) total += pools[i].TotalSpawned;
            return total;
        }
    }

    public int TotalReused
    {
        get
        {
            int total = 0;
            for (int i = 0; i < pools.Count; i++) total += pools[i].TotalReused;
            return total;
        }
    }

    private void Awake()
    {
        InitializePools();
    }

    private void InitializePools()
    {
        if (pools.Count > 0 || spawnEntries == null || spawnEntries.Length == 0)
        {
            return;
        }

        var containerGo = new GameObject("PoolContainer");
        containerGo.transform.SetParent(transform, false);
        poolContainer = containerGo.transform;

        for (int i = 0; i < spawnEntries.Length; i++)
        {
            SpawnEntry entry = spawnEntries[i];
            if (entry == null || entry.prefab == null)
            {
                continue;
            }

            var typeGroup = new GameObject($"{entry.prefab.name}_Pool");
            typeGroup.transform.SetParent(poolContainer, false);
            pools.Add(new ObstaclePool(entry.prefab, typeGroup.transform, entry.initialPoolSize));
        }
    }

    private void Update()
    {
        if (!isSpawning || pools.Count == 0)
        {
            return;
        }

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnRandomHazard();
            ScheduleNextSpawn();
        }
    }

    public void StartSpawning(float initialSpeed)
    {
        InitializePools();
        currentSpeed = Mathf.Max(0.1f, initialSpeed);
        isSpawning = true;
        spawnTimer = firstSpawnDelay;

        for (int i = 0; i < pools.Count; i++)
        {
            pools[i].SetAllBaseSpeed(currentSpeed);
            pools[i].SetAllMoving(true);
        }
    }

    public void StopSpawning()
    {
        isSpawning = false;
        for (int i = 0; i < pools.Count; i++)
        {
            pools[i].SetAllMoving(false);
        }
    }

    public void ResetSpawner(float initialSpeed)
    {
        InitializePools();
        currentSpeed = Mathf.Max(0.1f, initialSpeed);
        currentScore = 0;

        for (int i = 0; i < pools.Count; i++)
        {
            pools[i].ReturnAllActive();
        }

        isSpawning = true;
        spawnTimer = firstSpawnDelay;
    }

    public void UpdateGameState(float groundSpeed, int score)
    {
        currentSpeed = Mathf.Max(0.1f, groundSpeed);
        currentScore = Mathf.Max(0, score);

        for (int i = 0; i < pools.Count; i++)
        {
            pools[i].SetAllBaseSpeed(currentSpeed);
        }
    }

    public Hazard SpawnByEntryIndex(int index, float? overrideX = null, float? overrideY = null)
    {
        InitializePools();
        if (index < 0 || index >= pools.Count || index >= spawnEntries.Length)
        {
            return null;
        }

        SpawnEntry entry = spawnEntries[index];
        float y = overrideY ?? PickSpawnY(entry);
        float x = overrideX ?? spawnX;
        return pools[index].Get(new Vector3(x, y, 0f), currentSpeed);
    }

    private void SpawnRandomHazard()
    {
        eligibleIndices.Clear();
        float totalWeight = 0f;

        int count = Mathf.Min(pools.Count, spawnEntries.Length);
        for (int i = 0; i < count; i++)
        {
            SpawnEntry entry = spawnEntries[i];
            if (entry != null && entry.prefab != null && currentScore >= entry.minScoreToSpawn)
            {
                eligibleIndices.Add(i);
                totalWeight += Mathf.Max(0.1f, entry.spawnWeight);
            }
        }

        if (eligibleIndices.Count == 0)
        {
            return;
        }

        float roll = Random.Range(0f, totalWeight);
        int chosenIndex = eligibleIndices[eligibleIndices.Count - 1];
        float cumulative = 0f;

        for (int i = 0; i < eligibleIndices.Count; i++)
        {
            int idx = eligibleIndices[i];
            cumulative += Mathf.Max(0.1f, spawnEntries[idx].spawnWeight);
            if (roll <= cumulative)
            {
                chosenIndex = idx;
                break;
            }
        }

        SpawnByEntryIndex(chosenIndex);
    }

    private void ScheduleNextSpawn()
    {
        float speedRatio = Mathf.Max(1f, currentSpeed / Mathf.Max(0.1f, referenceGroundSpeed));
        float minWait = Mathf.Max(absoluteMinInterval, minSpawnInterval / Mathf.Sqrt(speedRatio));
        float maxWait = Mathf.Max(minWait + 0.2f, maxSpawnInterval / Mathf.Sqrt(speedRatio));
        spawnTimer = Random.Range(minWait, maxWait);
    }

    private static float PickSpawnY(SpawnEntry entry)
    {
        if (entry.spawnYPositions == null || entry.spawnYPositions.Length == 0)
        {
            return -2.45f;
        }

        int idx = Random.Range(0, entry.spawnYPositions.Length);
        return entry.spawnYPositions[idx];
    }
}
