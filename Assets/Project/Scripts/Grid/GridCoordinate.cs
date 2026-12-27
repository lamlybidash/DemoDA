using System;
using UnityEngine;

[Serializable]
public struct GridCoordinate : IEquatable<GridCoordinate>
{
    [SerializeField] private int row;
    [SerializeField] private int column;

    public int Row => row;
    public int Column => column;

    public GridCoordinate(int row, int column)
    {
        this.row = row;
        this.column = column;
    }

    public bool Equals(GridCoordinate other)
    {
        return row == other.row && column == other.column;
    }

    public override bool Equals(object obj)
    {
        return obj is GridCoordinate other && Equals(other);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            return (row * 397) ^ column;
        }
    }

    public override string ToString()
    {
        return $"({row}, {column})";
    }

    public static bool operator ==(
        GridCoordinate a,
        GridCoordinate b)
    {
        return a.Equals(b);
    }

    public static bool operator !=(
        GridCoordinate a,
        GridCoordinate b)
    {
        return !a.Equals(b);
    }
}