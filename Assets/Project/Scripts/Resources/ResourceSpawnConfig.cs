using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ResourceSpawnEntry
{
    [SerializeField] private ResourceDefinition resource;
    [Min(0)]
    [SerializeField] private int spawnWeight = 1;

    public ResourceDefinition Resource => resource;
    public int SpawnWeight => spawnWeight;
}

[CreateAssetMenu(
    fileName = "ResourceSpawnConfig",
    menuName = "Game/Resources/Resource Spawn Config")]
public class ResourceSpawnConfig : ScriptableObject
{
    [Header("Spawn Settings")]
    [SerializeField] private bool spawnOnStart = true;

    [Min(0)]
    [SerializeField] private int initialSpawnCount = 5;

    [Min(0.1f)]
    [SerializeField] private float spawnInterval = 4f;

    [Min(1)]
    [SerializeField] private int maxAliveResources = 10;

    [Header("Resource Types")]
    [SerializeField]
    private List<ResourceSpawnEntry> spawnEntries =
        new List<ResourceSpawnEntry>();

    public bool SpawnOnStart => spawnOnStart;
    public int InitialSpawnCount => initialSpawnCount;
    public float SpawnInterval => spawnInterval;
    public int MaxAliveResources => maxAliveResources;
    public IReadOnlyList<ResourceSpawnEntry> SpawnEntries => spawnEntries;

    private void OnValidate()
    {
        initialSpawnCount = Mathf.Max(0, initialSpawnCount);
        spawnInterval = Mathf.Max(0.1f, spawnInterval);
        maxAliveResources = Mathf.Max(1, maxAliveResources);
    }
}