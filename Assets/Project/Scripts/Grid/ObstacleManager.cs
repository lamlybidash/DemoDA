
using System.Collections.Generic;
using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;

    private readonly Dictionary<GridCoordinate, ObstacleController> obstacles =
        new Dictionary<GridCoordinate, ObstacleController>();

    public int ObstacleCount => obstacles.Count;

    private void Awake()
    {
        if (gridManager == null)
            gridManager = FindObjectOfType<GridManager>();
    }

    public bool RegisterObstacle(ObstacleController obstacle)
    {
        if (obstacle == null || !obstacle.IsInitialized)
            return false;

        GridCoordinate coordinate = obstacle.Coordinate;

        if (gridManager == null || !gridManager.IsValidCoordinate(coordinate))
            return false;

        if (obstacles.ContainsKey(coordinate))
            return false;

        obstacles.Add(coordinate, obstacle);
        return true;
    }

    public void UnregisterObstacle(ObstacleController obstacle)
    {
        if (obstacle == null)
            return;

        GridCoordinate coordinate = obstacle.Coordinate;

        if (obstacles.TryGetValue(coordinate, out ObstacleController current)
            && current == obstacle)
        {
            obstacles.Remove(coordinate);
        }
    }

    public bool HasObstacle(GridCoordinate coordinate)
    {
        return obstacles.TryGetValue(coordinate, out ObstacleController obstacle)
            && obstacle != null;
    }

    public bool BlocksPlayer(GridCoordinate coordinate)
    {
        return TryGetObstacle(coordinate, out ObstacleController obstacle)
            && obstacle.BlocksPlayer;
    }

    public bool BlocksMonster(GridCoordinate coordinate)
    {
        return TryGetObstacle(coordinate, out ObstacleController obstacle)
            && obstacle.BlocksMonster;
    }

    public bool BlocksProjectile(GridCoordinate coordinate)
    {
        return TryGetObstacle(coordinate, out ObstacleController obstacle)
            && obstacle.BlocksProjectile;
    }

    public bool TryGetObstacle(
        GridCoordinate coordinate,
        out ObstacleController obstacle)
    {
        if (obstacles.TryGetValue(coordinate, out obstacle)
            && obstacle != null)
        {
            return true;
        }

        obstacle = null;
        return false;
    }

    public bool IsBlockedForMonster(GridCoordinate coordinate)
    {
        return BlocksMonster(coordinate);
    }

    public bool IsBlockedForPlayer(GridCoordinate coordinate)
    {
        return BlocksPlayer(coordinate);
    }

    public List<GridCoordinate> GetObstacleCoordinates()
    {
        return new List<GridCoordinate>(obstacles.Keys);
    }
}
