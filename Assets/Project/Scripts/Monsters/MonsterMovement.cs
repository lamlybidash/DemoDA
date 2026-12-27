
using System.Collections.Generic;
using UnityEngine;

public class MonsterMovement : MonoBehaviour
{
    private GridManager gridManager;
    private MonsterConfig config;
    private MonsterTargeting targeting;
    private MonsterController controller;

    private readonly List<GridCoordinate> path =
        new List<GridCoordinate>();

    private GridCoordinate currentCell;

    private int pathIndex;
    private float repathTimer;

    private bool isInitialized;
    private bool isStopped;
    private bool isBlocked;
    private bool isExiting;

    public int CurrentLane => currentCell.Column;

    public int TargetLane =>
        pathIndex < path.Count
            ? path[pathIndex].Column
            : currentCell.Column;

    public bool IsStopped => isStopped;
    public bool IsBlocked => isBlocked;

    public bool IsDetouring =>
        pathIndex < path.Count &&
        path[pathIndex].Column != currentCell.Column;

    public void Initialize(
        GridManager manager,
        MonsterConfig monsterConfig,
        MonsterTargeting monsterTargeting,
        GridCoordinate coordinate)
    {
        if (manager == null ||
            monsterConfig == null ||
            monsterTargeting == null)
        {
            Debug.LogError(
                "[MonsterMovement] Missing references.",
                this);
            return;
        }

        gridManager = manager;
        config = monsterConfig;
        targeting = monsterTargeting;
        controller = GetComponent<MonsterController>();

        currentCell = coordinate;
        pathIndex = 0;
        repathTimer = 0f;

        isStopped = false;
        isBlocked = false;
        isExiting = false;
        isInitialized = true;
    }

    private void Update()
    {
        if (!isInitialized || isStopped)
            return;

        if (controller == null || controller.IsDead)
        {
            StopMovement();
            return;
        }

        if (isExiting)
        {
            MoveToSouthBoundary(Time.deltaTime);
            return;
        }

        UpdateMovement(Time.deltaTime);
    }

    private void UpdateMovement(float deltaTime)
    {
        if (pathIndex >= path.Count)
        {
            // Đã đến tâm ô cuối cùng của Row 0.
            if (currentCell.Row == 0)
            {
                isExiting = true;
                isBlocked = false;
                return;
            }

            repathTimer -= deltaTime;

            if (repathTimer > 0f)
                return;

            repathTimer = config.RepathInterval;

            if (!targeting.TryFindPath(currentCell, path))
            {
                isBlocked = true;
                return;
            }

            pathIndex = 0;
            isBlocked = false;

            if (path.Count == 0)
                return;
        }

        GridCoordinate nextCell = path[pathIndex];

        // Vật cản động có thể xuất hiện sau khi đã tính đường.
        if (targeting.IsCellBlocked(nextCell))
        {
            path.Clear();
            pathIndex = 0;
            repathTimer = 0f;
            isBlocked = true;
            return;
        }

        Vector3 targetPosition =
            gridManager.GridToWorld(nextCell);

        targetPosition.z = transform.position.z;

        float speed = nextCell.Column != currentCell.Column
            ? config.LaneChangeSpeed
            : config.MovementSpeed;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * deltaTime);

        if ((transform.position - targetPosition).sqrMagnitude
            <= 0.000001f)
        {
            transform.position = targetPosition;
            currentCell = nextCell;
            pathIndex++;

            // Đến Row 0 thì kết thúc tuyến đường.
            // Frame tiếp theo sẽ đi tới mép phía Nam.
            if (currentCell.Row == 0)
            {
                path.Clear();
                pathIndex = 0;
                isExiting = true;
            }
        }
    }

    private void MoveToSouthBoundary(float deltaTime)
    {
        float southY = gridManager.Config.Origin.y;

        Vector3 targetPosition = transform.position;
        targetPosition.y = southY;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            config.MovementSpeed * deltaTime);

        if (transform.position.y <= southY)
        {
            controller.NotifyReachedSouthBoundary();
            StopMovement();
        }
    }

    public void StopMovement()
    {
        isStopped = true;
    }

    public void ResumeMovement()
    {
        if (isInitialized)
            isStopped = false;
    }
}
