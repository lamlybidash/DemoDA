
using System;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private GridConfig gridConfig;
    [SerializeField] private GridShapeConfig shapeConfig;


    private readonly Dictionary<GridCoordinate, GridCell> cells =
        new Dictionary<GridCoordinate, GridCell>();

    private bool isInitialized;

    public GridConfig Config => gridConfig;
    public GridShapeConfig ShapeConfig => shapeConfig;
    public bool IsInitialized => isInitialized;

    public int Rows => gridConfig != null ? gridConfig.Rows : 0;
    public int Columns => gridConfig != null ? gridConfig.Columns : 0;

    public event Action OnGridInitialized;

    private void Awake()
    {
        InitializeGrid();
    }

    public void InitializeGrid()
    {
        if (gridConfig == null)
        {
            Debug.LogError("GridManager: GridConfig is missing.", this);
            return;
        }

        if (shapeConfig == null)
        {
            Debug.LogError("GridManager: GridShapeConfig is missing.", this);
            return;
        }

        BuildCells();
        isInitialized = true;

        OnGridInitialized?.Invoke();
    }

    private void BuildCells()
    {
        cells.Clear();

        List<GridCoordinate> coordinates = shapeConfig.GetValidCoordinates(gridConfig);

        foreach (GridCoordinate coordinate in coordinates)
        {
            Vector2 worldPosition = gridConfig.GetCellCenter(coordinate);

            cells.Add( coordinate, new GridCell(coordinate, worldPosition));
        }
    }

    public bool IsValidCoordinate(GridCoordinate coordinate)
    {
        return isInitialized && cells.ContainsKey(coordinate);
    }

    public bool IsCellInsideMap(GridCoordinate coordinate)
    {
        return IsValidCoordinate(coordinate);
    }

    public bool TryGetCell(
        GridCoordinate coordinate,
        out GridCell cell)
    {
        return cells.TryGetValue(coordinate, out cell);
    }

    public Vector2 GridToWorld(GridCoordinate coordinate)
    {
        if (cells.TryGetValue(coordinate, out GridCell cell))
            return cell.WorldPosition;

        return gridConfig != null
            ? gridConfig.GetCellCenter(coordinate)
            : Vector2.zero;
    }

    public Vector2 GetCellWorldPosition(GridCoordinate coordinate)
    {
        return GridToWorld(coordinate);
    }

    public bool TryWorldToGrid(
        Vector2 worldPosition,
        out GridCoordinate coordinate)
    {
        coordinate = default;

        if (gridConfig == null || !isInitialized)
            return false;

        float columnFloat = (worldPosition.x - gridConfig.Origin.x) / gridConfig.StepX;

        float rowFloat = (worldPosition.y - gridConfig.Origin.y) / gridConfig.StepY;

        int column = Mathf.FloorToInt(columnFloat);
        int row = Mathf.FloorToInt(rowFloat);

        GridCoordinate candidate = new GridCoordinate(row, column);

        if (!cells.ContainsKey(candidate))
            return false;

        coordinate = candidate;
        return true;
    }

    public List<GridCoordinate> GetValidCoordinates()
    {
        return new List<GridCoordinate>(cells.Keys);
    }

    public List<GridCoordinate> GetValidCoordinatesInRow(int row)
    {
        List<GridCoordinate> result = new List<GridCoordinate>();

        foreach (GridCoordinate coordinate in cells.Keys)
        {
            if (coordinate.Row == row)
                result.Add(coordinate);
        }

        result.Sort((a, b) => a.Column.CompareTo(b.Column));
        return result;
    }

    public int GetCellValue(GridCoordinate coordinate)
    {
        if (shapeConfig == null)
            return 0;

        return shapeConfig.GetCellValue(
            coordinate.Row,
            coordinate.Column);
    }

    public bool IsWalkableCell(GridCoordinate coordinate)
    {
        return IsValidCoordinate(coordinate) && GetCellValue(coordinate) == 1;
    }

    public bool IsObstacleCell(GridCoordinate coordinate)
    {
        return IsValidCoordinate(coordinate) && GetCellValue(coordinate) == 2;
    }
    public bool TryOccupy(GridCoordinate coordinate, object owner)
    {
        if (!cells.TryGetValue(coordinate, out GridCell cell))
            return false;

        return cell.TryOccupy(owner);
    }

    public void ReleaseOccupancy(GridCoordinate coordinate, object owner)
    {
        if (cells.TryGetValue(coordinate, out GridCell cell))
            cell.Release(owner);
    }

    public bool IsCellOccupied(GridCoordinate coordinate)
    {
        return cells.TryGetValue(coordinate, out GridCell cell)
            && cell.IsOccupied;
    }

    public bool IsCellOccupiedBy(GridCoordinate coordinate, object owner)
    {
        return cells.TryGetValue(coordinate, out GridCell cell)
            && cell.IsOccupiedBy(owner);
    }

    public bool TrySetOccupied(GridCoordinate coordinate, bool occupied)
    {
        if (!cells.TryGetValue(coordinate, out GridCell cell))
            return false;

        cell.SetOccupied(occupied);
        return true;
    }

    [ContextMenu("Rebuild Grid")]
    public void RebuildGrid()
    {
        if (isInitialized)
        {
            Debug.LogWarning("GridManager: Rebuilding while actors are active may reset occupancy.", this);
        }

        isInitialized = false;
        BuildCells();
        isInitialized = true;

        OnGridInitialized?.Invoke();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (Application.isPlaying)
            return;
    }
#endif
}
