
using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class ProjectileController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private ObstacleManager obstacleManager;

    private Rigidbody2D rb;
    private Collider2D projectileCollider;

    private Vector2 direction;
    private float speed;
    private float lifetime;
    private float elapsedTime;
    private int damage;

    private bool isInitialized;
    private bool hasResolved;

    public bool IsInitialized => isInitialized;
    public bool HasResolved => hasResolved;

    public event Action<
        ProjectileController,
        MonsterController,
        int> OnMonsterHit;

    public event Action<ProjectileController> OnObstacleHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        projectileCollider = GetComponent<Collider2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        projectileCollider.isTrigger = true;
    }

    public bool Initialize(Vector2 travelDirection, float projectileSpeed, int projectileDamage, float projectileLifetime)
    {
        return Initialize(travelDirection, projectileSpeed, projectileDamage, projectileLifetime, gridManager, obstacleManager);
    }

    public bool Initialize(Vector2 travelDirection, float projectileSpeed, int projectileDamage, float projectileLifetime, GridManager manager, ObstacleManager obstacles)
    {
        if (travelDirection.sqrMagnitude <= 0f)
        {
            Debug.LogError("ProjectileController: Invalid travel direction.", this);
            Destroy(gameObject);
            return false;
        }

        gridManager = manager;
        obstacleManager = obstacles;

        direction = travelDirection.normalized;
        speed = Mathf.Max(0.1f, projectileSpeed);
        damage = Mathf.Max(1, projectileDamage);
        lifetime = Mathf.Max(0.1f, projectileLifetime);

        elapsedTime = 0f;
        hasResolved = false;
        isInitialized = true;
        return isInitialized;
    }

    private void FixedUpdate()
    {
        if (!isInitialized || hasResolved)
            return;

        Vector2 currentPosition = rb.position;

        Vector2 nextPosition =
            currentPosition + direction * speed * Time.fixedDeltaTime;

        // Kiểm tra các ô trên đường đi để tránh xuyên qua
        // obstacle chỉ được khai báo trong Grid Matrix.
        if (CheckLogicalObstacles(currentPosition, nextPosition))
            return;

        rb.MovePosition(nextPosition);
    }

    private void Update()
    {
        if (!isInitialized || hasResolved)
            return;

        elapsedTime += Time.deltaTime;

        if (elapsedTime >= lifetime)
        {
            ResolveAndDestroy();
        }
    }

    private bool CheckLogicalObstacles(
        Vector2 startPosition,
        Vector2 endPosition)
    {
        if (gridManager == null || !gridManager.IsInitialized)
            return false;

        float distance = Vector2.Distance(
            startPosition,
            endPosition);

        float sampleDistance = 0.1f;

        if (gridManager.Config != null)
        {
            sampleDistance = Mathf.Max(
                0.01f,
                Mathf.Min(
                    gridManager.Config.CellWidth,
                    gridManager.Config.CellHeight) * 0.25f);
        }

        int sampleCount = Mathf.Max(
            1,
            Mathf.CeilToInt(distance / sampleDistance));

        for (int i = 1; i <= sampleCount; i++)
        {
            float t = (float)i / sampleCount;

            Vector2 samplePosition = Vector2.Lerp(
                startPosition,
                endPosition,
                t);

            if (!gridManager.TryWorldToGrid(
                samplePosition,
                out GridCoordinate coordinate))
            {
                continue;
            }

            if (gridManager.IsObstacleCell(coordinate))
            {
                ResolveObstacleHit();
                return true;
            }

            if (obstacleManager != null &&
                obstacleManager.BlocksProjectile(coordinate))
            {
                ResolveObstacleHit();
                return true;
            }
        }

        return false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isInitialized || hasResolved)
            return;

        // Ưu tiên kiểm tra obstacle trước Monster.
        ObstacleController obstacle =
            other.GetComponentInParent<ObstacleController>();

        if (obstacle != null && obstacle.BlocksProjectile)
        {
            ResolveObstacleHit();
            return;
        }

        MonsterController monster =
            other.GetComponentInParent<MonsterController>();

        if (monster == null || monster.IsDead)
            return;

        ResolveMonsterHit(monster);
    }

    private void ResolveMonsterHit(MonsterController monster)
    {
        if (hasResolved || monster == null || monster.IsDead)
            return;

        hasResolved = true;

        monster.TakeDamage(damage);

        OnMonsterHit?.Invoke(this, monster, damage);

        Destroy(gameObject);
    }

    private void ResolveObstacleHit()
    {
        if (hasResolved)
            return;

        hasResolved = true;

        OnObstacleHit?.Invoke(this);

        Destroy(gameObject);
    }

    private void ResolveAndDestroy()
    {
        if (hasResolved)
            return;

        hasResolved = true;
        Destroy(gameObject);
    }
}
