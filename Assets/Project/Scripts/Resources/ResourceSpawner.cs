using System;
using System.Collections.Generic;
using UnityEngine;

public class ResourceSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private ResourceController resourcePrefab;
    [SerializeField] private ResourceSpawnConfig spawnConfig;

    private readonly List<ResourceController> activeResources =
        new List<ResourceController>();

    private readonly List<GridCoordinate> availableCoordinates =
        new List<GridCoordinate>();

    private readonly Dictionary<ResourceController, GridCoordinate>
        resourceCoordinates =
            new Dictionary<ResourceController, GridCoordinate>();

    private float spawnTimer;

    public int AliveResourceCount
    {
        get
        {
            CleanupDestroyedResources();
            return activeResources.Count;
        }
    }

    // Inventory sẽ đăng ký event này ở milestone tiếp theo.
    public event Action<ResourceDefinition, int> OnResourceCollected;

    private void Start()
    {
        if (!ValidateReferences())
            return;

        if (spawnConfig.SpawnOnStart)
        {
            int count = Mathf.Min(
                spawnConfig.InitialSpawnCount,
                spawnConfig.MaxAliveResources);

            for (int i = 0; i < count; i++)
            {
                if (!SpawnResource())
                    break;
            }
        }
    }

    private void Update()
    {
        if (gridManager == null || spawnConfig == null)
            return;

        if (AliveResourceCount >= spawnConfig.MaxAliveResources)
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer < spawnConfig.SpawnInterval)
            return;

        spawnTimer = 0f;
        SpawnResource();
    }

    public bool SpawnResource()
    {
        if (!ValidateReferences())
            return false;

        if (AliveResourceCount >= spawnConfig.MaxAliveResources)
            return false;

        ResourceDefinition definition = GetRandomResourceDefinition();

        if (definition == null)
        {
            Debug.LogWarning(
                "ResourceSpawner: No valid Resource Definition configured.",
                this);
            return false;
        }

        if (!TryGetRandomAvailableCoordinate(out GridCoordinate coordinate))
            return false;

        return SpawnResourceAt(coordinate, definition);
    }

    public bool SpawnResourceAt(
        GridCoordinate coordinate,
        ResourceDefinition definition)
    {
        if (!ValidateReferences())
            return false;

        if (definition == null)
            return false;

        if (AliveResourceCount >= spawnConfig.MaxAliveResources)
            return false;

        if (!gridManager.IsValidCoordinate(coordinate))
            return false;

        if (gridManager.IsCellOccupied(coordinate))
            return false;

        if (IsResourceAt(coordinate))
            return false;

        Vector3 worldPosition =
            gridManager.GetCellWorldPosition(coordinate);

        ResourceController resource = Instantiate(
            resourcePrefab,
            worldPosition,
            Quaternion.identity);

        if (resource == null)
            return false;

        int amount = definition.GetRandomAmount();

        resource.Initialize(
            definition,
            coordinate,
            amount);

        if (!resource.IsInitialized)
        {
            Destroy(resource.gameObject);
            return false;
        }

        resource.OnCollected += HandleResourceCollected;
        resource.OnDestroyed += HandleResourceDestroyed;

        activeResources.Add(resource);
        resourceCoordinates.Add(resource, coordinate);

        return true;
    }

    private ResourceDefinition GetRandomResourceDefinition()
    {
        int totalWeight = 0;

        IReadOnlyList<ResourceSpawnEntry> entries =
            spawnConfig.SpawnEntries;

        for (int i = 0; i < entries.Count; i++)
        {
            ResourceSpawnEntry entry = entries[i];

            if (entry == null || entry.Resource == null)
                continue;

            totalWeight += Mathf.Max(0, entry.SpawnWeight);
        }

        if (totalWeight <= 0)
            return null;

        int randomValue = UnityEngine.Random.Range(0, totalWeight);

        for (int i = 0; i < entries.Count; i++)
        {
            ResourceSpawnEntry entry = entries[i];

            if (entry == null || entry.Resource == null)
                continue;

            int weight = Mathf.Max(0, entry.SpawnWeight);

            if (weight == 0)
                continue;

            if (randomValue < weight)
                return entry.Resource;

            randomValue -= weight;
        }

        return null;
    }

    private bool TryGetRandomAvailableCoordinate(
        out GridCoordinate coordinate)
    {
        coordinate = default;

        availableCoordinates.Clear();

        GridConfig config = gridManager.Config;

        if (config == null)
            return false;

        for (int row = 0; row < config.Rows; row++)
        {
            for (int column = 0; column < config.Columns; column++)
            {
                GridCoordinate candidate =
                    new GridCoordinate(row, column);

                if (gridManager.IsCellOccupied(candidate))
                    continue;

                if (IsResourceAt(candidate))
                    continue;

                availableCoordinates.Add(candidate);
            }
        }

        if (availableCoordinates.Count == 0)
            return false;

        int randomIndex = UnityEngine.Random.Range(
            0,
            availableCoordinates.Count);

        coordinate = availableCoordinates[randomIndex];

        return true;
    }

    private bool IsResourceAt(GridCoordinate coordinate)
    {
        foreach (KeyValuePair<ResourceController, GridCoordinate> pair
                 in resourceCoordinates)
        {
            if (pair.Key == null)
                continue;

            if (pair.Value == coordinate)
                return true;
        }

        return false;
    }

    private void HandleResourceCollected(
        ResourceController resource,
        ResourceDefinition definition,
        int amount)
    {
        RemoveResourceTracking(resource);

        OnResourceCollected?.Invoke(definition, amount);

        Debug.Log(
            $"Collected {definition.DisplayName} x{amount}",
            this);
    }

    private void HandleResourceDestroyed(ResourceController resource)
    {
        RemoveResourceTracking(resource);
    }

    private void RemoveResourceTracking(ResourceController resource)
    {
        if (resource == null)
            return;

        resource.OnCollected -= HandleResourceCollected;
        resource.OnDestroyed -= HandleResourceDestroyed;

        activeResources.Remove(resource);
        resourceCoordinates.Remove(resource);
    }

    private void CleanupDestroyedResources()
    {
        for (int i = activeResources.Count - 1; i >= 0; i--)
        {
            if (activeResources[i] == null)
                activeResources.RemoveAt(i);
        }
    }

    private bool ValidateReferences()
    {
        if (gridManager == null)
        {
            Debug.LogError(
                "ResourceSpawner: GridManager is missing.",
                this);
            return false;
        }

        if (resourcePrefab == null)
        {
            Debug.LogError(
                "ResourceSpawner: Resource Prefab is missing.",
                this);
            return false;
        }

        if (spawnConfig == null)
        {
            Debug.LogError(
                "ResourceSpawner: Resource Spawn Config is missing.",
                this);
            return false;
        }

        if (gridManager.Config == null)
        {
            Debug.LogError(
                "ResourceSpawner: GridManager has no Grid Config.",
                this);
            return false;
        }

        return true;
    }

    [ContextMenu("Debug/Spawn One Resource")]
    private void DebugSpawnResource()
    {
        SpawnResource();
    }
}