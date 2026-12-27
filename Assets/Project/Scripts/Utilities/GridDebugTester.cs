
using UnityEngine;

public class GridDebugTester : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager gridManager;

    [Header("Test Coordinate")]
    [SerializeField] private int testRow = 2;
    [SerializeField] private int testColumn = 4;

    [ContextMenu("Test Grid Coordinate")]
    private void TestGridCoordinate()
    {
        if (gridManager == null || !gridManager.IsInitialized)
        {
            Debug.LogError("GridManager is not ready.", this);
            return;
        }

        GridCoordinate coordinate =
            new GridCoordinate(testRow, testColumn);

        if (!gridManager.TryGetCell(coordinate, out GridCell cell))
        {
            Debug.LogError(
                $"Invalid coordinate: {coordinate}",
                this);
            return;
        }

        Vector2 worldPosition = cell.WorldPosition;

        Debug.Log(
            $"Grid {coordinate} -> World {worldPosition}",
            this);

        bool success = gridManager.TryWorldToGrid(
            worldPosition,
            out GridCoordinate convertedCoordinate);

        if (!success)
        {
            Debug.LogError("WorldToGrid conversion failed.", this);
            return;
        }

        Debug.Log(
            $"World {worldPosition} -> Grid {convertedCoordinate}",
            this);

        Debug.Assert(
            coordinate == convertedCoordinate,
            "Grid coordinate conversion mismatch!");
    }

    [ContextMenu("Test Invalid Coordinate")]
    private void TestInvalidCoordinate()
    {
        if (gridManager == null || !gridManager.IsInitialized)
            return;

        GridCoordinate invalidCoordinate =
            new GridCoordinate(-1, 100);

        bool valid =
            gridManager.IsValidCoordinate(invalidCoordinate);

        Debug.Log(
            $"Invalid coordinate test result: {valid}",
            this);

        Debug.Assert(!valid, "Invalid coordinate was accepted!");
    }
}
