
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewGridShapeConfig", menuName = "Game/Grid/Grid Shape Config")]
public class GridShapeConfig : ScriptableObject
{
    [Header("Map Matrix")]
    [Tooltip("Each string represents one row. Row 0 is the bottom row.")]
    [SerializeField]
    private List<string> matrixRows = new List<string>();

    public int RowCount => matrixRows != null ? matrixRows.Count : 0;

    public int GetCellValue(int row, int column)
    {
        if (matrixRows == null)
            return 0;

        if (row < 0 || row >= matrixRows.Count)
            return 0;

        string rowData = matrixRows[row];

        if (string.IsNullOrEmpty(rowData))
            return 0;

        if (column < 0 || column >= rowData.Length)
            return 0;

        char value = rowData[column];

        if (value < '0' || value > '2')
            return 0;

        return value - '0';
    }

    public bool IsValidCoordinate(GridCoordinate coordinate, GridConfig gridConfig)
    {
        if (gridConfig == null)
            return false;

        if (coordinate.Row < 0 ||
            coordinate.Row >= gridConfig.Rows)
            return false;

        if (coordinate.Column < 0 ||
            coordinate.Column >= gridConfig.Columns)
            return false;

        return GetCellValue(coordinate.Row, coordinate.Column) != 0;
    }

    public bool IsWalkable(GridCoordinate coordinate)
    {
        return GetCellValue(coordinate.Row, coordinate.Column) == 1;
    }

    public bool IsObstacle(GridCoordinate coordinate)
    {
        return GetCellValue( coordinate.Row, coordinate.Column) == 2;
    }

    public List<GridCoordinate> GetValidCoordinates(GridConfig gridConfig)
    {
        List<GridCoordinate> result = new List<GridCoordinate>();

        if (gridConfig == null)
            return result;

        for (int row = 0; row < gridConfig.Rows; row++)
        {
            for (int column = 0; column < gridConfig.Columns; column++)
            {
                GridCoordinate coordinate = new GridCoordinate(row, column);

                if (GetCellValue(row, column) != 0)
                {
                    result.Add(coordinate);
                }
            }
        }

        return result;
    }

    private void OnValidate()
    {
        if (matrixRows == null)
            matrixRows = new List<string>();

        for (int i = 0; i < matrixRows.Count; i++)
        {
            if (string.IsNullOrEmpty(matrixRows[i]))
                continue;

            char[] characters = matrixRows[i].ToCharArray();

            for (int j = 0; j < characters.Length; j++)
            {
                if (characters[j] < '0' ||  characters[j] > '2')
                {
                    characters[j] = '0';
                }
            }

            matrixRows[i] = new string(characters);
        }
    }
}
