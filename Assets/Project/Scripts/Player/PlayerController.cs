
using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private PlayerConfig playerConfig;
    [SerializeField] private ObstacleManager obstacleManager;

    private GridCoordinate currentCoordinate;
    private GridCoordinate targetCoordinate;

    public GridManager GridManager => gridManager;
    public PlayerConfig Config => playerConfig;

    public GridCoordinate CurrentCoordinate => currentCoordinate;
    public GridCoordinate TargetCoordinate => targetCoordinate;

    public bool IsInitialized { get; private set; }
    public bool IsMoving { get; private set; }

    public event Action<PlayerController> OnPlayerInitialized;

    public event Action<
        GridCoordinate,
        GridCoordinate,
        Vector2,
        Vector2
    > OnMoveRequested;

    public event Action<
        GridCoordinate,
        GridCoordinate
    > OnPositionChanged;

    public event Action<GridCoordinate> OnMoveCompleted;

    private void Start()
    {
        InitializePlayer();
    }

    public void InitializePlayer()
    {
        if (IsInitialized)
            return;

        if (gridManager == null || playerConfig == null)
        {
            Debug.LogError(
                "[PlayerController] Missing references.",
                this
            );
            return;
        }

        if (!gridManager.IsInitialized)
        {
            Debug.LogError(
                "[PlayerController] GridManager is not initialized.",
                this
            );
            return;
        }

        GridCoordinate startingCoordinate =
            playerConfig.StartingCoordinate;

        if (!gridManager.TryGetCell(
            startingCoordinate,
            out GridCell startingCell))
        {
            Debug.LogError(
                "[PlayerController] Invalid starting coordinate.",
                this
            );
            return;
        }

        if (!gridManager.TryOccupy(
            startingCoordinate,
            this))
        {
            Debug.LogError(
                "[PlayerController] Starting cell is occupied.",
                this
            );
            return;
        }

        currentCoordinate = startingCoordinate;
        targetCoordinate = startingCoordinate;

        transform.position = startingCell.WorldPosition;

        IsMoving = false;
        IsInitialized = true;

        OnPlayerInitialized?.Invoke(this);
    }

    public void MoveUp()
    {
        RequestMove(1, 0);
    }

    public void MoveDown()
    {
        RequestMove(-1, 0);
    }

    public void MoveLeft()
    {
        RequestMove(0, -1);
    }

    public void MoveRight()
    {
        RequestMove(0, 1);
    }


    private bool RequestMove(int rowOffset, int columnOffset)
    {
        if (!IsInitialized || IsMoving)
            return false;

        if (gridManager == null)
            return false;

        // Tính ô đích.
        GridCoordinate destination = new GridCoordinate(
            currentCoordinate.Row + rowOffset,
            currentCoordinate.Column + columnOffset
        );

        if (gridManager.IsObstacleCell(destination))
            return false;

        if (obstacleManager != null &&
            obstacleManager.IsBlockedForPlayer(destination))
        {
            return false;
        }

        // Kiểm tra ô đích có nằm trong hình dạng map không.
        if (!gridManager.TryGetCell(
            destination,
            out GridCell targetCell))
        {
            return false;
        }

        // Kiểm tra obstacle tại ô đích.
        if (obstacleManager != null &&
            obstacleManager.IsBlockedForPlayer(destination))
        {
            return false;
        }

        // Đặt trước ô đích để tránh chủ thể khác chiếm.
        if (!gridManager.TryOccupy(destination, this))
            return false;

        targetCoordinate = destination;
        IsMoving = true;

        OnMoveRequested?.Invoke(
            currentCoordinate,
            destination,
            transform.position,
            targetCell.WorldPosition
        );

        return true;
    }


    public void CompleteMovement()
    {
        if (!IsInitialized || !IsMoving)
            return;

        GridCoordinate previousCoordinate = currentCoordinate;

        currentCoordinate = targetCoordinate;
        IsMoving = false;

        gridManager.ReleaseOccupancy(
            previousCoordinate,
            this
        );

        OnPositionChanged?.Invoke(
            previousCoordinate,
            currentCoordinate
        );

        OnMoveCompleted?.Invoke(currentCoordinate);
    }

    private void OnDestroy()
    {
        if (gridManager == null || !gridManager.IsInitialized)
            return;

        if (IsInitialized)
        {
            gridManager.ReleaseOccupancy(
                currentCoordinate,
                this
            );

            if (IsMoving)
            {
                gridManager.ReleaseOccupancy(
                    targetCoordinate,
                    this
                );
            }
        }
    }
}
