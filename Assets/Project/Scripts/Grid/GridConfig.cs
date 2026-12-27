using UnityEngine;

[CreateAssetMenu(
    fileName = "GridConfig",
    menuName = "Game/Grid/Grid Config")]
public class GridConfig : ScriptableObject
{
    [Header("Grid Dimensions")]
    [Min(1)]
    [SerializeField] private int rows = 5;

    [Min(1)]
    [SerializeField] private int columns = 9;

    [Header("Cell Settings")]
    [Min(0.01f)]
    [SerializeField] private float cellWidth = 1f;

    [Min(0.01f)]
    [SerializeField] private float cellHeight = 1f;

    [Min(0f)]
    [SerializeField] private float spacingX = 0.1f;

    [Min(0f)]
    [SerializeField] private float spacingY = 0.1f;

    [Header("World Position")]
    [SerializeField] private Vector2 origin = Vector2.zero;

    public int Rows => rows;
    public int Columns => columns;

    public float CellWidth => cellWidth;
    public float CellHeight => cellHeight;

    public float SpacingX => spacingX;
    public float SpacingY => spacingY;

    public Vector2 Origin => origin;

    public float StepX => cellWidth + spacingX;
    public float StepY => cellHeight + spacingY;

    public Vector2 CellSize =>
        new Vector2(cellWidth, cellHeight);

    public Vector2 GetCellCenter(GridCoordinate coordinate)
    {
        float x = origin.x + (coordinate.Column * StepX)
                  + (cellWidth * 0.5f);

        float y = origin.y + (coordinate.Row * StepY)
                  + (cellHeight * 0.5f);

        return new Vector2(x, y);
    }

    public bool IsValidCoordinate(GridCoordinate coordinate)
    {
        return coordinate.Row >= 0
            && coordinate.Row < rows
            && coordinate.Column >= 0
            && coordinate.Column < columns;
    }

    private void OnValidate()
    {
        rows = Mathf.Max(1, rows);
        columns = Mathf.Max(1, columns);

        cellWidth = Mathf.Max(0.01f, cellWidth);
        cellHeight = Mathf.Max(0.01f, cellHeight);

        spacingX = Mathf.Max(0f, spacingX);
        spacingY = Mathf.Max(0f, spacingY);
    }
}