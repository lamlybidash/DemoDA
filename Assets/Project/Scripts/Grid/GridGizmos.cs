
using UnityEngine;

public class GridGizmos : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager gridManager;

    [Header("Display")]
    [SerializeField] private bool showGrid = true;
    [SerializeField] private bool showCellCenters = true;
    [SerializeField] private bool showCoordinates = true;

    [Header("Colors")]
    [SerializeField] private Color gridColor = Color.green;
    [SerializeField] private Color centerColor = Color.yellow;

    [Header("Appearance")]
    [SerializeField] private float centerRadius = 0.04f;

    private void OnDrawGizmos()
    {
        if (!showGrid || gridManager == null)
            return;

        GridConfig config = gridManager.Config;

        if (config == null)
            return;

        int rows = config.Rows;
        int columns = config.Columns;

        Vector2 origin = config.Origin;

        float width =
            columns * config.CellWidth +
            (columns - 1) * config.SpacingX;

        float height =
            rows * config.CellHeight +
            (rows - 1) * config.SpacingY;

        Gizmos.color = gridColor;

        // Vẽ đường viền ngoài.
        Vector3 bottomLeft = origin;
        Vector3 bottomRight = origin + Vector2.right * width;
        Vector3 topLeft = origin + Vector2.up * height;
        Vector3 topRight = origin + new Vector2(width, height);

        Gizmos.DrawLine(bottomLeft, bottomRight);
        Gizmos.DrawLine(bottomRight, topRight);
        Gizmos.DrawLine(topRight, topLeft);
        Gizmos.DrawLine(topLeft, bottomLeft);

        // Vẽ tâm từng ô.
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                GridCoordinate coordinate =
                    new GridCoordinate(row, column);

                Vector2 center =
                    config.GetCellCenter(coordinate);

                if (showCellCenters)
                {
                    Gizmos.color = centerColor;

                    Gizmos.DrawSphere(
                        center,
                        centerRadius);
                }

#if UNITY_EDITOR
                if (showCoordinates)
                {
                    UnityEditor.Handles.Label(
                        center + Vector2.up * 0.12f,
                        $"{row},{column}");
                }
#endif
            }
        }
    }
}
