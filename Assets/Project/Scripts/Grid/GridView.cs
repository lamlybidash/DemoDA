
using System.Collections.Generic;
using UnityEngine;

public class GridView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private GridCellView cellViewPrefab;

    [Header("Visual")]
    [SerializeField] private Color cellColor = Color.white;
    [SerializeField] private int sortingOrder;

    private readonly List<GridCellView> spawnedViews =
        new List<GridCellView>();

    private void OnEnable()
    {
        if (gridManager == null)
            return;

        gridManager.OnGridInitialized += BuildGrid;

        if (gridManager.IsInitialized)
            BuildGrid();
    }

    private void OnDisable()
    {
        if (gridManager != null)
            gridManager.OnGridInitialized -= BuildGrid;
    }

    private void BuildGrid()
    {
        if (gridManager == null || cellViewPrefab == null)
            return;

        ClearGrid();

        GridConfig config = gridManager.Config;

        if (config == null)
            return;

        foreach (GridCoordinate coordinate in gridManager.GetValidCoordinates())
        {
            Vector2 position = gridManager.GridToWorld(coordinate);

            GridCellView view = Instantiate(
                cellViewPrefab,
                position,
                Quaternion.identity,
                transform);

            view.Initialize(
                coordinate,
                config.CellSize,
                cellColor);

            SpriteRenderer renderer =
                view.GetComponent<SpriteRenderer>();

            if (renderer != null)
                renderer.sortingOrder = sortingOrder;

            spawnedViews.Add(view);
        }
    }

    private void ClearGrid()
    {
        foreach (GridCellView view in spawnedViews)
        {
            if (view == null)
                continue;

            if (Application.isPlaying)
                Destroy(view.gameObject);
            else
                DestroyImmediate(view.gameObject);
        }

        spawnedViews.Clear();
    }

    public void RebuildGrid()
    {
        BuildGrid();
    }

    private void OnDestroy()
    {
        ClearGrid();
    }
}
