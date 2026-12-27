
using System.Collections.Generic;
using UnityEngine;

public class MonsterTargeting : MonoBehaviour
{
    private GridManager gridManager;
    private ObstacleManager obstacleManager;

    private readonly Queue<GridCoordinate> frontier =
        new Queue<GridCoordinate>();

    private readonly Dictionary<GridCoordinate, GridCoordinate> cameFrom =
        new Dictionary<GridCoordinate, GridCoordinate>();

    private static readonly int[] RowOffsets = { -1, 0, 0, 1 };
    private static readonly int[] ColumnOffsets = { 0, -1, 1, 0 };

    public void Initialize(
        GridManager manager,
        ObstacleManager obstacles,
        MonsterConfig monsterConfig)
    {
        gridManager = manager;
        obstacleManager = obstacles;
    }

    public bool IsCellBlocked(GridCoordinate coordinate)
    {
        if (gridManager == null ||
            !gridManager.IsWalkableCell(coordinate))
        {
            return true;
        }

        return obstacleManager != null &&
               obstacleManager.IsBlockedForMonster(coordinate);
    }

    public bool TryFindPath(
        GridCoordinate start,
        List<GridCoordinate> path)
    {
        path.Clear();
        frontier.Clear();
        cameFrom.Clear();

        if (gridManager == null ||
            !gridManager.IsInitialized ||
            IsCellBlocked(start))
        {
            return false;
        }

        frontier.Enqueue(start);
        cameFrom.Add(start, start);

        while (frontier.Count > 0)
        {
            GridCoordinate current = frontier.Dequeue();

            if (current.Row == 0)
            {
                BuildPath(start, current, path);
                return true;
            }

            for (int i = 0; i < RowOffsets.Length; i++)
            {
                GridCoordinate next = new GridCoordinate(
                    current.Row + RowOffsets[i],
                    current.Column + ColumnOffsets[i]);

                if (cameFrom.ContainsKey(next) ||
                    IsCellBlocked(next))
                {
                    continue;
                }

                cameFrom.Add(next, current);
                frontier.Enqueue(next);
            }
        }

        return false;
    }

    private void BuildPath(
        GridCoordinate start,
        GridCoordinate destination,
        List<GridCoordinate> path)
    {
        GridCoordinate current = destination;

        while (current != start)
        {
            path.Add(current);
            current = cameFrom[current];
        }

        path.Reverse();
    }
}
