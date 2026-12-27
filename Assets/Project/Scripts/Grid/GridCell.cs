
public class GridCell
{
    private static readonly object legacyOccupant = new object();

    public GridCoordinate Coordinate { get; }
    public UnityEngine.Vector2 WorldPosition { get; }

    private object occupant;

    public bool IsOccupied => occupant != null;
    public object Occupant => occupant;

    public GridCell(
        GridCoordinate coordinate,
        UnityEngine.Vector2 worldPosition)
    {
        Coordinate = coordinate;
        WorldPosition = worldPosition;
    }

    public bool TryOccupy(object owner)
    {
        if (owner == null)
            return false;

        if (occupant != null && occupant != owner)
            return false;

        occupant = owner;
        return true;
    }

    public bool Release(object owner)
    {
        if (owner == null || occupant != owner)
            return false;

        occupant = null;
        return true;
    }

    // Giữ tương thích với API cũ.
    public void SetOccupied(bool occupied)
    {
        if (occupied)
        {
            if (occupant == null)
                occupant = legacyOccupant;
        }
        else
        {
            occupant = null;
        }
    }

    public bool IsOccupiedBy(object owner)
    {
        return occupant == owner;
    }
}
