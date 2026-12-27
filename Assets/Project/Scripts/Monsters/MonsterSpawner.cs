
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private ObstacleManager obstacleManager;
    [SerializeField] private MonsterWaveConfig waveConfig;

    [Header("Spawn Settings")]
    [SerializeField] private bool automaticSpawning = true;
    [SerializeField] private bool spawnOnStart = true;

    [Min(0.1f)]
    [SerializeField] private float spawnInterval = 3f;

    [Min(1)]
    [SerializeField] private int maxAliveMonsters = 10;

    [Header("Spawn Position")]
    [SerializeField] private bool useRandomColumn = true;
    [SerializeField] private int fixedSpawnColumn = 4;

    private readonly List<MonsterController> activeMonsters =
        new List<MonsterController>();

    private readonly List<GridCoordinate> spawnCandidates =
        new List<GridCoordinate>();

    private Coroutine spawnCoroutine;

    private int spawnedNormalCount;
    private bool bossSpawned;
    private bool waveCompleted;

    public int SpawnedNormalCount => spawnedNormalCount;
    public bool BossSpawned => bossSpawned;
    public bool WaveCompleted => waveCompleted;

    public int AliveMonsterCount
    {
        get
        {
            activeMonsters.RemoveAll(monster => monster == null);
            return activeMonsters.Count;
        }
    }

    public event Action OnBossSpawned;
    public event Action OnWaveCompleted;

    private void Start()
    {
        if (!ValidateReferences())
            return;

        if (spawnOnStart)
            SpawnMonster();

        if (automaticSpawning)
            spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    private void OnDisable()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    private IEnumerator SpawnRoutine()
    {
        while (!waveCompleted)
        {
            yield return new WaitForSeconds(spawnInterval);

            SpawnMonster();
        }

        spawnCoroutine = null;
    }

    public MonsterController SpawnMonster()
    {
        if (!ValidateReferences() || waveCompleted)
            return null;

        // Giai đoạn 1: Spawn lính thông thường.
        if (spawnedNormalCount < waveConfig.NormalMonsterCount)
        {
            if (AliveMonsterCount >= maxAliveMonsters)
                return null;

            MonsterController normalPrefab =
                waveConfig.GetRandomNormalMonster();

            if (normalPrefab == null)
            {
                Debug.LogError(
                    "[MonsterSpawner] No normal monster prefab configured.",
                    this);

                return null;
            }

            MonsterController normalMonster =
                TrySpawnPrefab(normalPrefab);

            if (normalMonster != null)
                spawnedNormalCount++;

            return normalMonster;
        }

        // Giai đoạn 2: Chờ tất cả lính rời khỏi bản đồ.
        if (AliveMonsterCount > 0)
            return null;

        // Giai đoạn 3: Spawn Boss.
        if (!bossSpawned)
        {
            if (waveConfig.BossPrefab == null)
            {
                Debug.LogError(
                    "[MonsterSpawner] Boss prefab is missing.",
                    this);

                return null;
            }

            MonsterController boss =
                TrySpawnPrefab(waveConfig.BossPrefab);

            if (boss != null)
            {
                bossSpawned = true;
                OnBossSpawned?.Invoke();
            }

            return boss;
        }

        // Giai đoạn 4: Boss không còn trên bản đồ.
        CompleteWave();

        return null;
    }

    private MonsterController TrySpawnPrefab(
        MonsterController prefab)
    {
        GetNorthmostWalkableCells(spawnCandidates);

        if (spawnCandidates.Count == 0)
        {
            Debug.LogWarning(
                "[MonsterSpawner] No spawn positions found.",
                this);

            return null;
        }

        if (useRandomColumn)
        {
            int startIndex = UnityEngine.Random.Range(
                0,
                spawnCandidates.Count);

            for (int i = 0; i < spawnCandidates.Count; i++)
            {
                int index =
                    (startIndex + i) % spawnCandidates.Count;

                GridCoordinate coordinate =
                    spawnCandidates[index];

                if (!IsValidSpawnCoordinate(coordinate))
                    continue;

                return SpawnMonsterAt(prefab, coordinate);
            }

            return null;
        }

        foreach (GridCoordinate coordinate in spawnCandidates)
        {
            if (coordinate.Column != fixedSpawnColumn)
                continue;

            if (!IsValidSpawnCoordinate(coordinate))
                return null;

            return SpawnMonsterAt(prefab, coordinate);
        }

        return null;
    }

    private void GetNorthmostWalkableCells(
        List<GridCoordinate> result)
    {
        result.Clear();

        for (int column = 0; column < gridManager.Columns; column++)
        {
            for (int row = gridManager.Rows - 1; row >= 0; row--)
            {
                GridCoordinate coordinate =
                    new GridCoordinate(row, column);

                if (!gridManager.IsWalkableCell(coordinate))
                    continue;

                result.Add(coordinate);
                break;
            }
        }
    }

    private bool IsValidSpawnCoordinate(
        GridCoordinate coordinate)
    {
        if (!gridManager.IsWalkableCell(coordinate))
            return false;

        if (obstacleManager != null &&
            obstacleManager.IsBlockedForMonster(coordinate))
        {
            return false;
        }

        return true;
    }

    private MonsterController SpawnMonsterAt(MonsterController prefab, GridCoordinate coordinate)
    {
        MonsterController monster = Instantiate( prefab, gridManager.GridToWorld(coordinate), Quaternion.identity);

        monster.Initialize(gridManager, config: GetMonsterConfig(prefab), obstacles: obstacleManager, coordinate: coordinate);

        if (!monster.IsInitialized)
        {
            Destroy(monster.gameObject);
            return null;
        }

        activeMonsters.Add(monster);

        return monster;
    }

    private MonsterConfig GetMonsterConfig(
        MonsterController prefab)
    {
        return prefab.Config;
    }

    private void CompleteWave()
    {
        if (waveCompleted)
            return;

        waveCompleted = true;
        OnWaveCompleted?.Invoke();

        Debug.Log("[MonsterSpawner] Wave completed.", this);
    }

    private bool ValidateReferences()
    {
        if (gridManager == null || waveConfig == null)
        {
            Debug.LogError(
                "[MonsterSpawner] Missing required references.",
                this);

            return false;
        }

        if (!gridManager.IsInitialized)
        {
            Debug.LogError(
                "[MonsterSpawner] GridManager is not initialized.",
                this);

            return false;
        }

        return true;
    }
}
