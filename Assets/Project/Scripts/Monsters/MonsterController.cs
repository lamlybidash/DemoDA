
using System;
using UnityEngine;

public class MonsterController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private MonsterConfig monsterConfig;
    [SerializeField] private ObstacleManager obstacleManager;

    private MonsterMovement monsterMovement;
    private MonsterTargeting monsterTargeting;

    private GridCoordinate spawnCoordinate;

    private int currentHealth;
    private bool isInitialized;
    private bool isDead;
    private bool hasReachedSouthBoundary;

    public GridManager GridManager => gridManager;
    public MonsterConfig Config => monsterConfig;

    public GridCoordinate SpawnCoordinate => spawnCoordinate;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => monsterConfig != null
        ? monsterConfig.MaxHealth
        : 0;

    public bool IsInitialized => isInitialized;
    public bool IsDead => isDead;

    public bool HasReachedSouthBoundary =>
        hasReachedSouthBoundary;

    public event Action<MonsterController> OnMonsterInitialized;

    public event Action<
        MonsterController,
        int,
        int> OnHealthChanged;

    public event Action<MonsterController> OnDied;

    public event Action<MonsterController> OnReachedSouthBoundary;

    private void Awake()
    {
        monsterMovement = GetComponent<MonsterMovement>();
        monsterTargeting = GetComponent<MonsterTargeting>();
    }

    public void Initialize(GridManager manager, MonsterConfig config, GridCoordinate coordinate)
    {
        Initialize(
            manager,
            config,
            null,
            coordinate);
    }

    public void Initialize(
        GridManager manager,
        MonsterConfig config,
        ObstacleManager obstacles,
        GridCoordinate coordinate)
    {
        if (manager == null || config == null)
        {
            Debug.LogError(
                "MonsterController: Missing GridManager or MonsterConfig.",
                this);

            return;
        }

        if (!manager.IsInitialized ||
            !manager.IsWalkableCell(coordinate))
        {
            Debug.LogError(
                $"MonsterController: Invalid spawn coordinate {coordinate}.",
                this);

            return;
        }

        if (monsterMovement == null || monsterTargeting == null)
        {
            Debug.LogError(
                "MonsterController: MonsterMovement or MonsterTargeting is missing.",
                this);

            return;
        }

        gridManager = manager;
        monsterConfig = config;
        obstacleManager = obstacles;

        spawnCoordinate = coordinate;

        currentHealth = monsterConfig.MaxHealth;

        isDead = false;
        isInitialized = false;
        hasReachedSouthBoundary = false;

        transform.position = gridManager.GridToWorld(coordinate);

        monsterTargeting.Initialize(
            gridManager,
            obstacleManager,
            monsterConfig);

        monsterMovement.Initialize(
            gridManager,
            monsterConfig,
            monsterTargeting,
            coordinate);

        isInitialized = true;

        OnMonsterInitialized?.Invoke(this);
    }

    public void TakeDamage(int damage)
    {
        if (!isInitialized || isDead || damage <= 0)
            return;

        int previousHealth = currentHealth;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage);

        OnHealthChanged?.Invoke(
            this,
            previousHealth,
            currentHealth);

        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (monsterMovement != null)
            monsterMovement.StopMovement();

        OnDied?.Invoke(this);

        Destroy(gameObject);
    }

    public void NotifyReachedSouthBoundary()
    {
        if (!isInitialized ||
            isDead ||
            hasReachedSouthBoundary)
        {
            return;
        }

        hasReachedSouthBoundary = true;

        OnReachedSouthBoundary?.Invoke(this);

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (monsterMovement != null)
            monsterMovement.StopMovement();
    }
}